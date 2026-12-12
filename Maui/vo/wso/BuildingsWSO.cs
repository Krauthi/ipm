using iPMCloud.Mobile.vo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace iPMCloud.Mobile
{
    [Serializable]
    public class BuildingWSO : ICloneable
    {
        public Int32 id;
        public string objektnr;
        public Int32 gruppeid;
        public Int32 personid;
        //public Int32 aspid;
        //public Int32 bankid;
        public string objektname;
        //public string type 
        //public string status 
        public string strasse;
        public string hsnr;
        public string plz;
        public string ort;
        //public string adresszusatz;
        public String notiz;
        public string land;
        //public string xa;
        //public string xb;
        //public string xc;
        //public string xd;
        public int del;
        //public string lastchange 
        //public string bild;
        //public string qrbild;
        public string handwerkers;
        //public Int32 refid;


        // ? public List<BemerkungWSO> bemerkungen;

        public List<PersonWSO> ArrayOfHandwerker = new List<PersonWSO>();
        public List<ObjektDataWSO> ArrayOfObjektdata = new List<ObjektDataWSO>();
        public List<AuftragWSO> ArrayOfAuftrag = new List<AuftragWSO>();

        public List<Check> ArrayOfChecks = null;

        public String longname = "";
        public String kundename = "";

        public Boolean personinplan = false;


        public bool isInTodoVisible = true;
        public double prio = 1000000000;
        public double prioMax = 1000000000;

        public BuildingWSO() { }



        public static async Task<List<BuildingWSO>> GetAllBuildings(AppModel model, bool sorted = false)
        {
            List<BuildingWSO> list = new List<BuildingWSO>();
            try
            {
                string directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/");
                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "b_*.ipm");
                    if (files != null && files.Length > 0)
                    {
                        foreach (var file in files)
                        {
                            string idString = Path.GetFileNameWithoutExtension(file).Substring(2);
                            if (int.TryParse(idString, out int buildingId))
                            {
                                var b = await BuildingWSO.LoadBuildingAsync(model, buildingId);
                                if (b != null && b.del == 0)
                                {
                                    list.Add(b);
                                }
                            }
                        }
                    }
                    if (sorted) { list = list.OrderBy(o => o.id).ToList(); }
                }
            }
            catch (Exception)
            {
                //var a = 0;
            }
            return list;

        }

        public static async Task<string> GetAllBuildings_ASJSON()
        {
            List<BuildingWSO> list = new List<BuildingWSO>();
            try
            {
                string directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ipm/" + AppModel.Instance.SettingModel.SettingDTO.CustomerNumber + "/buildings/");
                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "b_*.ipm");
                    if (files != null && files.Length > 0)
                    {
                        foreach (var file in files)
                        {
                            string idString = Path.GetFileNameWithoutExtension(file).Substring(2);
                            if (int.TryParse(idString, out int buildingId))
                            {
                                var b = await BuildingWSO.LoadBuildingAsync(AppModel.Instance, buildingId);
                                if (b != null && b.del == 0)
                                {
                                    list.Add(b);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception )
            {
                //var a = 0;
            }
            return JsonConvert.SerializeObject(list); ;

        }

        public static List<PersonWSO> GetAllWorkers(List<BuildingWSO> buildings)
        {
            List<PersonWSO> workers = new List<PersonWSO>();
            if (buildings != null)
            {
                buildings.ForEach(bu =>
                {
                    if (bu.del == 0 && bu.ArrayOfHandwerker != null && bu.ArrayOfHandwerker.Count > 0)
                    {
                        bu.ArrayOfHandwerker.ForEach(ha =>
                        {
                            if (workers.Find(h => h.id == ha.id) == null)
                            {
                                workers.Add(ha);
                            }
                        });
                    }
                });
                workers = workers.OrderBy(o => o.kategorie).ToList();
            }
            return workers;
        }




        public static StackLayout GetObjektNotScanListView(AppModel model, ICommand func, string s)
        {
            var stack = new StackLayout
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };
            var oList = model.AllBuildings;
            oList = oList.OrderBy(b => b.plz).ToList();
            int i = 0;
            if (!String.IsNullOrWhiteSpace(s))
            {
                oList.ForEach(b =>
                {
                    string term = "" + b.plz + "##" + b.ort + "##" + b.strasse + "##" + b.hsnr + "##" + b.objektname + "##" + b.objektnr;
                    if (i < 30 && b != null && b.ArrayOfAuftrag.Count > 0 && term.ToLower().Contains(s.ToLower()))
                    {
                        stack.Children.Add(GetBuildingInfoNotScanElement(b, func));
                        i++;
                    }
                });
            }
            return stack;
        }
        public static StackLayout GetBuildingInfoNotScanElement(BuildingWSO obj, ICommand func)
        {
            var land = String.IsNullOrWhiteSpace(obj.land) ? "" : (obj.land.Length > 3 ? ("(" + obj.land.Substring(0, 3) + ") ") : obj.land);

            var imgInfo = new Image
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,
                Margin = new Thickness(5, 0, 20, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                Source = "ic_info_b.png",//AppModel._Instance.imagesBase.InfoCircle,
                IsVisible = !String.IsNullOrWhiteSpace(obj.notiz),
            };
            if (!String.IsNullOrWhiteSpace(obj.notiz))
            {
                imgInfo.GestureRecognizers.Clear();
                var t_btn_objektinfo = new TapGestureRecognizer();
                t_btn_objektinfo.Tapped += (object ooo, TappedEventArgs ev) => { AppModel._Instance.MainPage.OpenObjektInfoDialogB(obj.notiz); };
                imgInfo.GestureRecognizers.Add(t_btn_objektinfo);
            }

            var chooseStack = new StackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                VerticalOptions = LayoutOptions.FillAndExpand,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#04532d"),
                WidthRequest = 100,
                Children = {
                    new Label {
                        Text = Services.LocalizationResourceManager.Instance["BuildingWSO_Select_Button"],
                        VerticalOptions = LayoutOptions.FillAndExpand,
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        VerticalTextAlignment = TextAlignment.Center,
                        FontSize = 14,
                        TextColor = Colors.White,
                        HorizontalTextAlignment = TextAlignment.Center,
                        Margin = new Thickness(0),
                        Padding = new Thickness(5)
                    },
                }
            };

            var stack = new StackLayout
            {
                Padding = new Thickness(5, 2, 0, 2),
                Margin = new Thickness(0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#77042d53"),//#90144d73"),
                Children = {
                    new StackLayout
                    {
                        Padding = new Thickness(0),
                        Margin = new Thickness(0),
                        Spacing = 0,
                        Orientation = StackOrientation.Horizontal,
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        Children = {
                            new Label {
                                Text = obj.strasse + " " + obj.hsnr + "\n" + land + obj.plz  + " " + obj.ort,
                                VerticalOptions = LayoutOptions.StartAndExpand,
                                HorizontalOptions = LayoutOptions.FillAndExpand,
                                FontSize = 16,
                                TextColor = Colors.White,
                                HorizontalTextAlignment = TextAlignment.Start,
                                Margin = new Thickness(10,0,0,0),
                                Padding = new Thickness(0)
                            },
                            imgInfo,
                            chooseStack
                        }
                    }
                }
            };

            if (func != null)
            {
                chooseStack.GestureRecognizers.Clear();
                chooseStack.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = new IntBoolParam { val = obj.id, bol = true } });
            }

            var mainStack = new StackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0, 0, 0, 15),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Children = { stack }
            };
            return mainStack;
        }




        public static Grid GetBuildingInformation(AppModel model, DateTime lastsyncdate)
        {
            var g = new Grid
            {
                HorizontalOptions = LayoutOptions.Fill,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0, 0, 0, 0),
                ColumnSpacing = 0,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };
            g.Add(
                new Image {
                    Source = "ic_info.png",
                    Margin = new Thickness(0, 0, 5, 0),
                    HeightRequest = 18,
                    WidthRequest = 18,
                    VerticalOptions = LayoutOptions.Center,
                },0);
                    g.Add(
                    new Label
                    {
                        FontSize = 14,
                        Text = Services.LocalizationResourceManager.Instance["BuildingWSO_Objects_Label"],
                        HorizontalOptions = LayoutOptions.Start, 
                        TextColor = Color.FromArgb("#999999"),
                        Margin = new Thickness(0, 0, 0, 0),
                        Padding = new Thickness(0, 0, 0, 0),
                    }, 1, 0);
                    g.Add(
                    new Label
                    {
                        FontSize = 14,
                        Text = ""+model.AllBuildings.Count,
                        HorizontalOptions = LayoutOptions.Start, 
                        TextColor = Color.FromArgb("#cccccc"),
                        Margin = new Thickness(0, 0, 0, 0),
                        Padding = new Thickness(0, 0, 0, 0),
                    }, 2, 0);
                    g.Add(
                    new Label
                    {
                        FontSize = 14,
                        Text = Services.LocalizationResourceManager.Instance["BuildingWSO_AsOf_Label"],
                        HorizontalOptions = LayoutOptions.Start, 
                        TextColor = Color.FromArgb("#999999"),
                        Margin = new Thickness(0, 0, 0, 0),
                        Padding = new Thickness(0, 0, 0, 0),
                    }, 3, 0);
            g.Add(
                    new Label
                    {
                        FontSize = 14,
                        Text = lastsyncdate.ToString("dd.MM.yyyy - HH:mm"),
                        HorizontalOptions = LayoutOptions.Start, 
                        TextColor = Color.FromArgb("#cccccc"),
                        Margin = new Thickness(0, 0, 0, 0),
                        Padding = new Thickness(0, 0, 0, 0),
                    }, 4, 0);
            return g;
        }

        public static StackLayout GetBuildingInfoElement(BuildingWSO obj, AppModel model, double prio = 100000000)
        {
            var land = String.IsNullOrWhiteSpace(obj.land) ? "" : (obj.land.Length > 3 ? ("(" + obj.land.Substring(0, 3) + ") ") : obj.land);
            var stack = new StackLayout
            {
                Padding = new Thickness(10, 5, 10, 5),
                Margin = new Thickness(0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                BackgroundColor = Color.FromArgb("#55042d53"),//#90144d73"),
                Children = {
                    new StackLayout
                    {
                        Padding = new Thickness(0),
                        Margin = new Thickness(0),
                        Spacing = 0,
                        Orientation = StackOrientation.Horizontal,
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        Children = {
                            new Label {
                                Text = (String.IsNullOrWhiteSpace(obj.objektname) ? "": (obj.objektname + "\n"))
                                + obj.strasse + " " + obj.hsnr + "\n"
                                + land + obj.plz  + " " + obj.ort,
                                VerticalOptions = LayoutOptions.StartAndExpand,
                                HorizontalOptions = LayoutOptions.FillAndExpand,
                                FontSize = 14,
                                TextColor = Colors.White,
                                HorizontalTextAlignment = TextAlignment.Start,
                                Margin = new Thickness(0),
                                Padding = new Thickness(0)
                            }
                        }
                    }
                }
            };
            if (prio < 1360) // kleiner 4 Jahre
            {
                var warn = AuftragWSO.GetOrderWarning(prio, model);
                warn.Margin = new Thickness(0, 0, 0, 0);
                stack.Children.Add(warn);
            }
            return stack;
        }



        public static async void btn_MapTapped(object obj)
        {
            await BtnMapTappedAsync(obj);
        }

        private static async Task BtnMapTappedAsync(object obj)
        {
            var b = (BuildingWSO)obj;

            try
            {
                if (AppModel.Instance.MainPageOverlay != null)
                {
                    AppModel.Instance.MainPageOverlay.IsVisible = true;
                    await Task.Delay(1);
                }

                var permissionMessage = await AppModel.Instance.CheckPermissionGPS();
                if (!String.IsNullOrWhiteSpace(permissionMessage))
                {
                    if (AppModel.Instance.MainPage != null)
                    {
                        await AppModel.Instance.MainPage.DisplayAlertAsync(Services.LocalizationResourceManager.Instance["BuildingWSO_PermissionProblem_Title"], permissionMessage, Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                    return;
                }

                var result = await Geolocation.GetLocationAsync(new GeolocationRequest(
                    GeolocationAccuracy.Default, TimeSpan.FromSeconds(50)));

                if (result == null)
                {
                    if (AppModel.Instance.MainPage != null)
                    {
                        await AppModel.Instance.MainPage.DisplayAlertAsync(Services.LocalizationResourceManager.Instance["BuildingWSO_GPS_Title"], Services.LocalizationResourceManager.Instance["BuildingWSO_CurrentPositionNotDetermined_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                    return;
                }

                string routefrom = ("@" + result.Latitude + "#" + result.Longitude).Replace(",", ".").Replace("#", ",");
                string routeto = "" + b.strasse.Replace(" ", "+") + "+" + b.hsnr.Replace(" ", "+") + "," + b.ort;
                string route = "http://maps.google.com/?daddr=" + routeto + "&saddr=" + routefrom;
                string routeApple = "http://maps.apple.com/?daddr=" + routeto + "&saddr=" + routefrom;

                AppModel.Instance.UseExternHardware = true;

                if (DeviceInfo.Platform == DevicePlatform.iOS)
                {
                    await Launcher.OpenAsync(new Uri(routeApple));
                }
                else if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    await Launcher.OpenAsync(new Uri(route));
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error("ERROR: btn_MapTapped -> " + ex.Message);
            }
            finally
            {
                if (AppModel.Instance.MainPageOverlay != null)
                {
                    AppModel.Instance.MainPageOverlay.IsVisible = false;
                    await Task.Delay(1);
                }
            }
        }

        public async static void ShowOrderContainerOnlyKat(Object value)
        {
            var stack = ((value as List<Object>)[0] as VerticalStackLayout);
            var model = ((value as List<Object>)[1] as AppModel);
            //var list = ((value as List<Object>)[2] as BuildingWSO).ArrayOfAuftrag;
            var obj = ((value as List<Object>)[2] as BuildingWSO);
            PlanPersonMobile pp = (value as List<Object>).Count > 4 ? ((value as List<Object>)[4] as PlanPersonMobile) : null;
            List<AuftragWSO> list = new List<AuftragWSO>();
            if (obj != null)
            {
                list = obj.ArrayOfAuftrag != null ? obj.ArrayOfAuftrag : new List<AuftragWSO>();
            }
            var overlay = ((value as List<Object>)[3] as AbsoluteLayout);
            //int w = 0;
            if (stack.Children.Count == 0)
            {
                //w = 200;
                overlay.IsVisible = true;
                await Task.Delay(1);
                var oList = new List<AuftragWSO>();
                //list.ForEach(b =>
                //{
                //    b.prio = CalcOverdue(b, model);
                //});
                oList = list.OrderBy(o => o.prio).ToList();
                oList.ForEach(o =>
                {
                    bool onlyText = true;
                    o.kategorien.ForEach(k =>
                    {
                        if (k.art != "Texte" && onlyText)
                        {
                            onlyText = false;
                        }
                    });

                    var prioOrder = CalcOverdue(o, model);
                    //if (prioOrder < 8)  // vorschau 1 Woche
                    //{
                    if (o.isInTodoVisible || onlyText)
                    {
                        //var order = AuftragWSO.GetOrderTodoCardViewOnlyKat(o, model, prioOrder, onlyText);// prioOrder);
                        //stack.Children.Add(order);
                        o.kategorien.ForEach(c =>
                        {
                            var foundKat = pp?.more.Find(p => p.katid == c.id);
                            if (foundKat != null || onlyText)
                            {
                                var prioCat = AuftragWSO.CalcKategorieOverdue(c, model);
                                if (c.isInTodoVisible || onlyText)
                                {
                                    //if (prioCat < 8) // vorschau 1 Woche
                                    //{
                                    var categories = KategorieWSO.GetCategoryTodoCardView(c, model, prioCat, onlyText);
                                    //(order.Children[1] as StackLayout).Children.Add(categories);
                                    stack.Children.Add(categories);
                                    c.leistungen.ForEach(l =>
                                    {
                                        var prioPos = AuftragWSO.CalcLeistungOverdueTodo(l, model);
                                        if (l.isInTodoVisible || onlyText)
                                        {
                                            //if (prioPos < 8)  // vorschau 1 Woche
                                            //{
                                            (categories.Children[1] as VerticalStackLayout).Children.Add(
                                                LeistungWSO.GetPositionTodoCardView(l, model, onlyText));
                                            //}
                                        }
                                    });
                                    //}
                                }
                            }
                        });
                    }
                    //}
                });
            }
            //await Task.Delay(w);
            stack.IsVisible = !stack.IsVisible;
            overlay.IsVisible = false;
        }

        public async static void ShowOrderContainer(Object value)
        {
            PlanPersonMobile pp = (value as List<Object>).Count > 4 ? ((value as List<Object>)[4] as PlanPersonMobile) : null;
            if (AppModel.Instance.AppControll.filterKategories && !AppModel.Instance.AppControll.ignoreKategorieFilterByPerson && pp != null)
            {
                BuildingWSO.ShowOrderContainerOnlyKat(value);
                return;
            }
            var stack = ((value as List<Object>)[0] as VerticalStackLayout);
            var model = ((value as List<Object>)[1] as AppModel);
            //var list = ((value as List<Object>)[2] as BuildingWSO).ArrayOfAuftrag;
            var obj = ((value as List<Object>)[2] as BuildingWSO);
            List<AuftragWSO> list = new List<AuftragWSO>();
            if (obj != null)
            {
                list = obj.ArrayOfAuftrag != null ? obj.ArrayOfAuftrag : new List<AuftragWSO>();
            }
            var overlay = ((value as List<Object>)[3] as AbsoluteLayout);
            //int w = 0;
            if (stack.Children.Count == 0)
            {
                //w = 200;
                overlay.IsVisible = true;
                await Task.Delay(1);
                var oList = new List<AuftragWSO>();
                //list.ForEach(b =>
                //{
                //    b.prio = CalcOverdue(b, model);
                //});
                oList = list.OrderBy(o => o.prio).ToList();
                oList.ForEach(o =>
                {
                    bool onlyText = true;
                    o.kategorien.ForEach(k =>
                    {
                        if (k.art != "Texte" && onlyText)
                        {
                            onlyText = false;
                        }
                    });

                    var prioOrder = CalcOverdue(o, model);
                    //if (prioOrder < 8)  // vorschau 1 Woche
                    //{
                    if (o.isInTodoVisible || onlyText)
                    {
                        var order = AuftragWSO.GetOrderTodoCardView(o, model, prioOrder, onlyText);// prioOrder);
                        stack.Children.Add(order);
                        o.kategorien.ForEach(c =>
                        {
                            var prioCat = AuftragWSO.CalcKategorieOverdue(c, model);
                            if (c.isInTodoVisible || onlyText)
                            {
                                //if (prioCat < 8) // vorschau 1 Woche
                                //{
                                var categories = KategorieWSO.GetCategoryTodoCardView(c, model, prioCat, onlyText);
                                (order.Children[1] as VerticalStackLayout).Children.Add(categories);
                                c.leistungen.ForEach(l =>
                                {
                                    var prioPos = AuftragWSO.CalcLeistungOverdueTodo(l, model);
                                    if (l.isInTodoVisible || onlyText)
                                    {
                                        //if (prioPos < 8)  // vorschau 1 Woche
                                        //{
                                        (categories.Children[1] as VerticalStackLayout).Children.Add(
                                            LeistungWSO.GetPositionTodoCardView(l, model, onlyText));
                                        //}
                                    }
                                });
                                //}
                            }
                        });
                    }
                    //}
                });
            }
            //await Task.Delay(w);
            stack.IsVisible = !stack.IsVisible;
            overlay.IsVisible = false;
        }

        public static double CalcOverdue(AuftragWSO order, AppModel model)
        {
            double _prio = 100000000;
            order.kategorien.ForEach(c =>
            {
                c.leistungen.ForEach(l =>
                {
                    if (l.nichtpauschal == 0 && l.timevaldays > 0 && l.isInTodoVisible)//long.Parse(l.lastwork) > 1 && l.timevaldays > 0)
                    {
                        l.prio = Prio.GetLeistungPrio(l, model);
                        _prio = Math.Min(_prio, l.prio.days);
                    }
                });
            });
            return _prio;
        }


        public static LeistungWSO FindLeistung(Int32 id)
        {
            LeistungWSO lei = null;
            AppModel.Instance.AllBuildings.ForEach(b =>
            {
                if (lei == null)
                {
                    b.ArrayOfAuftrag.ForEach(a =>
                    {
                        a.kategorien.ForEach(c =>
                        {
                            c.leistungen.ForEach(l =>
                            {
                                if (l.id == id) { lei = l; }
                            });
                        });
                    });
                }
            });
            return lei;
        }

        public static string FindKategorieName(Int32 katid)
        {
            string kat = null;
            AppModel.Instance.AllBuildings.ForEach(b =>
            {
                if (kat == null)
                {
                    b.ArrayOfAuftrag.ForEach(a =>
                    {
                        a.kategorien.ForEach(c =>
                        {
                            if (kat == null && c.id == katid) { kat = c.GetMobileText(); }
                        });
                    });
                }
            });
            return kat;
        }

        /// <summary>
        /// Speichert ein Building
        /// </summary>
        public static bool Save(AppModel model, BuildingWSO building)
        {
            string filePath = null;
            try
            {
                if (model == null || building == null)
                {
                    AppModel.Logger?.Error("Save BuildingWSO: model or building is null");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    AppModel.Logger?.Error("Save BuildingWSO: CustomerNumber is null");
                    return false;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/"
                );

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                filePath = Path.Combine(directoryPath, $"b_{building.id}.ipm");

                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Include,
                    DefaultValueHandling = DefaultValueHandling.Include,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                };

                string jsonString = JsonConvert.SerializeObject(building, jsonSettings);

                // Create backup of existing file before overwriting
                if (File.Exists(filePath))
                {
                    try
                    {
                        string backupPath = filePath + ".bak";
                        File.Copy(filePath, backupPath, true);
                    }
                    catch (Exception backupEx)
                    {
                        AppModel.Logger?.Warn($"Failed to create backup for building {building.id}: {backupEx.Message}");
                    }
                }

                File.WriteAllText(filePath, jsonString);

                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: Save BuildingWSO");
                return false;
            }
        }

        /// <summary>
        /// Lädt ein Building anhand der ID
        /// </summary>
        public static BuildingWSO LoadBuilding(AppModel model, int id)
        {
            string filePath = null;
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return null;
                }

                filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/b_" + id + ".ipm"
                );

                if (File.Exists(filePath))
                {
                    var jsonSettings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Include,
                        MissingMemberHandling = MissingMemberHandling.Ignore,
                        Error = (sender, errorArgs) =>
                        {
                            // Log JSON deserialization errors but continue
                            AppModel.Logger?.Warn($"JSON deserialization warning for building {id}: {errorArgs.ErrorContext.Error.Message}");
                            errorArgs.ErrorContext.Handled = true;
                        }
                    };

                    string jsonString = File.ReadAllText(filePath);
                    if (string.IsNullOrWhiteSpace(jsonString))
                    {
                        AppModel.Logger?.Warn($"LoadBuilding: Empty JSON file for building {id}");
                        return null;
                    }

                    // Validate JSON structure before deserializing
                    if (!IsValidJson(jsonString))
                    {
                        AppModel.Logger?.Error($"LoadBuilding: Invalid/incomplete JSON for building {id}, attempting backup recovery");

                        // Try to load backup if available
                        var backup = TryLoadBackup(filePath, id);
                        if (backup != null)
                            return backup;

                        // Delete corrupted file
                        File.Delete(filePath);
                        return null;
                    }

                    return JsonConvert.DeserializeObject<BuildingWSO>(jsonString, jsonSettings);
                }

                return null;
            }
            catch (JsonException jsonEx)
            {
                AppModel.Logger?.Error(jsonEx, $"ERROR: LoadBuilding - JSON deserialization failed for building {id}");

                // Try to recover from backup
                if (filePath != null && File.Exists(filePath))
                {
                    var backup = TryLoadBackup(filePath, id);
                    if (backup != null)
                        return backup;

                    // Delete corrupted file if backup recovery also failed
                    try
                    {
                        File.Delete(filePath);
                        AppModel.Logger?.Info($"Deleted corrupted building file: {filePath}");
                    }
                    catch { }
                }
                return null;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, $"ERROR: LoadBuilding - {id}");
                return null;
            }
        }
        public static async Task<BuildingWSO> LoadBuildingAsync(AppModel model, int id)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return null;
                }

                string filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/b_" + id + ".ipm"
                );

                if (File.Exists(filePath))
                {
                    var jsonSettings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Include,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    };

                    string jsonString = await File.ReadAllTextAsync(filePath);
                    if (string.IsNullOrWhiteSpace(jsonString))
                        return null;
                    return JsonConvert.DeserializeObject<BuildingWSO>(jsonString, jsonSettings);
                }

                return null;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, $"ERROR: LoadBuilding - {id}");
                return null;
            }
        }

        /// <summary>
        /// Löscht ein einzelnes Building
        /// </summary>
        public static bool DeleteBuilding(int id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AppModel.Instance?.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return false;
                }

                string filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + AppModel.Instance.SettingModel.SettingDTO.CustomerNumber + "/buildings/b_" + id + ".ipm"
                );

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, $"ERROR: DeleteBuilding - {id}");
                return false;
            }
        }

        /// <summary>
        /// Validates if a JSON string is well-formed and complete
        /// </summary>
        private static bool IsValidJson(string jsonString)
        {
            if (string.IsNullOrWhiteSpace(jsonString))
                return false;

            jsonString = jsonString.Trim();

            // Basic structure validation
            if (!jsonString.StartsWith("{") || !jsonString.EndsWith("}"))
                return false;

            try
            {
                // Try to parse as JObject to validate structure
                var token = Newtonsoft.Json.Linq.JToken.Parse(jsonString);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Attempts to load a backup file if the main file is corrupted
        /// </summary>
        private static BuildingWSO TryLoadBackup(string originalFilePath, int id)
        {
            try
            {
                string backupPath = originalFilePath + ".bak";

                if (File.Exists(backupPath))
                {
                    AppModel.Logger?.Info($"Attempting to load backup for building {id}");

                    string jsonString = File.ReadAllText(backupPath);

                    if (IsValidJson(jsonString))
                    {
                        var jsonSettings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Include,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        var building = JsonConvert.DeserializeObject<BuildingWSO>(jsonString, jsonSettings);

                        if (building != null)
                        {
                            AppModel.Logger?.Info($"Successfully recovered building {id} from backup");

                            // Restore the backup to the main file
                            File.Copy(backupPath, originalFilePath, true);

                            return building;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Warn($"Failed to load backup for building {id}: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Löscht mehrere Buildings anhand ihrer IDs
        /// </summary>
        public static bool DeleteBuildings(List<int> buildingIds)
        {
            try
            {
                if (buildingIds == null || buildingIds.Count == 0)
                {
                    return true;
                }

                int deletedCount = 0;
                foreach (var id in buildingIds)
                {
                    if (DeleteBuilding(id))
                    {
                        deletedCount++;
                    }
                }

                AppModel.Logger?.Info($"Deleted {deletedCount} of {buildingIds.Count} buildings");
                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: DeleteBuildings");
                return false;
            }
        }

        /// <summary>
        /// Löscht alle Buildings
        /// </summary>
        public static bool DeleteAllBuildings(AppModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return false;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/"
                );

                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "*.ipm");

                    if (files != null && files.Length > 0)
                    {
                        foreach (var filePath in files)
                        {
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                        }

                        AppModel.Logger?.Info($"Deleted all buildings: {files.Length} files");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: DeleteAllBuildings");
                return false;
            }
        }

        /// <summary>
        /// Lädt alle Buildings
        /// </summary>
        public static List<BuildingWSO> LoadAllBuildings(AppModel model)
        {
            List<BuildingWSO> list = new List<BuildingWSO>();

            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return list;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/"
                );

                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "b_*.ipm");

                    if (files != null && files.Length > 0)
                    {
                        foreach (var file in files)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(file);
                            string idString = fileName.Replace("b_", "");

                            if (int.TryParse(idString, out int buildingId))
                            {
                                var building = LoadBuilding(model, buildingId);
                                if (building != null)
                                {
                                    list.Add(building);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadAllBuildings");
            }

            return list;
        }

        /// <summary>
        /// Zählt die Anzahl der gespeicherten Buildings
        /// </summary>
        public static int CountBuildings(AppModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return 0;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/"
                );

                if (Directory.Exists(directoryPath))
                {
                    return Directory.GetFiles(directoryPath, "b_*.ipm").Length;
                }

                return 0;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: CountBuildings");
                return 0;
            }
        }

        /// <summary>
        /// Prüft ob ein Building existiert
        /// </summary>
        public static bool BuildingExists(AppModel model, int id)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return false;
                }

                string filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/buildings/b_" + id + ".ipm"
                );

                return File.Exists(filePath);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, $"ERROR: BuildingExists - {id}");
                return false;
            }
        }

        /// <summary>
        /// Exportiert alle Buildings als JSON
        /// </summary>
        public static string ExportBuildingsAsJson(AppModel model)
        {
            try
            {
                var buildings = LoadAllBuildings(model);
                return JsonConvert.SerializeObject(buildings, Formatting.Indented);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ExportBuildingsAsJson");
                return "[]";
            }
        }

        public virtual object Clone()
        {
            return this.MemberwiseClone();
        }
    }




}
