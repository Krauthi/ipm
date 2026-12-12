using iPMCloud.Mobile.vo;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace iPMCloud.Mobile
{
    [Serializable]
    public class KategorieWSO
    {
        public Int32 id = 0;
        //public Int32 gruppeid 
        //public Int32 objektid 
        //public Int32 auftragid 
        //public int indexa 
        public String type = "0";
        public String titel = "";//titel varchar(100) 
        public String titelLang = "";//titel varchar(100) 
        public int del = 0;//TINYINT(4)
        //public String lastchange  = "";//varchar(50)
        //public int mobil  = 1;//gruppeid bigint(20)
        public String art = "Leistung";//varchar(45) 
        public String notiz = "";//varchar(500) 

        public String saison = "0";//varchar(2) 
        //public String startsaison  = "0";//varchar(60) 
        //public String endesaison  = "0";//varchar(60) 
        public int winterservice = 0;//gruppeid bigint(20)


        public List<LeistungWSO> leistungen = new List<LeistungWSO>();

        public string GetMobileText()
        {
            if (!String.IsNullOrWhiteSpace(titelLang) && AppModel.Instance.AppControll.translation)
            {
                return AppModel.Instance.Lang.lang == "de" ? titel : titelLang;
            }
            else
            {
                return titel;
            }
        }


        public Boolean aussetzen = false;
        public Boolean selected = false;
        public String kategorieTitel = "";
        public Boolean inwork = false;
        public Boolean faelligeLeistungen = false;

        public bool isInTodoVisible = true;
        public double prio = 100000000;

        public KategorieWSO() { }








        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp / 1000).ToLocalTime();
            return dtDateTime;
        }

        public static double CalcOverdue(KategorieWSO cat, AppModel model)
        {
            double _prio = 100000000;
            cat.leistungen.ForEach(l =>
            {
                if (long.Parse(l.lastwork) > 1 && l.timevaldays > 0)
                {
                    l.prio = Prio.GetLeistungPrio(l, model);
                    _prio = Math.Min(_prio, l.prio.days);
                }
            });
            return _prio;
        }

        public static double CalcOverdue(AuftragWSO order, AppModel model)
        {
            double _prio = 100000000;
            order.kategorien.ForEach(c =>
            {
                c.leistungen.ForEach(l =>
                {
                    //if (long.Parse(l.lastwork) > 1 && l.timevaldays > 0)
                    //{
                    //    l.prio = LeistungPrio.GetLeistungPrio(l, model);
                    _prio = Math.Min(_prio, l.prio.days);
                    //}
                });
            });
            return _prio;
        }

        public static VerticalStackLayout GetCategoryListView(AppModel model, ICommand func)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            bool isObjektInPlan = AppModel.Instance.Plan_ObjekteThisWeek.Contains(model.LastSelectedOrder.objektid);

            model._showall_OrderCategory_frame.IsVisible = !AppModel.Instance.AppControll.ignoreKategorieFilterByPerson && (isObjektInPlan || AppModel.Instance.Plan_KatThisWeek.Count > 0);

            model.LastSelectedOrder.kategorien.ForEach(c =>
            {
                if (model._showall_OrderCategory || !AppModel.Instance.AppControll.filterKategories || !isObjektInPlan || AppModel.Instance.AppControll.ignoreKategorieFilterByPerson)
                {
                    // Show all
                    stack.Children.Add(GetCategoryCardView(c, model, func));
                }
                else
                {
                    // Filtered Kategories
                    if ((AppModel.Instance.Plan_KatThisWeek.Count > 0 && AppModel.Instance.Plan_KatThisWeek.Contains(c.id)) || c.art == "Produkt")
                    {
                        stack.Children.Add(GetCategoryCardView(c, model, func));
                    }
                }
            });
            return stack;
        }
        public static Grid GetCategoryCardView(KategorieWSO cat, AppModel model, ICommand func)
        {
            if (model != null && model.MainPage == null || cat == null)
            {
                return new Grid()
                {
                    Padding = new Thickness(5, 5, 5, 5),
                    Margin = new Thickness(0, 15, 0, 5),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    BackgroundColor = Color.FromArgb("#042d53"),
                    Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                    ClassId = "" + cat.id,
                    ColumnDefinitions = new ColumnDefinitionCollection
                                {
                                    new ColumnDefinition { Width = GridLength.Star },
                                 },
                    Children = {
                        new Label()
                        {
                            Text = Services.LocalizationResourceManager.Instance["KategorieWSO_NoCategorySync_Text"],
                            TextColor = Color.FromArgb("#ffcc00"),
                            Margin = new Thickness(3, 0, 5, 1),
                            FontSize = 18,
                            HorizontalOptions = LayoutOptions.Fill,
                            LineBreakMode = LineBreakMode.WordWrap,
                        } 
                    }
                };
            }

            var _prio = CalcOverdue(cat, model);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (cat.art == "Leistung" ? "kl_symbol.png" :
                            (cat.art == "Produkt" ? "kp_symbol.png" :
                                (cat.art == "Texte" ? "kt_symbol.png" :
                                (cat.art == "Check" ? "kc_symbol.png" :
                                    "quest.png"))))
            };
            var imgInfo = new Image
            {
                Margin = new Thickness(2),
                HeightRequest = 32,
                WidthRequest = 32,
                Opacity = 0.7,
                Source = "ic_info_b.png",//AppModel._Instance.imagesBase.InfoCircle,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Start,
            };
            var hInfo = new HorizontalStackLayout()
            {
                Padding = new Thickness(5, 0, 5, 2),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Start,
                BackgroundColor = Colors.Transparent,
                IsVisible = !String.IsNullOrWhiteSpace(cat.notiz)
            };
            hInfo.Children.Add(imgInfo);
            hInfo.GestureRecognizers.Clear();

            var t_imgInfo = new TapGestureRecognizer();
            t_imgInfo.Tapped += (object o, TappedEventArgs ev) =>
            {
                if (AppModel.Instance?.MainPage == null || cat == null || cat.notiz == null)
                    return;

                AppModel.Instance.MainPage.OpenKategorieInfoDialog(cat);
            };
            hInfo.GestureRecognizers.Add(t_imgInfo);


            var lb = new Label()
            {
                Text = cat.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(3, 0, 5, 1),
                FontSize = 18,
                HorizontalOptions = LayoutOptions.Fill,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var direct = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["KategorieWSO_Direkterfassung_Text"],
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(7, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.TailTruncation,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = cat.type == "1",
            };

            string typLb = (cat.saison == "0" ? "" : (cat.saison == "1" ? Services.LocalizationResourceManager.Instance["KategorieWSO_Season_Summer_Text"] : (cat.saison == "2" ? Services.LocalizationResourceManager.Instance["KategorieWSO_Season_Winter_Text"] : (cat.saison == "3" ? Services.LocalizationResourceManager.Instance["KategorieWSO_Season_Custom_Text"] : ""))));
            var typ = new Label
            {
                Text = typLb,
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(7, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.TailTruncation,
                HorizontalOptions = LayoutOptions.Start
            };
            var grid = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 15, 0, 5),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#042d53"),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                ClassId = "" + cat.id,
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = 70 },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                }
            };
            var v = new VerticalStackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            v.Children.Add(direct);
            if (!String.IsNullOrWhiteSpace(typLb))
            {
                v.Children.Add(typ);
            }

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(_prio < 0 ? "#ff0000" : (_prio < 1 ? "#ffcc00" : "#009900")),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                Margin = new Thickness(28, -1, 0, 0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 9 },
                IsVisible = (_prio < 1360),
                Content = new Label
                {
                    Text = Int32.Parse("" + _prio).ToString(),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    FontSize = 11,
                    TextColor = Colors.White,
                    FontAttributes = FontAttributes.Bold,
                    LineBreakMode = LineBreakMode.NoWrap,
                    HorizontalTextAlignment = TextAlignment.Center
                }
            };
            grid.Add(imageL,0,0);
            grid.Add(badge, 0, 0);
            grid.Add(v, 1, 0);
            grid.Add(hInfo, 2, 0);

            if (func != null)
            {
                grid.GestureRecognizers.Clear();
                grid.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = cat });
            }


            return grid;
        }

        public static StackLayout GetCategoryWinterCardView(KategorieWSO cat)
        {
            var imageL = new Image
            {
                Margin = new Thickness(5, 0, 0, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (cat.art == "Leistung" ? "kl_symbol.png" :
                            (cat.art == "Produkt" ? "kp_symbol.png" :
                                (cat.art == "Texte" ? "kt_symbol.png" :
                                (cat.art == "Check" ? "kc_symbol.png" :
                                    "quest.png"))))
            };
            var lb = new Label()
            {
                Text = cat.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Fill,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var h = new StackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                BackgroundColor = Color.FromArgb("#cc042d53"),
            };

            h.Children.Add(imageL);
            h.Children.Add(lb);

            var mainFrame = new Border()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(40, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + cat.id,
            };

            var container = new StackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                IsVisible = true,
            };

            //mainFrame.GestureRecognizers.Clear();
            //mainFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<StackLayout>(ShowPositionContainer), CommandParameter = container });

            var wrapper = new StackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Children = { mainFrame, container }
            };

            return wrapper;
        }


        public static VerticalStackLayout GetCategoryTodoCardViewTicket(KategorieWSO cat, AppModel model)
        {
            var imageL = new Image
            {
                Margin = new Thickness(5, 0, 0, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (cat.art == "Leistung" ? "kl_symbol.png" :
                            (cat.art == "Produkt" ? "kp_symbol.png" :
                                (cat.art == "Texte" ? "kt_symbol.png" :
                                (cat.art == "Check" ? "kc_symbol.png" :
                                    "quest.png"))))
            };
            var lb = new Label()
            {
                Text = cat.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Fill,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var h = new HorizontalStackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#cc042d53"),
            };

            h.Children.Add(imageL);
            h.Children.Add(lb);

            var mainFrame = new Border()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(5, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + cat.id,
            };

            var wrapper = new VerticalStackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { mainFrame }
            };

            return wrapper;
        }

        public static VerticalStackLayout GetCategoryTodoCardView(KategorieWSO cat, AppModel model, double prio, bool onlyText)
        {
            var imageL = new Image
            {
                Margin = new Thickness(5, 0, 0, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (cat.art == "Leistung" ? "kl_symbol.png" :
                            (cat.art == "Produkt" ? "kp_symbol.png" :
                                (cat.art == "Texte" ? "kt_symbol.png" :
                                (cat.art == "Check" ? "kc_symbol.png" :
                                    "quest.png"))))
            };
            var lb = new Label()
            {
                Text = cat.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Fill,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var h = new HorizontalStackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = onlyText ? Color.FromArgb("#cc04532d") : Color.FromArgb("#cc042d53"),
            };

            Border warn = new Border { IsVisible = false };
            if (prio < 1360)
            {
                warn = AuftragWSO.GetTodoCountWarningSmall(prio);
                warn.MinimumWidthRequest = 40;
            }

            if (onlyText)
            {
                h.Children.Add(imageL);
            }
            else
            {
                h.Children.Add(warn);
                h.Children.Add(imageL);
            }
            h.Children.Add(lb);

            var mainFrame = new Border()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(40, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + cat.id,
            };

            var container = new VerticalStackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = false,
            };

            mainFrame.GestureRecognizers.Clear();
            mainFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<VerticalStackLayout>(ShowPositionContainer), CommandParameter = container });

            var wrapper = new VerticalStackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { mainFrame, container }
            };

            return wrapper;
        }

        public static void ShowPositionContainer(VerticalStackLayout value)
        {
            value.IsVisible = !value.IsVisible;
        }

        public static HorizontalStackLayout GetCategoryWarning(double count, AppModel model)
        {
            var warnText = count < 0 ? "Hier gibt es überfällige Arbeiten!" : (count < 1 ? "Heute sind fällige Arbeiten!" : "Arbeiten erst fällig in (Tagen)");
            var warnColor = Color.FromArgb(count < 0 ? "#50ff0000" : (count < 1 ? "#50ffcc00" : "#50009900"));


            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 18,
                WidthRequest = 18,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Source = "warn_triangle_yellow.png"
            };
            var lb = new Label()
            {
                Text = warnText,
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 5, 0),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.WordWrap,
            };

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(count < 0 ? "#ff0000" : (count < 1 ? "#ffcc00" : "#009900")),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center,
                Margin = new Thickness(0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 5 },
                Content = new Label
                {
                    Text = Int32.Parse("" + count).ToString(),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    FontSize = 12,
                    TextColor = Colors.White,
                    HorizontalTextAlignment = TextAlignment.Center
                }
            };

            var h = new HorizontalStackLayout()
            {
                Padding = new Thickness(5, 1, 5, 1),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Start,
                BackgroundColor = warnColor,
            };
            h.Children.Add(imageL);
            h.Children.Add(lb);
            h.Children.Add(badge);
            return h;
        }
        public static StackLayout GetCategoryInfoElement(KategorieWSO c, AppModel model)
        {
            return new StackLayout
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(17, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#90144d73"),
                Children = {
                    new Image {
                        Margin = new Thickness(0, 0, 10, 0),
                        HeightRequest = 30,
                        WidthRequest = 30,
                        VerticalOptions = LayoutOptions.Center,
                        Source = (c.art == "Leistung" ? "kl_symbol.png" :
                                 (c.art == "Produkt" ? "kp_symbol.png" :
                                 (c.art == "Texte" ? "kt_symbol.png" :
                                 (c.art == "Check" ? "kc_symbol.png" : "quest.png"))))
                    },
                    new Label {
                        Text = c.GetMobileText(),// + " \nNr.: " + c.id,// + "  Art: " + c.art + "  Saison: " + c.saison,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Start,
                        FontSize = 16,
                        TextColor = Colors.White,
                        Margin = new Thickness(0, 0, 0, 0),
                        Padding = new Thickness(0, 0, 0, 0)
                    }
                }
            };
        }


        public static StackLayout GetCategoryAgainListView(AppModel model, ICommand func)
        {
            var art = model.posAgain == 1 ? "Leistung" : "Produkt";
            var stack = new StackLayout
            {
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
            };

            // Null-Checks für Customer-Wechsel-Szenario
            if (model?.LastSelectedOrderAgain == null)
            {
                AppModel.Logger?.Error("GetCategoryAgainListView: LastSelectedOrderAgain is null (möglicherweise nach Customer-Wechsel)");
                return stack;
            }

            if (model.LastSelectedOrderAgain.kategorien == null)
            {
                AppModel.Logger?.Error("GetCategoryAgainListView: kategorien is null");
                return stack;
            }

            bool isObjektInPlan = AppModel.Instance.Plan_ObjekteThisWeek?.Contains(model.LastSelectedOrderAgain.objektid) ?? false;

            model._showall_again_OrderCategory_frame.IsVisible = !AppModel.Instance.AppControll.ignoreKategorieFilterByPerson &&
                art != "Produkt" && (isObjektInPlan || (AppModel.Instance.Plan_KatThisWeek?.Count ?? 0) > 0);

            model.LastSelectedOrderAgain.kategorien.ForEach(c =>
            {
                if (model._showall_again_OrderCategory || !AppModel.Instance.AppControll.filterKategories ||
                    !isObjektInPlan || AppModel.Instance.AppControll.ignoreKategorieFilterByPerson || art == "Produkt")
                {
                    if (c.art == art)
                    {
                        stack.Children.Add(GetCategoryCardAgainView(c, model, func));
                    }
                }
                else
                {
                    if ((AppModel.Instance.Plan_KatThisWeek?.Count ?? 0) > 0 && AppModel.Instance.Plan_KatThisWeek.Contains(c.id))
                    {
                        stack.Children.Add(GetCategoryCardView(c, model, func));
                    }
                }
            });
            return stack;
        }
        public static Border GetCategoryCardAgainView(KategorieWSO cat, AppModel model, ICommand func)
        {
            var _prio = CalcOverdue(cat, model);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (cat.art == "Leistung" ? "kl_symbol.png" :
                            (cat.art == "Produkt" ? "kp_symbol.png" :
                                (cat.art == "Texte" ? "kt_symbol.png" :
                                (cat.art == "Check" ? "kc_symbol.png" :
                                    "quest.png"))))
            };
            var lb = new Label()
            {
                Text = cat.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 16,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var id = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["WSO_OrderNumber_Prefix"] + cat.id,
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                MinimumWidthRequest = 85,
                LineBreakMode = LineBreakMode.TailTruncation,
                HorizontalOptions = LayoutOptions.End,
            };
            var direct = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["KategorieWSO_Direkterfassung_Text"],
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.TailTruncation,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = cat.type == "1",
            };
            var typ = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["KategorieWSO_Type_Prefix"] + cat.art + "   " + (cat.saison == "0" ? "" : (cat.saison == "1" ? Services.LocalizationResourceManager.Instance["KategorieWSO_Season_Summer_Text"] : (cat.saison == "2" ? Services.LocalizationResourceManager.Instance["KategorieWSO_Season_Winter_Text"] : (cat.saison == "3" ? Services.LocalizationResourceManager.Instance["KategorieWSO_Season_Custom_Text"] : "")))),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.TailTruncation,
                HorizontalOptions = LayoutOptions.Start,
            };
            var h = new StackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                BackgroundColor = Color.FromArgb("#042d53"),
            };
            var v = new StackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
            };
            v.Children.Add(lb);
            v.Children.Add(direct);
            v.Children.Add(typ);

            if (_prio < 1360) // kleiner 4 Jahre
            {
                var warn = GetCategoryWarning(_prio, model);
                warn.Margin = new Thickness(-35, 5, -40, 0);
                v.Children.Add(warn);
            }
            h.Children.Add(imageL);
            h.Children.Add(v);
            h.Children.Add(id);

            var mainFrame = new Border()
            {
                Padding = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(0, 15, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#041d43"),
                Content = h,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                ClassId = "" + cat.id,
            };

            if (func != null)
            {
                mainFrame.GestureRecognizers.Clear();
                mainFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = cat });
            }


            return mainFrame;
        }


    }


    public class KategorieParameter
    {
        public StackLayout stack;
        public KategorieWSO cat;
        public AppModel model;
    }
}