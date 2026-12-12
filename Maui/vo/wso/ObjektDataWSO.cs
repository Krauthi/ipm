using iPMCloud.Mobile.vo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace iPMCloud.Mobile
{
    [Serializable]
    public class ObjektDataWSO
    {
        public Int32 id { get; set; }
        public Int32 gruppeid { get; set; }
        public Int32 objektid { get; set; }
        //public Int32 objektdataid { get; set; }
        //public int mobil { get; set; }
        public string text { get; set; }
        public string typ { get; set; }
        //public string datum { get; set; }
        public string nr { get; set; }
        public string mieter { get; set; }
        public string stand { get; set; }
        public string firstStand { get; set; }
        //public int del { get; set; }
        public string lastchange { get; set; }
        public string status { get; set; }
        //public string beendet { get; set; }

        public string ablesegrund { get; set; } = "";

        public string lastStand { get; set; } = "";
        public string standGeaendertAm { get; set; } = "";

        public string einheit { get; set; } = "";
        public string mieterb { get; set; }
        public string standdatum { get; set; } = "";  //"standdatum" in DB --- last stand datum
        public string eich { get; set; } = "";  //"eich" in DB --- eichdatum des Zählers  (Jahr)

        public string guid { get; set; } = "";
        public long ticks { get; set; } = 0;

        //public List<ObjektDataStandWSO> objektdatenstandlist = new List<ObjektDataStandWSO>();

        
        public ObjektDataWSO()
        {
            this.guid = Guid.NewGuid().ToString();
            this.ticks = DateTime.Now.Ticks;
        }

        private static readonly CultureInfo _deCulture = CultureInfo.GetCultureInfo("de-DE");

        /// <summary>
        /// Robust parsing of stand strings that may be in German format (e.g. "3.345,000").
        /// Returns 0 when the value cannot be parsed.
        /// </summary>
        private static decimal ParseStand(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0m;

            if (decimal.TryParse(value, NumberStyles.Number, _deCulture, out var result))
                return result;

            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
                return result;

            return 0m;
        }

        public static VerticalStackLayout GetObjektDataListView(AppModel model, ICommand func, AbsoluteLayout overlay, bool isChangedToday = false)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            string lastyp = "";
            model.LastBuilding.ArrayOfObjektdata = model.LastBuilding.ArrayOfObjektdata.OrderBy(s => s.typ).ToList();//.ThenBy(s => s.Name);


            List<ObjektDataWSO> data = model.LastBuilding.ArrayOfObjektdata;

            var today = DateTime.Now.ToString("ddMMyyyy");
            if(isChangedToday)
            {
                data = data.Where(_ => _.status == "Aktiv"            
                && JavaScriptDateConverter.Convert(long.Parse(_.standdatum)).ToString("ddMMyyyy") == today)
                .OrderBy(s => s.typ).ToList();
            }
            else
            {
                data = data.Where(_ => _.status == "Aktiv"
                    && JavaScriptDateConverter.Convert(long.Parse(_.standdatum)).ToString("ddMMyyyy") != today)
                    .OrderBy(s => s.typ).ToList();
            }

            data.ForEach(od =>
            {
                if (od.typ != lastyp)
                {
                    stack.Children.Add(Elements.GetBoxViewLine());
                    stack.Children.Add(GetTypInfoElement(od, func, overlay,false, data));
                }
                lastyp = od.typ;
            });
            return stack;
        }

        public static Border GetCardView(ObjektDataWSO od, ICommand func)
        {
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 22,
                WidthRequest = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = GetImageFromTyp(od.typ),
            };
            var lb_nr = new Label()
            {
                Text = od.nr,
                TextColor = Color.FromArgb("#dddddd"),
                Margin = new Thickness(5, -5, -5, 3),
                Padding = new Thickness(5, 5, 5, 5),
                FontSize = 26,
                FontAttributes = FontAttributes.None,
                HorizontalTextAlignment = TextAlignment.End,
                HorizontalOptions = LayoutOptions.Fill,
                LineBreakMode = LineBreakMode.WordWrap,
                CharacterSpacing = 1.05,
                BackgroundColor = Color.FromArgb("#143d63"),
            };
            var lb_text = new Label()
            {
                Text = od.text,
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 5),
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };

            var typ2 = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Standort_Prefix"] + od.mieter
                + "\n" + Services.LocalizationResourceManager.Instance["ObjektDataWSO_Standort_Prefix"] + od.mieterb
                + "\n" + Services.LocalizationResourceManager.Instance["ObjektDataWSO_Eichjahr_Prefix"] + od.eich,
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 16,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            var zaehlerGanzzahl = new Label
            {
                Text = od.stand.Split(',')[0],
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(5, 5, 5, 5),
                FontSize = 26,
                HorizontalOptions = LayoutOptions.Fill,
                HorizontalTextAlignment = TextAlignment.End,
                BackgroundColor = Color.FromArgb("#000000"),
            };
            var zaehlerKomma = new Label
            {
                Text = ",",
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0, 5, 0, 5),
                FontSize = 22,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#e14b3a"),
            };
            var zaehlerKommazahl = new Label
            {
                Text = od.stand.Split(',').Length > 1 ? od.stand.Split(',')[1] : "000",
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0),
                Padding = new Thickness(0, 5, 0, 5),
                FontSize = 26,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#e14b3a"),
            };
            var zaehlerEinheit = new Label
            {
                Text = od.einheit,
                TextColor = Color.FromArgb("#000000"),
                Margin = new Thickness(0),
                Padding = new Thickness(3, 5, 5, 5),
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#e14b3a"),
            };
            var hz = new Grid()
            {
                Padding = new Thickness(0),
                //Margin = new Thickness(-37, 5, -5, -5),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#55ffcc00"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };
            hz.Add(zaehlerGanzzahl,0);
            hz.Add(zaehlerKomma,1);
            hz.Add(zaehlerKommazahl,2);
            hz.Add(zaehlerEinheit,3);

            var hzedit = new Grid()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                }
            };
            var editFrame = new Border()
            {
                HeightRequest = 45,
                WidthRequest = 45,
                BackgroundColor = Color.FromArgb("#143d63"),
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, -3, 0),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                Content = 
                    new Image
                    {
                        Margin = new Thickness(0, 0, 0, 0),
                        HeightRequest = 28,
                        WidthRequest = 28,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center,
                        Source = "pen.png"
                    }
                };

            var last = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Zuletzt_Prefix"] + JavaScriptDateConverter.Convert(long.Parse(od.standdatum)).ToString("dd.MM.yyyy (HH:mm)"),
                TextColor = Color.FromArgb("#00cc00"),
                VerticalTextAlignment = TextAlignment.End,
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 14,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            hzedit.Add(last,0);
            hzedit.Add(editFrame,1);

            var h = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#042d53"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                }
            };
            var v = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions =
                {
                    new RowDefinition{ Height = GridLength.Auto },
                    new RowDefinition{ Height = GridLength.Auto },
                    new RowDefinition{ Height = GridLength.Auto },
                    new RowDefinition{ Height = GridLength.Auto },
                    new RowDefinition{ Height = GridLength.Auto },
                }
            };
            v.Add(lb_nr,0,0);
            v.Add(lb_text,0,1);
            v.Add(typ2,0,2);
            v.Add(hzedit,0,3);
            //v.Children.Add(editFrame,x,x);
            v.Add(hz,0,4);

            h.Add(imageL,0);
            h.Add(v,1);

            var mainFrame = new Border()
            {
                Padding = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(38, 10, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                ClassId = "" + od.id,
            };

            if (func != null)
            {
                editFrame.GestureRecognizers.Clear();
                editFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = od });
            }

            return mainFrame;
        }

        public static Border GetObjektValueInfoElement(ObjektDataWSO od, AppModel model, ICommand func)
        {
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 22,
                WidthRequest = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = GetImageFromTyp(od.typ),
            };
            var lb_nr = new Label()
            {
                Text = od.nr,
                TextColor = Color.FromArgb("#dddddd"),
                Margin = new Thickness(5, -5, -5, 3),
                Padding = new Thickness(5, 5, 5, 5),
                FontSize = 26,
                FontAttributes = FontAttributes.None,
                HorizontalTextAlignment = TextAlignment.End,
                HorizontalOptions = LayoutOptions.Fill,
                LineBreakMode = LineBreakMode.WordWrap,
                CharacterSpacing = 1.05,
                BackgroundColor = Color.FromArgb("#143d63"),
            };
            var lb_text = new Label()
            {
                Text = od.text,
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 5),
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var standParts = (od.stand ?? "").Split(',');
            var zaehlerGanzzahl = new Label
            {
                Text = standParts[0],
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(5, 5, 5, 5),
                FontSize = 26,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
                HorizontalTextAlignment = TextAlignment.End,
                BackgroundColor = Color.FromArgb("#000000"),
            };
            var zaehlerKomma = new Label
            {
                Text = ",",
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0, 5, 0, 5),
                FontSize = 22,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#e14b3a"),
            };
            var zaehlerKommazahl = new Label
            {
                Text = standParts.Length > 1 ? standParts[1] : "",
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0),
                Padding = new Thickness(0, 5, 0, 5),
                FontSize = 26,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#e14b3a"),
            };
            var zaehlerEinheit = new Label
            {
                Text = od.einheit,
                TextColor = Color.FromArgb("#000000"),
                Margin = new Thickness(0),
                Padding = new Thickness(3, 5, 5, 5),
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#e14b3a"),
            };

            var hz = new Grid()
            {
                Padding = new Thickness(0),
                //Margin = new Thickness(-37, 5, -5, -5),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#55ffcc00"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };
            hz.Add(zaehlerGanzzahl, 0);
            hz.Add(zaehlerKomma, 1);
            hz.Add(zaehlerKommazahl, 2);
            hz.Add(zaehlerEinheit, 3);

            var typ2 = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Standort_Prefix"] + od.mieter
                + "\n" + Services.LocalizationResourceManager.Instance["ObjektDataWSO_Standort_Prefix"] + od.mieterb
                + "\n" + Services.LocalizationResourceManager.Instance["ObjektDataWSO_Eichjahr_Prefix"] + od.eich,
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 16,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            var h = new StackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#042d53"),
            };
            var v = new StackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb_nr);
            v.Children.Add(lb_text);
            v.Children.Add(typ2);
            //v.Children.Add(editFrame);
            v.Children.Add(hz);

            h.Children.Add(imageL);
            h.Children.Add(v);

            var mainFrame = new Border()
            {
                Padding = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(38, 10, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                ClassId = "" + od.id,
            };

            //if (func != null)
            //{
            //    editFrame.GestureRecognizers.Clear();
            //    editFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = od });
            //}

            return mainFrame;
        }

        private static CustomEntry entryanzahl;
        public static StackLayout EditObjektValueField(ObjektDataWSO od, AppModel model, ICommand func, ICommand funcLight, ICommand funcCam)
        {
            model.allAblesegrundStack = new Dictionary<int, Switch>();
            

            var refreshFrame = new Border()
            {
                HeightRequest = 45,
                WidthRequest = 45,
                BackgroundColor = Color.FromArgb("#143d63"),
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, -3, 0),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                Content = new Image
                {
                    Margin = new Thickness(0,0,0,0),
                    HeightRequest = 28,
                    WidthRequest = 28,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    Source = "refresh.png"
                }
            };


            var parsedStand = ParseStand(od.stand);
            entryanzahl = new CustomEntry()
            {
                Margin = new Thickness(10, 0, 0, 0),
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Start,
                TextColor = Colors.White,
                FontSize = 30,
                Keyboard = Keyboard.Numeric,
                HeightRequest = 60,
                MinimumWidthRequest = 100,
                Text = Utils.formatDEStr3(parsedStand > 0 ? parsedStand : 0),
                HorizontalTextAlignment = TextAlignment.End,
                BackgroundColor = Color.FromArgb("#333333")
            };

            od.firstStand = Utils.formatDEStr3(parsedStand > 0 ? parsedStand : 0);
            entryanzahl.ReturnCommandParameter = od;
            entryanzahl.Unfocused -= ValueChange;
            entryanzahl.Unfocused += ValueChange;
            entryanzahl.TextChanged -= ValueChanged;
            entryanzahl.TextChanged += ValueChanged;





            var zaehlerEinheitEdit = new Label
            {
                Text = od.einheit,
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0, 0, 5, 0),
                Padding = new Thickness(3, 5, 5, 5),
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Color.FromArgb("#333333"),
            };
            var hanzahl = new Grid()
            {
                Padding = new Thickness(5, 5, 0, 5),
                Margin = new Thickness(0, 0, 0, 0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                ColumnDefinitions = 
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };
            hanzahl.Add(refreshFrame,0);
            hanzahl.Add(entryanzahl,1);
            hanzahl.Add(zaehlerEinheitEdit,2);

            var vanzahl = new VerticalStackLayout()
            {
                Padding = new Thickness(5, 5, 0, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#55042d53")
            };

            vanzahl.Children.Add(hanzahl);
            refreshFrame.GestureRecognizers.Clear();
            refreshFrame.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    var refreshedStand = ParseStand(od.stand);
                    entryanzahl.Text = Utils.formatDEStr3(refreshedStand > 0 ? refreshedStand : 0);
                    od.firstStand = Utils.formatDEStr3(refreshedStand > 0 ? refreshedStand : 0);
                })
            });

            var l1 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Jahresendablesung_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 125, MinimumWidthRequest = 125, VerticalOptions = LayoutOptions.Center };
            var r1 = new Switch { IsToggled = true, InputTransparent = true };
            model.allAblesegrundStack.Add(1, r1);
            var h1 = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l1, r1 }
            };
            h1.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l1, 1);
                })
            });
            var l2 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Ablesung_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 95, MinimumWidthRequest = 95, VerticalOptions = LayoutOptions.Center };
            var r2 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(2, r2);
            var h2 = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l2, r2 }
            };
            h2.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l2, 2);
                })
            });
            var l3 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Erstablesung_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 125, MinimumWidthRequest = 125, VerticalOptions = LayoutOptions.Center };
            var r3 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(3, r3);
            var h3 = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l3, r3 }
            };
            h3.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l3, 3);
                })
            });
            var l4 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Zwischenstand_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 95, MinimumWidthRequest = 95, VerticalOptions = LayoutOptions.Center };
            var r4 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(4, r4);
            var h4 = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l4, r4 }
            };
            h4.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l4, 4);
                })
            });

            var l5 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Zaehlerwechsel_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 125, MinimumWidthRequest = 125, VerticalOptions = LayoutOptions.Center };
            var r5 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(5, r5);
            var h5 = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l5, r5 }
            };
            h5.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l5, 5);
                })
            });
            var l6 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Auffuellung_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 95, MinimumWidthRequest = 95, VerticalOptions = LayoutOptions.Center };
            var r6 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(6, r6);
            var h6 = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l6, r6 }
            };
            h6.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l6, 6);
                })
            });

            var l7 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_MieterNutzerwechsel_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 125, MinimumWidthRequest = 125, VerticalOptions = LayoutOptions.Center };
            var r7 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(7, r7);
            var h7 = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l7, r7 }
            };
            h7.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l7, 7);
                })
            });

            var l8 = new Label { Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_Kontrolle_Label"], TextColor = Color.FromArgb("#cccccc"), WidthRequest = 95, MinimumWidthRequest = 95, VerticalOptions = LayoutOptions.Center };
            var r8 = new Switch { IsToggled = false, InputTransparent = true };
            model.allAblesegrundStack.Add(8, r8);
            var h8 = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 5,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { l8, r8 }
            };
            h8.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(() =>
                {
                    radioChange2(model, od, l8, 8);
                })
            });

            var m1 = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(5, 2, 5, 2),
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { h1, h2 }
            };
            var m2 = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(5, 2, 5, 2),
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { h3, h4 }
            };
            var m3 = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(5, 2, 5, 2),
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { h5, h6 }
            };
            var m4 = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(5, 2, 5, 2),
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Fill,
                Children = { h7, h8 }
            };

            var stackRadio = new VerticalStackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0, 5, 0, 5),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Children = { m1, m2, m3, m4 }
            };

            vanzahl.Children.Add(stackRadio);



            var stackBtn = new HorizontalStackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent
            };


            var saveFrame = new Border()
            {
                BackgroundColor = Color.FromArgb("#143d63"),
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Padding = new Thickness(1),
                Margin = new Thickness(8, 15, 8, 10),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                Content = new StackLayout
                {
                    Padding = new Thickness(2, 2, 10, 2),
                    Margin = new Thickness(0),
                    HeightRequest = 40,
                    BackgroundColor = Color.FromArgb("#04532d"),
                    HorizontalOptions = LayoutOptions.Fill,
                    Orientation = StackOrientation.Horizontal,
                    Children =
                    {
                        new Image
                        {
                            Margin = new Thickness(5,0,5,0),
                            HeightRequest = 30,
                            WidthRequest = 30,
                            Source = "check_white.png",
                            VerticalOptions = LayoutOptions.Center,
                        },
                        new Label
                        {
                            Text = Services.LocalizationResourceManager.Instance["ObjektDataWSO_JetztUebernehmen_Upper"], FontSize = 16, TextColor = Colors.White,
                            Padding = new Thickness(0),
                            Margin = new Thickness(0,2,0,0),
                            VerticalOptions = LayoutOptions.Center,
                        }
                    }
                }
            };

            if (func != null)
            {
                saveFrame.GestureRecognizers.Clear();
                saveFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = od });
            }

            var flashlightFrame = new Border()
            {
                BackgroundColor = Color.FromArgb("#041d43"),
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Padding = new Thickness(1),
                Margin = new Thickness(0, 17, 5, 10),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                Content = new StackLayout
                {
                    BackgroundColor = Color.FromArgb("#042d53"),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Fill,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    HeightRequest = 40,
                    WidthRequest = 40,
                    Spacing = 0,
                    Children = { new Image
                        {
                            VerticalOptions = LayoutOptions.Center,
                            HorizontalOptions = LayoutOptions.Center,
                            Margin = new Thickness(0,3,0,0),
                            HeightRequest = 30,
                            WidthRequest = 30,
                            Source = "flashlight.png"
                        }
                    }
                }
            };

            if (funcLight != null)
            {
                flashlightFrame.GestureRecognizers.Clear();
                flashlightFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = funcLight, CommandParameter = od });
            }
            var camFrame = new Border()
            {
                BackgroundColor = Color.FromArgb("#041d43"),
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Padding = new Thickness(1),
                Margin = new Thickness(5, 17, 5, 10),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                Content = new StackLayout
                {
                    BackgroundColor = Color.FromArgb("#042d53"),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Fill,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    HeightRequest = 40,
                    WidthRequest = 40,
                    Spacing = 0,
                    Children = { new Image
                        {
                            VerticalOptions = LayoutOptions.Center,
                            HorizontalOptions = LayoutOptions.Center,
                            Margin = new Thickness(0,3,0,0),
                            HeightRequest = 30,
                            WidthRequest = 30,
                            Source = "cam.png"
                        }
                    }
                }
            };

            if (funcCam != null)
            {
                camFrame.GestureRecognizers.Clear();
                camFrame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = funcCam, CommandParameter = od });
            }


            stackBtn.Children.Add(saveFrame);
            stackBtn.Children.Add(flashlightFrame);
            stackBtn.Children.Add(camFrame);

            vanzahl.Children.Add(stackBtn);

            var stack = new StackLayout
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Children = { vanzahl
                }
            };
            return stack;
        }

        public static void radioChange2(AppModel model, ObjektDataWSO od, Label l, int i)
        {
            od.ablesegrund = l.Text;
            model.allAblesegrundStack[1].IsToggled = false;
            model.allAblesegrundStack[2].IsToggled = false;
            model.allAblesegrundStack[3].IsToggled = false;
            model.allAblesegrundStack[4].IsToggled = false;
            model.allAblesegrundStack[5].IsToggled = false;
            model.allAblesegrundStack[6].IsToggled = false;
            model.allAblesegrundStack[7].IsToggled = false;
            model.allAblesegrundStack[8].IsToggled = false;
            model.allAblesegrundStack[i].IsToggled = true;
        }


        static bool _updatingAnzahl;

        public static void ValueChanged(object sender, TextChangedEventArgs e)
        {
            if (_updatingAnzahl) return;

            var entry = (CustomEntry)sender;
            var od = (ObjektDataWSO)entry.ReturnCommandParameter;

            // Wichtig: nicht entryanzahl verwenden, sondern sender/entry
            entry.Dispatcher.Dispatch(() =>
            {
                if (_updatingAnzahl) return;
                _updatingAnzahl = true;
                try
                {
                    var raw = (entry.Text ?? "").Replace(".", "").Replace(",", "");
                    if (string.IsNullOrWhiteSpace(raw)) raw = "0";

                    if (!decimal.TryParse(raw, out var v)) v = 0m;

                    var formatted = Utils.formatDEStr3(v / 1000m);

                    if (entry.Text != formatted)
                        entry.Text = formatted;

                    od.firstStand = entry.Text;
                }
                finally
                {
                    _updatingAnzahl = false;
                }
            });
        }
        static bool _updating;

        //public static void ValueChanged(object sender, TextChangedEventArgs e)
        //{
        //    if (_updating) return;

        //    var entry = (CustomEntry)sender;
        //    var od = (ObjektDataWSO)entry.ReturnCommandParameter;

        //    // Optional: wenn nichts geändert wurde, raus
        //    if (e.NewTextValue == null)
        //        return;

        //    // Nur auf wirklich geänderte Eingabe reagieren
        //    // (verhindert unnötige Zyklen)
        //    entry.Dispatcher.Dispatch(() =>
        //    {
        //        if (_updating) return;
        //        _updating = true;
        //        try
        //        {
        //            var raw = (entry.Text ?? "").Replace(".", "").Replace(",", "");
        //            if (string.IsNullOrWhiteSpace(raw))
        //                raw = "0";

        //            if (!decimal.TryParse(raw, out var v))
        //                v = 0;

        //            var t = v / 1000m;
        //            var formatted = Utils.formatDEStr3(t);

        //            if (entry.Text != formatted)
        //                entry.Text = formatted;

        //            od.firstStand = entry.Text;
        //        }
        //        finally
        //        {
        //            _updating = false;
        //        }
        //    });
        //}

        //public static void ValueChanged(object sender, TextChangedEventArgs e)
        //{
        //    var entry = (CustomEntry)sender;
        //    var od = (ObjektDataWSO)entry.ReturnCommandParameter;
        //    entryanzahl.TextChanged -= ValueChanged;
        //    try
        //    {
        //        char[] allowedChars = { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };
        //        string text = entryanzahl.Text.Replace(".", "").Replace(",", "");
        //        if (String.IsNullOrWhiteSpace(text)) { text = "0,000"; }
        //        var t = decimal.Parse(text) / 1000;
        //        entryanzahl.Text = Utils.formatDEStr3(t);
        //        od.firstStand = entryanzahl.Text;
        //    }
        //    finally
        //    {
        //        entryanzahl.TextChanged += ValueChanged;
        //    }
        //}
        //public static void ValueChange(object sender, FocusEventArgs e)
        //{
        //    var entry = (CustomEntry)sender;
        //    var od = (ObjektDataWSO)entry.ReturnCommandParameter;
        //    try
        //    {
        //        entry.Text = (entry.Text.Substring(0, 1) == "." ? entry.Text.Substring(1) : entry.Text);
        //        entry.Text = (entry.Text.Substring(0, 1) == "," ? "0" + entry.Text : entry.Text);
        //        entry.Text = Utils.formatDEStr3(decimal.Parse(entry.Text));
        //    }
        //    catch (Exception)
        //    {
        //        od.firstStand = "1,000";
        //        return;
        //    }
        //    od.firstStand = entry.Text;
        //}
        public static void ValueChange(object sender, FocusEventArgs e)
        {
            var entry = (CustomEntry)sender;
            var od = (ObjektDataWSO)entry.ReturnCommandParameter;

            try
            {
                var text = entry.Text ?? "";

                if (text.StartsWith(".")) text = text.Substring(1);
                if (text.StartsWith(",")) text = "0" + text;

                if (string.IsNullOrWhiteSpace(text))
                    text = "0";

                if (!decimal.TryParse(text, out var val))
                    val = 0;

                entry.Text = Utils.formatDEStr3(val);
                od.firstStand = entry.Text;
            }
            catch
            {
                od.firstStand = "1,000";
            }
        }

        public static Grid GetTypInfoElement(ObjektDataWSO od, ICommand func, AbsoluteLayout overlay, bool isVis = false, List<ObjektDataWSO> data = null)
        {

            var count = data.Count(_ => _.typ == od.typ);
            var gh = new Grid
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 10, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                //BackgroundColor = Color.FromArgb("#90144d73"),
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                }
            };

            var g = new Grid
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 10, 0, 0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#90144d73"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                }
            };

            g.Add(new Image
            {
                Margin = new Thickness(0, 0, 10, 0),
                HeightRequest = 28,
                WidthRequest = 28,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = GetImageFromTyp(od.typ)
            }, 0);
            g.Add(new Label
            {
                Text = od.typ + " (" + count + ")",
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Fill,
                FontSize = 18,
                TextColor = Colors.White,
                HorizontalTextAlignment = TextAlignment.Start,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0, 0, 0, 0)
            }, 1);
            var i = new Image
            {
                Margin = new Thickness(0, 0, 10, 0),
                HeightRequest = 28,
                WidthRequest = 28,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = "back2_img.png"
            };
            g.Add(i, 2);

            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = isVis,
            };

            g.GestureRecognizers.Clear();
            g.GestureRecognizers.Add(new TapGestureRecognizer()
            {
                Command = new Command(async () =>
                {
                    await OpenOD(od, stack, i, func, overlay, data);
                })
            });

            gh.Add(g,0,0);
            gh.Add(stack,0,1);

            return gh;
        }

        public async static Task OpenOD(ObjektDataWSO od, VerticalStackLayout stack, Image i, ICommand func, AbsoluteLayout overlay, List<ObjektDataWSO> data)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);


            if (i.Source.ToString().Contains("back2_img.png"))
            {
                i.Source = "down2_img.png";
                
                stack.Children.Clear();

                data.ForEach(odl =>
                {
                    if (odl.typ == od.typ)
                    {
                        stack.Children.Add(GetCardView(odl, func));
                    }
                });
                stack.IsVisible = true;
            }
            else
            {
                i.Source = "back2_img.png";
                stack.IsVisible = false;
                stack.Children.Clear();
            }
            await Task.Delay(1);
            overlay.IsVisible = false;
        }


        public static ImageSource GetImageFromTyp(string typ)
        {
            switch (typ)
            {
                case "Strom":
                    return "z_strom.png";

                case "Gas":
                    return "z_gas.png";

                case "Wasser":
                    return "z_wasser.png";

                case "Öl":
                    return "z_oil.png";

                case "Heizung":
                    return "z_heizung.png";

                case "Fernwärme":
                    return "z_fernwaerme.png";

                default:
                    return "object_values.png";
            }
        }


        /// <summary>
        /// Fügt ein ObjektDataWSO zum Upload-Stack hinzu
        /// </summary>
        public static bool ToUploadStack(AppModel model, ObjektDataWSO od)
        {
            try
            {
                if (model == null || od == null)
                {
                    AppModel.Logger?.Error("ToUploadStack ObjektDataWSO: model or od is null");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    AppModel.Logger?.Error("ToUploadStack ObjektDataWSO: CustomerNumber is null");
                    return false;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/objectvalueupload/"
                );

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                string filePath = Path.Combine(directoryPath, $"{od.ticks}.ipm");

                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Include,
                    DefaultValueHandling = DefaultValueHandling.Include,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                };

                string jsonString = JsonConvert.SerializeObject(od, jsonSettings);
                File.WriteAllText(filePath, jsonString);

                // UI Update
                if (AppModel.Instance?.MainPage != null)
                {
                    AppModel.Instance.SetAllSyncStateSafe();
                }

                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ToUploadStack ObjektDataWSO");
                return false;
            }
        }

        /// <summary>
        /// Zählt die Anzahl der ObjektDataWSO im Upload-Stack
        /// </summary>
        public static int CountFromStackFrom(Int32 customerId)
        {
            try
            {
                if (customerId <= 0)
                {
                    return 0;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + customerId + "/objectvalueupload/"
                );

                if (Directory.Exists(directoryPath))
                {
                    return Directory.GetFiles(directoryPath, "*.ipm").Length;
                }

                return 0;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: CountFromStack ObjektDataWSO");
                return 0;
            }
        }

        /// <summary>
        /// Zählt die Anzahl der ObjektDataWSO im Upload-Stack
        /// </summary>
        public static int CountFromStack()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AppModel.Instance?.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return 0;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + AppModel.Instance.SettingModel.SettingDTO.CustomerNumber + "/objectvalueupload/"
                );

                if (Directory.Exists(directoryPath))
                {
                    return Directory.GetFiles(directoryPath, "*.ipm").Length;
                }

                return 0;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: CountFromStack ObjektDataWSO");
                return 0;
            }
        }

        /// <summary>
        /// Lädt alle ObjektDataWSO aus dem Upload-Stack
        /// </summary>
        public static List<ObjektDataWSO> LoadAllFromUploadStack(AppModel model)
        {
            List<ObjektDataWSO> list = new List<ObjektDataWSO>();

            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return list;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/objectvalueupload/"
                );

                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "*.ipm");

                    if (files != null && files.Length > 0)
                    {
                        foreach (var file in files)
                        {
                            var od = LoadFromUploadStack(model, file);
                            if (od != null)
                            {
                                list.Add(od);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadAllFromUploadStack ObjektDataWSO");
            }

            return list;
        }

        /// <summary>
        /// Lädt ein einzelnes ObjektDataWSO aus dem Upload-Stack
        /// </summary>
        private static ObjektDataWSO LoadFromUploadStack(AppModel model, string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                    return null;
                }

                var jsonSettings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Include,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                string jsonString = File.ReadAllText(filename);
                if (string.IsNullOrWhiteSpace(jsonString))
                    return null;
                return JsonConvert.DeserializeObject<ObjektDataWSO>(jsonString, jsonSettings);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, $"ERROR: LoadFromUploadStack ObjektDataWSO - {filename}");
                return null;
            }
        }

        /// <summary>
        /// Löscht ein ObjektDataWSO aus dem Upload-Stack
        /// </summary>
        public static bool DeleteFromUploadStack(AppModel model, ObjektDataWSO od)
        {
            try
            {
                if (od == null || model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return false;
                }

                string filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/objectvalueupload/" + od.ticks + ".ipm"
                );

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);

                    // UI Update
                    if (AppModel.Instance?.MainPage != null)
                    {
                        AppModel.Instance.SetAllSyncStateSafe();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: DeleteFromUploadStack ObjektDataWSO");
                return false;
            }
        }

        /// <summary>
        /// Löscht alle ObjektDataWSO aus dem Upload-Stack
        /// </summary>
        public static bool ClearUploadStack(AppModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return false;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/objectvalueupload/"
                );

                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "*.ipm");

                    foreach (var file in files)
                    {
                        File.Delete(file);
                    }

                    // UI Update
                    if (AppModel.Instance?.MainPage != null)
                    {
                        AppModel.Instance.SetAllSyncStateSafe();
                    }

                    AppModel.Logger?.Info($"Cleared upload stack: {files.Length} ObjektDataWSO files deleted");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ClearUploadStack ObjektDataWSO");
                return false;
            }
        }

        /// <summary>
        /// Lädt alle ObjektDataWSO aus dem Upload-Stack als JSON
        /// </summary>
        public static string LoadAllFromUploadStack_AsJson(AppModel model)
        {
            try
            {
                var list = LoadAllFromUploadStack(model);
                return JsonConvert.SerializeObject(list, Formatting.Indented);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadAllFromUploadStack_AsJson ObjektDataWSO");
                return "[]";
            }
        }

        /// <summary>
        /// Holt das älteste ObjektDataWSO aus dem Stack
        /// </summary>
        public static ObjektDataWSO GetOldestFromStack(AppModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.SettingModel?.SettingDTO?.CustomerNumber))
                {
                    return null;
                }

                string directoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ipm/" + model.SettingModel.SettingDTO.CustomerNumber + "/objectvalueupload/"
                );

                if (Directory.Exists(directoryPath))
                {
                    var files = Directory.GetFiles(directoryPath, "*.ipm")
                        .OrderBy(f => File.GetCreationTime(f))
                        .ToList();

                    if (files.Any())
                    {
                        return LoadFromUploadStack(model, files.First());
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: GetOldestFromStack ObjektDataWSO");
                return null;
            }
        }

        /// <summary>
        /// Prüft ob der Upload-Stack leer ist
        /// </summary>
        public static bool IsUploadStackEmpty()
        {
            return CountFromStack() == 0;
        }



    }


    public class ObjektDataUploadService
    {
        private readonly HttpClient _httpClient;

        public ObjektDataUploadService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<bool> ProcessUploadStackAsync()
        {
            try
            {
                var dataList = ObjektDataWSO.LoadAllFromUploadStack(AppModel.Instance);

                if (dataList == null || dataList.Count == 0)
                {
                    return true; // Nichts zu tun
                }

                int successCount = 0;

                foreach (var data in dataList)
                {
                    var success = await UploadDataAsync(data);

                    if (success)
                    {
                        ObjektDataWSO.DeleteFromUploadStack(AppModel.Instance, data);
                        successCount++;
                    }
                }

                AppModel.Logger?.Info($"ObjektData Upload: {successCount}/{dataList.Count} erfolgreich");
                return successCount == dataList.Count;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ProcessUploadStackAsync ObjektData");
                return false;
            }
        }

        private async Task<bool> UploadDataAsync(ObjektDataWSO data)
        {
            try
            {
                string jsonRequest = JsonConvert.SerializeObject(data);
                var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    "https://api.example.com/objektdata",
                    content
                );

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: UploadDataAsync");
                return false;
            }
        }
    }


}
