using iPMCloud.Mobile.vo;
using Microsoft.Maui.Controls;
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Input;

namespace iPMCloud.Mobile
{
    [Serializable]
    public class LeistungWSO
    {
        public Int32 id = 0;
        public Int32 gruppeid;
        public Int32 kategorieid;
        public Int32 auftragid;
        public Int32 objektid;
        public string type = "";
        public string beschreibung = "";
        public string timeval = "1x wöchentlich";
        public int del = 0;
        public int timevaldays = 7;
        public string lastwork = "0";
        public long lastworkNumber = 0;
        public int winterservice = 0;
        public int dstd = 0;
        public int dmin = 0;

        public string anzahl = "1,00";
        public string produktAnzahl = "1,00";
        public string einheit = "std";
        public string notiz = "";
        public string art = "Leistung";
        public string workat = "";

        public int nichtpauschal = 0;
        public int muell = 0;

        public bool selected = false;
        public bool disabled = false;
        public bool hasChanged = false;

        public bool isInTodoVisible = true;
        public double _prio = 100000000;

        public InOutWSO inout;
        public LeistungExtWSO ext;

        [NonSerialized]
        public BuildingWSO objekt = null;
        [NonSerialized]
        public Prio prio = new Prio();
        [NonSerialized]
        public LeistungInWorkWSO leiInWork = null;

        [NonSerialized]
        public int bildRestCount = -1;
        public LeistungWSO() { }

        public List<BemerkungWSO> bemerkungen = null;

        public string GetMobileText()
        {
            if (ext != null)
            {
                if (!String.IsNullOrWhiteSpace(ext.anweisung))
                {
                    // Anweisung gefüllt
                    if (!String.IsNullOrWhiteSpace(ext.anweisungLang) && AppModel.Instance.AppControll.translation)
                    {
                        // Übersetzter Text gefüllt
                        return AppModel.Instance.Lang.lang == "de" ? ext.anweisung : ext.anweisungLang;
                    }
                    else
                    {
                        return ext.anweisung;
                    }
                }
                else
                {
                    if (!String.IsNullOrWhiteSpace(ext.anweisungLang) && AppModel.Instance.AppControll.translation)
                    {
                        return AppModel.Instance.Lang.lang == "de" ? beschreibung : ext.anweisungLang;
                    }
                    else
                    {
                        return beschreibung;
                    }
                }
            }
            else
            {
                ext = new LeistungExtWSO();
                return beschreibung;
            }
        }

        public string GetMobileLangText()
        {
            if (ext != null)
            {
                if (!String.IsNullOrWhiteSpace(ext.anweisungLang))
                {
                    // Übersetzter Text gefüllt
                    return ext.anweisungLang;
                }
                else
                {
                    return "";
                }
            }
            else
            {
                ext = new LeistungExtWSO();
                return GetMobileOriginalText();
            }
        }

        public string GetMobileOriginalText()
        {
            if (ext != null)
            {
                if (!String.IsNullOrWhiteSpace(ext.anweisung))
                {
                    return ext.anweisung;
                }
                else
                {
                    return beschreibung;
                }
            }
            else
            {
                ext = new LeistungExtWSO();
                return beschreibung;
            }
        }


        public static StackLayout GetPositionListView(AppModel model, ICommand func)
        {
            var stack = new StackLayout
            {
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };
            model.allPositionInShowingListView.Clear();
            model.LastSelectedCategory.leistungen = model.LastSelectedCategory.leistungen.OrderBy(s => s.prio?.days ?? int.MaxValue).ToList();//.ThenBy(s => s.Name);
            model.LastSelectedCategory.leistungen.ForEach(pos =>
            {
                bool inWork = false;
                if (model.allPositionInWork != null)
                {
                    var foundInWork = model.allPositionInWork.leistungen.Find(l => l.id == pos.id);
                    inWork = foundInWork != null;
                }
                var stackPos = inWork ? GetInWorkPositionCardView(pos, model, func) : (pos.disabled ? GetDisabledPositionCardView(pos, model, func) : (pos.selected ? GetSelectedPositionCardView(pos, model, func) : GetPositionCardView(pos, model, func)));
                model.allPositionInShowingListView.Add(pos.id, stackPos);
                stack.Children.Add(stackPos);
            });
            return stack;
        }
        public static Border GetPositionCardView(LeistungWSO pos, AppModel model, ICommand func)
        {
            pos.prio ??= new Prio();
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };

            var imgInfo = new Image
            {
                Margin = new Thickness(5, 0, 5, 2),
                HeightRequest = 32,
                WidthRequest = 32,
                Opacity = 0.7,
                Source = "ic_info_b.png",//AppModel._Instance.imagesBase.InfoCircle,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Start,
                IsVisible = !String.IsNullOrWhiteSpace(pos.notiz)
            };
            imgInfo.GestureRecognizers.Clear();
            var t_imgInfo = new TapGestureRecognizer();
            t_imgInfo.Tapped += (object o, TappedEventArgs ev) => { AppModel.Instance.MainPage.OpenLeistungInfoDialog(pos); };
            imgInfo.GestureRecognizers.Add(t_imgInfo);

            var hInfo = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent
            };


            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var direkt = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1",
            };
            var last = "";
            if (pos.muell == 1 && pos.inout != null)
            {
                if (pos.inout.last != "0")
                {
                    DateTime d = JavaScriptDateConverter.Convert(long.Parse(pos.inout.last));
                    last = d.ToString("dd.MM.yyyy");
                }
                else
                {
                    last = Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"];
                }
            }
            else
            {
                last = (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]);
            }
            hInfo.Children.Add(imgInfo);

            var grid = new Grid()
            {
                Padding = new Thickness(5),
                Margin = new Thickness(0),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                ClassId = "" + pos.id,
                RowSpacing = 0,
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb(pos.nichtpauschal == 1 ? "#044320" : "#042d53"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                },
            };
            var hmuell = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HeightRequest = 1,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = pos.muell == 1
            };
            var imageMuellSign2 = new Image
            {
                Margin = new Thickness(0, -12, 0, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "muell_sign.png",
            };
            var imageMuellSign = new Image
            {
                Margin = new Thickness(0, -12, -8, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = pos.muell == 1 ? (pos.inout.inout == 1 ? "muell_out_tonne.png" : "muell_in_tonne.png") : null,
            };
            hmuell.Children.Add(imageMuellSign);
            hmuell.Children.Add(imageMuellSign2);
            var v = new VerticalStackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            if (pos.type == "1")
            {
                v.Children.Add(direkt);
            }
            var typ = new Label
            {
                Text = pos.timeval + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + last,
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            v.Children.Add(typ);

            if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            {
                v.Children.Add(GetWarningLineText(pos.prio.warnText, pos.prio.barColor));
            }

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(pos.prio.badgeColor),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                Margin = new Thickness(28, -3, 0, 0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 9 },
                IsVisible = pos.prio.showBadge && (pos.prio.days > 10000000 ? false : true),
                Content = new Label
                {
                    Text = Int32.Parse((pos.prio.days > 10000000 ? "0" : pos.prio.days + "")).ToString(),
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
            grid.Add(badge,0,0);
            grid.Add(v,1,0);
            grid.Add(hmuell, 2, 0);
            grid.Add(hInfo, 3, 0);

            if (func != null)
            {
                grid.GestureRecognizers.Clear();
                grid.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = pos });
            }

            return new Border
            {
                ClassId = "" + pos.id,
                Content = grid,
                Padding = new Thickness(0),
                Margin = new Thickness(0, 15, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
            };
        }
        public static Border GetSelectedPositionCardView(LeistungWSO pos, AppModel model, ICommand func)
        {
            pos.prio ??= new Prio();
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var imageR = new Image
            {
                Margin = new Thickness(5, 0, 0, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = "check_white.png"
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            var direkt = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1",
            };
            var typ = new Label
            {
                Text = pos.timeval + "" + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            var h = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#333333"),
                ClassId = "" + pos.id,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                },
            };
            var hmuell = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HeightRequest = 1,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = pos.muell == 1
            };
            var imageMuellSign = new Image
            {
                Margin = new Thickness(0, -32, -32, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "muell_sign.png",
            };
            hmuell.Children.Add(imageMuellSign);
            var v = new StackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            v.Children.Add(direkt);
            v.Children.Add(typ);

            if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            {
                v.Children.Add(GetWarningLineText(pos.prio.warnText, pos.prio.badgeColor));
            }


            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(pos.prio.badgeColor),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                Margin = new Thickness(28, -1, 0, 0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 9 },
                IsVisible = pos.prio.showBadge && (pos.prio.days > 10000000 ? false : true),
                Content = new Label
                {
                    Text = Int32.Parse((pos.prio.days > 10000000 ? "0" : pos.prio.days + "")).ToString(),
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
            h.Add(imageL,0,0);
            h.Add(badge,0,0);
            h.Add(v,1,0);
            h.Add(hmuell, 2, 0);
            h.Add(imageR,3,0);

            if (func != null)
            {
                h.GestureRecognizers.Clear();
                h.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = pos });
            }

            return new Border
            {
                ClassId = "" + pos.id,
                Content = h,
                Padding = new Thickness(0),
                Margin = new Thickness(0, 15, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
            };
        }
        public static Border GetDisabledPositionCardView(LeistungWSO pos, AppModel model, ICommand func)
        {
            pos.prio ??= new Prio();
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var hi = new HorizontalStackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HeightRequest = 32,
                WidthRequest = 1,
                BackgroundColor = Colors.Transparent,
            };
            var imageR = new Image
            {
                Margin = new Thickness(-32, 0, 0, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "disable_red.png",
            };
            hi.Children.Add(imageR);

            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var status = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1",
            };
            var typ = new Label
            {
                Text = pos.timeval + "" + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            var h = new Grid()
            {
                Padding = new Thickness(5),
                Margin = new Thickness(0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#333333"),
                Opacity = 0.5,
                IsEnabled = false,
                ClassId = "" + pos.id,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                },
            };
            var hmuell = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HeightRequest = 1,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = pos.muell == 1
            };
            var imageMuellSign2 = new Image
            {
                Margin = new Thickness(0, -32, 0, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "muell_sign.png",
            };
            var imageMuellSign = new Image
            {
                Margin = new Thickness(0, -32, -8, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = pos.muell == 1 ? (pos.inout.inout == 1 ? "muell_out_tonne.png" : "muell_in_tonne.png") : null,
            };
            hmuell.Children.Add(imageMuellSign);
            hmuell.Children.Add(imageMuellSign2);
            var v = new VerticalStackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            v.Children.Add(status);
            v.Children.Add(typ);

            if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            {
                v.Children.Add(GetWarningLineText(pos.prio.warnText, pos.prio.badgeColor));
            }

            //v.Children.Add(hmuell);

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(pos.prio.badgeColor),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                Margin = new Thickness(28, -3, 0, 0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 9 },
                IsVisible = pos.prio.showBadge && (pos.prio.days > 10000000 ? false : true),
                Content = new Label
                {
                    Text = Int32.Parse((pos.prio.days > 10000000 ? "0" : pos.prio.days + "")).ToString(),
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
            h.Add(imageL,0,0);
            h.Add(badge,0,0);
            h.Add(v,1,0);
            h.Add(hmuell, 2, 0);
            h.Add(hi,3,0);

            if (func != null)
            {
                h.GestureRecognizers.Clear();
                h.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = pos });
            }

            return new Border
            {
                ClassId = "" + pos.id,
                Content = h,
                Padding = new Thickness(0),
                Margin = new Thickness(0, 15, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
            };
        }
        public static Border GetInWorkPositionCardView(LeistungWSO pos, AppModel model, ICommand func)
        {
            pos.prio ??= new Prio();
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#eeeeee"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            var status = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1",
            };
            var typ = new Label
            {
                Text = pos.timeval + "" + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };
            var grid = new Grid()
            {
                Padding = new Thickness(5),
                Margin = new Thickness(0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#333333"),
                Opacity = 0.8,
                IsEnabled = false,
                ClassId = "" + pos.id,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
            };
            var hmuell = new HorizontalStackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HeightRequest = 1,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = pos.muell == 1
            };
            var imageMuellSign2 = new Image
            {
                Margin = new Thickness(0, -32, 0, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "muell_sign.png",
            };
            var imageMuellSign = new Image
            {
                Margin = new Thickness(0, -32, -8, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = pos.muell == 1 ? (pos.inout.inout == 1 ? "muell_out_tonne.png" : "muell_in_tonne.png") : null,
            };
            hmuell.Children.Add(imageMuellSign);
            hmuell.Children.Add(imageMuellSign2);
            var v = new VerticalStackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            v.Children.Add(status);
            v.Children.Add(typ);

            var warn = GetPositionInWork(pos, model);
            warn.Margin = new Thickness(-35, 5, 0, 0);
            v.Children.Add(warn);

            grid.Add(imageL,0,0);
            grid.Add(v,1,0);
            grid.Add(hmuell, 2, 0);

            if (func != null)
            {
                grid.GestureRecognizers.Clear();
                grid.GestureRecognizers.Add(new TapGestureRecognizer() { Command = func, CommandParameter = pos });
            }

            return new Border
            {
                ClassId = "" + pos.id,
                Content = grid,
                Padding = new Thickness(0),
                Margin = new Thickness(0, 15, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
            };
        }



        public static StackLayout GetPositionAgainListView(AppModel model, ICommand func)
        {
            var stack = new StackLayout
            {
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };

            // Null-Checks hinzufügen
            if (model?.LastSelectedCategoryAgain == null)
            {
                AppModel.Logger?.Error("GetPositionAgainListView: model.LastSelectedCategoryAgain is null");
                return stack;
            }

            if (model.LastSelectedCategoryAgain.leistungen == null)
            {
                AppModel.Logger?.Error("GetPositionAgainListView: model.LastSelectedCategoryAgain.leistungen is null");
                //model.LastSelectedCategoryAgain.leistungen = new List<LeistungWSO>();
                return stack;
            }

            model.LastSelectedCategoryAgain.leistungen = model.LastSelectedCategoryAgain.leistungen.OrderBy(s => s.prio.days).ToList();//.ThenBy(s => s.Name);
            bool isOptionalPos = false;
            model.allPositionAgainInShowingListView.Clear();
            model.LastSelectedCategoryAgain.leistungen.ForEach(pos =>
            {
                bool inWork = false;
                if (model.allPositionInWork != null)
                {
                    var foundInWork = model.allPositionInWork.leistungen.Find(l => l.id == pos.id);
                    inWork = foundInWork != null;
                }
                Border stackPos = null;
                isOptionalPos = (pos.art == "Leistung" && pos.nichtpauschal == 1 || pos.art == "Produkt");

                if (pos.art == "Produkt")
                {
                    stackPos = inWork ? GetInWorkPositionCardView(pos, model, null) : (pos.selected ? GetSelectedPositionCardView(pos, model, func) : GetPositionCardView(pos, model, func));
                }
                else
                {
                    if (model.IsOptionalPosAgain)
                    {
                        stackPos = inWork ? GetInWorkPositionCardView(pos, model, null) : (!isOptionalPos ? GetDisabledPositionCardView(pos, model, null) : (pos.selected ? GetSelectedPositionCardView(pos, model, func) : GetPositionCardView(pos, model, func)));
                    }
                    else
                    {
                        stackPos = inWork ? GetInWorkPositionCardView(pos, model, null) : (isOptionalPos ? GetDisabledPositionCardView(pos, model, null) : (pos.selected ? GetSelectedPositionCardView(pos, model, func) : GetPositionCardView(pos, model, func)));
                    }
                }
                model.allPositionAgainInShowingListView.Add(pos.id, stackPos);
                stack.Children.Add(stackPos);
            });
            return stack;
        }


        public static VerticalStackLayout GetSelectedPositionListViewTicket(AppModel model, ICommand func)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };

            model.allPositionInShowingSmallListView.Clear();

            model.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                LeistungWSO foundInOrderSelected = null;
                o.kategorien.ForEach(c =>
                {
                    if (foundInOrderSelected == null)
                    {
                        foundInOrderSelected = c.leistungen.Find(f => f.selected == true);
                    }
                });
                if (foundInOrderSelected != null)
                {
                    stack.Children.Add(new Border
                    {
                        BackgroundColor = Colors.Gray,
                        HeightRequest = 1,
                        HorizontalOptions = LayoutOptions.Fill,
                        Margin = new Thickness(0, 0, 0, 0)
                    });
                    stack.Children.Add(AuftragWSO.GetOrderInfoElement(o, model));
                    o.kategorien.ForEach(c =>
                    {
                        var foundSelected = c.leistungen.Find(f => f.selected == true);
                        if (foundSelected != null)
                        {
                            stack.Children.Add(new Border
                            {
                                BackgroundColor = Colors.Gray,
                                HeightRequest = 1,
                                HorizontalOptions = LayoutOptions.Fill,
                                Margin = new Thickness(0, 0, 0, 0)
                            });
                            stack.Children.Add(KategorieWSO.GetCategoryInfoElement(c, model));
                            stack.Children.Add(new Border
                            {
                                BackgroundColor = Colors.Gray,
                                HeightRequest = 1,
                                HorizontalOptions = LayoutOptions.Fill,
                                Margin = new Thickness(0, 0, 0, 0)
                            });
                            var positions = c.leistungen.OrderBy(s => s.prio.days).ToList();//.ThenBy(s => s.Name);
                            positions.ForEach(pos =>
                            {
                                if (pos.selected)
                                {
                                    var stackPos = GetSelectedPositionSmallCardViewTicket(o,pos, model, func);
                                    model.allPositionInShowingSmallListView.Add(pos.id, stackPos);
                                    stack.Children.Add(stackPos);
                                }
                            });
                        }
                    });
                }
            });
            return stack;
        }

        public static VerticalStackLayout GetSelectedPositionListView(AppModel model, ICommand func, ICommand funcB)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };

            model.allPositionInShowingSmallListView.Clear();

            model.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                LeistungWSO foundInOrderSelected = null;
                o.kategorien.ForEach(c =>
                {
                    if (foundInOrderSelected == null)
                    {
                        foundInOrderSelected = c.leistungen.Find(f => f.selected == true);
                    }
                });
                if (foundInOrderSelected != null)
                {
                    stack.Children.Add(new Border
                    {
                        BackgroundColor = Colors.Gray,
                        HeightRequest = 1,
                        HorizontalOptions = LayoutOptions.Fill,
                        Margin = new Thickness(0, 0, 0, 0)
                    });
                    stack.Children.Add(AuftragWSO.GetOrderInfoElement(o, model));
                    o.kategorien.ForEach(c =>
                    {
                        var foundSelected = c.leistungen.Find(f => f.selected == true);
                        if (foundSelected != null)
                        {
                            stack.Children.Add(new Border
                            {
                                BackgroundColor = Colors.Gray,
                                HeightRequest = 1,
                                HorizontalOptions = LayoutOptions.Fill,
                                Margin = new Thickness(0, 0, 0, 0)
                            });
                            stack.Children.Add(KategorieWSO.GetCategoryInfoElement(c, model));
                            stack.Children.Add(new Border
                            {
                                BackgroundColor = Colors.Gray,
                                HeightRequest = 1,
                                HorizontalOptions = LayoutOptions.Fill,
                                Margin = new Thickness(0, 0, 0, 0)
                            });
                            var positions = c.leistungen.OrderBy(s => s.prio.days).ToList();//.ThenBy(s => s.Name);
                            positions.ForEach(pos =>
                            {
                                if (pos.selected)
                                {
                                    var stackPos = GetSelectedPositionSmallCardView(pos, model, func, funcB);
                                    model.allPositionInShowingSmallListView.Add(pos.id, stackPos);
                                    stack.Children.Add(stackPos);
                                }
                            });
                        }
                    });
                }
            });
            return stack;
        }

        public static SwipeView GetSelectedPositionSmallCardViewTicket(AuftragWSO o,LeistungWSO leistung, AppModel model, ICommand func)
        {
            bool isTicket = o.bezeichnung.Contains("Ticket #");

            var item = new SwipeItem
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Remove_Text"],
                IconImageSource = "trash.png",
                BackgroundColor = Colors.DarkRed,
                Command = func,
                CommandParameter = leistung,
            };
            var swipeItems = new SwipeItems
            {
                Mode = SwipeMode.Execute,
            };
            swipeItems.Add(item);
            var swipe = new SwipeView
            {
                Margin = new Thickness(34, 1, 0, 1),
                BackgroundColor = Colors.Transparent,
                RightItems = swipeItems,
            };



            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (leistung.art == "Leistung" ? "leistung_symbol.png" :
                            (leistung.art == "Produkt" ? "produkt_symbol.png" :
                                (leistung.art == "Texte" ? "text_symbol.png" :
                                (leistung.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            //var _removeBtn = new ImageButton
            //{
            //    Margin = new Thickness(2, 0, 0, 0),
            //    HeightRequest = 24,
            //    WidthRequest = 24,
            //    VerticalOptions = LayoutOptions.Start,
            //    HorizontalOptions = LayoutOptions.Start,
            //    Source = "x_image_bold_red.png",
            //    BackgroundColor = Colors.Transparent,
            //    Command = func,
            //    CommandParameter = leistung
            //};

            var lb = new Label()
            {
                Text = leistung.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HeightRequest = 34,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var status = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + leistung.dstd.ToString("00") + ":" + leistung.dmin.ToString("00"),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = leistung.type == "1" && leistung.art != "Produkt",
            };
            var vGrid = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions = {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
            };
            vGrid.Add(lb,0,0);
            vGrid.Add(status,0,1);

            
            if (leistung.art == "Produkt")
            {
                var vAnzahlGrid = new Grid()
                {
                    Padding = new Thickness(5, 2, 5, 0),
                    Margin = new Thickness(0, 5, 0, 0),
                    RowSpacing = 0,
                    BackgroundColor = Color.FromArgb("#144d73"),
                    RowDefinitions = {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                };
                var lbanzahl = new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Prefix"] + Utils.getEinheitStr(leistung.einheit) + Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Suffix"],
                    TextColor = Color.FromArgb("#aaaaaa"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 11,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                };
                var lbanzahl2 = new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_CountInputHint_Text"],
                    TextColor = Color.FromArgb("#ffcc00"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 14, 
                    LineBreakMode = LineBreakMode.WordWrap,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                    IsVisible = isTicket && leistung.nichtpauschal == 1,
                };

                decimal initAnzahl = decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ?
                    decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1;
                decimal defaultAnzahl = isTicket && leistung.nichtpauschal == 1 ? 0 : initAnzahl;
                if(isTicket && leistung.nichtpauschal == 1) { leistung.anzahl = "0,00"; leistung.produktAnzahl = "0,00"; }

                var SelectedPositionSmallCardViewEntry = new CustomEntry()
                {
                    Margin = new Thickness(0, -17, 0, -5),
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                    TextColor = Colors.White,
                    FontSize = 16,
                    Keyboard = Keyboard.Numeric,
                    HeightRequest = 40,
                    Text = Utils.formatDEStr(defaultAnzahl),
                    MinimumWidthRequest = 100,
                    HorizontalTextAlignment = TextAlignment.End,
                    BackgroundColor = Colors.Transparent
                };

                leistung.produktAnzahl = Utils.formatDEStr(decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1);
                SelectedPositionSmallCardViewEntry.ReturnCommandParameter = leistung;
                SelectedPositionSmallCardViewEntry.Unfocused -= UnfocusedAnzahlChange;
                SelectedPositionSmallCardViewEntry.Unfocused += UnfocusedAnzahlChange;
                SelectedPositionSmallCardViewEntry.TextChanged -= SelectedPositionSmallCardViewEntryChanged;
                SelectedPositionSmallCardViewEntry.TextChanged += SelectedPositionSmallCardViewEntryChanged;
                vAnzahlGrid.Add(lbanzahl, 0, 0);
                if (isTicket && leistung.nichtpauschal == 1) {
                    vAnzahlGrid.Add(lbanzahl2, 0, 1);
                }
                else {
                    vAnzahlGrid.Add(SelectedPositionSmallCardViewEntry, 0, 1); 
                }

                var addBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#04532d"),
                    Children = {
                    new Label()
                    {
                        Text = "+",
                        TextColor = Color.FromArgb("#ffffff"),
                        Margin = new Thickness(0),
                        Padding = new Thickness(0),
                        FontSize = 30,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                    }

                }
                };
                addBtn.GestureRecognizers.Clear();
                var t_addBtn = new TapGestureRecognizer();
                t_addBtn.Tapped += (object o, TappedEventArgs ev) => { AddSubAnzahlChange(leistung, SelectedPositionSmallCardViewEntry, 1); };
                addBtn.GestureRecognizers.Add(t_addBtn);
                var subBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#73042d"),
                    Children = {
                    new Label()
                    {
                        Text = "-",
                        TextColor = Color.FromArgb("#ffffff"),
                        Margin = new Thickness(0),
                        Padding = new Thickness(0),
                        FontSize = 30,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                    }

                }
                };
                subBtn.GestureRecognizers.Clear();
                var t_subBtn = new TapGestureRecognizer();
                t_subBtn.Tapped += (object o, TappedEventArgs ev) => { AddSubAnzahlChange(leistung, SelectedPositionSmallCardViewEntry, -1); };
                subBtn.GestureRecognizers.Add(t_subBtn);
                var ho_anzahlGrid = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                };
                ho_anzahlGrid.Add(vAnzahlGrid, 0, 0);

                if (!(isTicket && leistung.nichtpauschal == 1))
                {
                    ho_anzahlGrid.Add(addBtn, 1, 0);
                    ho_anzahlGrid.Add(subBtn, 2, 0);
                }

                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(ho_anzahlGrid,0,2);
            }
            if (leistung.nichtpauschal == 1)
            {
                var hmuell = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = leistung.nichtpauschal == 1,
                    ColumnDefinitions = {
                        new ColumnDefinition { Width = GridLength.Auto }
                    }
                };
                var lbMuell = new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_OnDemand_Text"],
                    TextColor = Color.FromArgb("#dd9900"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Start,
                };
                
                hmuell.Add(lbMuell,0,0);

                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(hmuell,0,3);
            }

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
                },
            };
            h.Add(imageL,0,0);
            h.Add(vGrid,1,0);
            swipe.Content = h;

            return swipe;// mainFrame;
        }


        public static SwipeView GetSelectedPositionSmallCardView(LeistungWSO leistung, AppModel model, ICommand func, ICommand funcB)
        {
            var item = new SwipeItem
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Remove_Text"],
                IconImageSource = "trash.png",
                BackgroundColor = Colors.DarkRed,
                Command = func,
                CommandParameter = leistung,
            };
            var swipeItems = new SwipeItems
            {
                Mode = SwipeMode.Execute,
            };
            swipeItems.Add(item);
            var swipe = new SwipeView
            {
                Margin = new Thickness(34, 1, 0, 1),
                BackgroundColor = Colors.Transparent,
                RightItems = swipeItems,
            };



            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (leistung.art == "Leistung" ? "leistung_symbol.png" :
                            (leistung.art == "Produkt" ? "produkt_symbol.png" :
                                (leistung.art == "Texte" ? "text_symbol.png" :
                                (leistung.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            //var _removeBtn = new ImageButton
            //{
            //    Margin = new Thickness(2, 0, 0, 0),
            //    HeightRequest = 24,
            //    WidthRequest = 24,
            //    VerticalOptions = LayoutOptions.Start,
            //    HorizontalOptions = LayoutOptions.Start,
            //    Source = "x_image_bold_red.png",
            //    BackgroundColor = Colors.Transparent,
            //    Command = func,
            //    CommandParameter = leistung
            //};

            var lb = new Label()
            {
                Text = leistung.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HeightRequest = 34,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var status = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + leistung.dstd.ToString("00") + ":" + leistung.dmin.ToString("00"),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = leistung.type == "1" && leistung.art != "Produkt",
            };
            var vGrid = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions = {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
            };
            vGrid.Add(lb, 0, 0);
            vGrid.Add(status, 0, 1);


            if (leistung.art == "Produkt")
            {
                var vAnzahlGrid = new Grid()
                {
                    Padding = new Thickness(5, 2, 5, 0),
                    Margin = new Thickness(0, 5, 0, 0),
                    RowSpacing = 0,
                    BackgroundColor = Color.FromArgb("#144d73"),
                    RowDefinitions = {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                };
                var lbanzahl = new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Prefix"] + Utils.getEinheitStr(leistung.einheit) + Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Suffix"],
                    TextColor = Color.FromArgb("#aaaaaa"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 11,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                };
                var SelectedPositionSmallCardViewEntry = new CustomEntry()
                {
                    Margin = new Thickness(0, -17, 0, -5),
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                    TextColor = Colors.White,
                    FontSize = 16,
                    Keyboard = Keyboard.Numeric,
                    HeightRequest = 40,
                    Text = Utils.formatDEStr(decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1),
                    MinimumWidthRequest = 100,
                    HorizontalTextAlignment = TextAlignment.End,
                    BackgroundColor = Colors.Transparent
                };

                leistung.produktAnzahl = Utils.formatDEStr(decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1);
                SelectedPositionSmallCardViewEntry.ReturnCommandParameter = leistung;
                SelectedPositionSmallCardViewEntry.Unfocused -= UnfocusedAnzahlChange;
                SelectedPositionSmallCardViewEntry.Unfocused += UnfocusedAnzahlChange;
                SelectedPositionSmallCardViewEntry.TextChanged -= SelectedPositionSmallCardViewEntryChanged;
                SelectedPositionSmallCardViewEntry.TextChanged += SelectedPositionSmallCardViewEntryChanged;
                vAnzahlGrid.Add(lbanzahl, 0, 0);
                vAnzahlGrid.Add(SelectedPositionSmallCardViewEntry, 0, 1);

                var addBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#04532d"),
                    Children = {
                    new Label()
                    {
                        Text = "+",
                        TextColor = Color.FromArgb("#ffffff"),
                        Margin = new Thickness(0),
                        Padding = new Thickness(0),
                        FontSize = 30,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                    }

                }
                };
                addBtn.GestureRecognizers.Clear();
                var t_addBtn = new TapGestureRecognizer();
                t_addBtn.Tapped += (object o, TappedEventArgs ev) => { AddSubAnzahlChange(leistung, SelectedPositionSmallCardViewEntry, 1); };
                addBtn.GestureRecognizers.Add(t_addBtn);
                var subBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#73042d"),
                    Children = {
                    new Label()
                    {
                        Text = "-",
                        TextColor = Color.FromArgb("#ffffff"),
                        Margin = new Thickness(0),
                        Padding = new Thickness(0),
                        FontSize = 30,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                    }

                }
                };
                subBtn.GestureRecognizers.Clear();
                var t_subBtn = new TapGestureRecognizer();
                t_subBtn.Tapped += (object o, TappedEventArgs ev) => { AddSubAnzahlChange(leistung, SelectedPositionSmallCardViewEntry, -1); };
                subBtn.GestureRecognizers.Add(t_subBtn);
                var ho_anzahlGrid = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                };
                ho_anzahlGrid.Add(vAnzahlGrid, 0, 0);
                ho_anzahlGrid.Add(addBtn, 1, 0);
                ho_anzahlGrid.Add(subBtn, 2, 0);

                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(ho_anzahlGrid, 0, 2);
            }
            if (leistung.muell == 1)
            {
                var hmuell = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = leistung.muell == 1,
                    ColumnDefinitions = {
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = GridLength.Auto },
                    }
                };
                var imageMuellSign2 = new Image
                {
                    Margin = new Thickness(0, -6, 0, 0),
                    HeightRequest = 26,
                    WidthRequest = 26,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "muell_out.png" : "muell_in_tonne.png") : null,
                };
                var imageMuellSign = new Image
                {
                    Margin = new Thickness(0, -6, 0, 0),
                    HeightRequest = 26,
                    WidthRequest = 26,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "muell_out_tonne.png" : "muell_in.png") : null,
                };
                var lbMuell = new Label()
                {
                    Text = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "Ich werde RAUSSTELLEN" : "Ich werde REINSTELLEN") : "",
                    TextColor = Color.FromArgb(leistung.muell == 1 ? (leistung.inout.inout == 0 ? "#dd0000" : "#00aa00") : "#cccccc"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Start,
                };
                var hmuellquest = new Grid()
                {
                    Padding = new Thickness(5, 5, 5, 5),
                    Margin = new Thickness(5, 8, 0, 2),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = leistung.muell == 1,
                    BackgroundColor = Color.FromArgb("#1f74ad"),
                    ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                }
                };
                hmuellquest.Add(new Image
                {
                    Margin = new Thickness(0, 0, 10, 0),
                    HeightRequest = 23,
                    WidthRequest = 23,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = "change.png",
                }, 0, 0);
                hmuellquest.Add(new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Change_Upper"],// + ( leistung.inout != null && leistung.inout.inout == 1 ? "RAUSSTELLEN":"REINSTELLEN"),
                    TextColor = Color.FromArgb("#ffffff"),
                    Margin = new Thickness(0),
                    Padding = new Thickness(0),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Start,
                }, 1, 0);
                if (funcB != null && leistung.muell == 1)
                {
                    hmuellquest.GestureRecognizers.Clear();
                    hmuellquest.GestureRecognizers.Add(new TapGestureRecognizer()
                    {
                        Command = funcB,
                        CommandParameter = new ChangeSelectedMuellPos
                        {
                            img = imageMuellSign,
                            img2 = imageMuellSign2,
                            lb = lbMuell,
                            pos = leistung
                        }
                    });
                }
                hmuell.Add(lbMuell, 0, 0);
                hmuell.Add(imageMuellSign, 1, 0);
                hmuell.Add(imageMuellSign2, 2, 0);

                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(hmuell, 0, 2);
                vGrid.Add(hmuellquest, 1, 3);
            }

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
                },
            };
            h.Add(imageL, 0, 0);
            h.Add(vGrid, 1, 0);
            swipe.Content = h;

            return swipe;// mainFrame;
        }


        //public static void SelectedPositionSmallCardViewEntryChanged(object sender, TextChangedEventArgs e)
        //{
        //    var entry = (CustomEntry)sender;
        //    var leiInWork = (LeistungWSO)entry.ReturnCommandParameter;
        //    entry.TextChanged -= SelectedPositionSmallCardViewEntryChanged;
        //    try
        //    {
        //        string text = entry.Text.Replace(".", "").Replace(",", "");
        //        if (String.IsNullOrWhiteSpace(text)) { text = "0,00"; }
        //        var t = decimal.Parse(text) / 100;
        //        entry.Text = Utils.formatDEStr(t);
        //        leiInWork.produktAnzahl = entry.Text;
        //    }
        //    finally
        //    {
        //        entry.TextChanged += SelectedPositionSmallCardViewEntryChanged;
        //    }
        //}

        static bool _updatingProduktAnzahl;
        static readonly CultureInfo De = CultureInfo.GetCultureInfo("de-DE");

        public static void SelectedPositionSmallCardViewEntryChanged(object sender, TextChangedEventArgs e)
        {
            if (_updatingProduktAnzahl) return;

            var entry = (CustomEntry)sender;
            var leiInWork = (LeistungWSO)entry.ReturnCommandParameter;

            entry.Dispatcher.Dispatch(() =>
            {
                if (_updatingProduktAnzahl) return;
                _updatingProduktAnzahl = true;
                try
                {
                    var raw = (entry.Text ?? "").Replace(".", "").Replace(",", "").Trim();
                    if (string.IsNullOrWhiteSpace(raw))
                        raw = "0";

                    if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                        v = 0m;

                    var t = v / 100m;
                    var formatted = Utils.formatDEStr(t);

                    if (entry.Text != formatted)
                        entry.Text = formatted;

                    leiInWork.produktAnzahl = entry.Text;
                }
                finally
                {
                    _updatingProduktAnzahl = false;
                }
            });
        }




        //public static void UnfocusedAnzahlChange(object sender, FocusEventArgs e)
        //{
        //    var entry = (CustomEntry)sender;
        //    entry.Text = Utils.formatDEStr(decimal.Parse(entry.Text));
        //    var leistung = (LeistungWSO)entry.ReturnCommandParameter;
        //    leistung.produktAnzahl = entry.Text;
        //}
        static bool _updatingUnfocusedAnzahl;

        public static void UnfocusedAnzahlChange(object sender, FocusEventArgs e)
        {
            if (_updatingUnfocusedAnzahl) return;

            var entry = (CustomEntry)sender;
            var leistung = (LeistungWSO)entry.ReturnCommandParameter;

            _updatingUnfocusedAnzahl = true;
            try
            {
                var text = (entry.Text ?? "").Trim();

                // typische „Zwischenzustände“ abfangen
                if (text.StartsWith(".")) text = text.Substring(1);
                if (text.StartsWith(",")) text = "0" + text;
                if (string.IsNullOrWhiteSpace(text)) text = "0";

                // falls du sowohl "." als auch "," zulässt, ggf. normalisieren:
                // text = text.Replace(".", "").Replace(",", ".");  // je nach gewünschter Kultur
                // oder besser: explizit mit de-DE parsen:

                if (!decimal.TryParse(text, out var value))
                    value = 0m;

                var formatted = Utils.formatDEStr(value);

                if (entry.Text != formatted)
                    entry.Text = formatted;

                leistung.produktAnzahl = entry.Text;
            }
            finally
            {
                _updatingUnfocusedAnzahl = false;
            }
        }



        public static void AddSubAnzahlChange(LeistungWSO l, CustomEntry entry, int add)
        {
            var dec = decimal.Parse(entry.Text, CultureInfo.GetCultureInfo("de-DE")) + add;
            if (dec < 0) { dec = 0; }
            entry.Text = Utils.formatDEStr(dec);
            l.produktAnzahl = entry.Text;
        }



        public static VerticalStackLayout GetSelectedPositionAgainListView(ICommand func, ICommand funcB)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };

            AppModel.Instance.allPositionAgainInShowingSmallListView.Clear();

            AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                LeistungWSO foundInOrderSelected = null;
                o.kategorien.ForEach(c =>
                {
                    if (foundInOrderSelected == null)
                    {
                        foundInOrderSelected = c.leistungen.Find(f => f.selected == true);
                    }
                });
                if (foundInOrderSelected != null)
                {
                    stack.Children.Add(new Border
                    {
                        BackgroundColor = Colors.Gray,
                        HeightRequest = 1,
                        HorizontalOptions = LayoutOptions.Fill,
                        Margin = new Thickness(0, 0, 0, 0)
                    });
                    stack.Children.Add(AuftragWSO.GetOrderInfoElement(o, AppModel.Instance));
                    o.kategorien.ForEach(c =>
                    {
                        var foundSelected = c.leistungen.Find(f => f.selected == true);
                        if (foundSelected != null)
                        {
                            stack.Children.Add(new Border
                            {
                                BackgroundColor = Colors.Gray,
                                HeightRequest = 1,
                                HorizontalOptions = LayoutOptions.Fill,
                                Margin = new Thickness(0, 0, 0, 0)
                            });
                            stack.Children.Add(KategorieWSO.GetCategoryInfoElement(c, AppModel.Instance));
                            stack.Children.Add(new Border
                            {
                                BackgroundColor = Colors.Gray,
                                HeightRequest = 1,
                                HorizontalOptions = LayoutOptions.Fill,
                                Margin = new Thickness(0, 0, 0, 0)
                            });
                            var positions = c.leistungen.OrderBy(s => s.prio.days).ToList();//.ThenBy(s => s.Name);
                            positions.ForEach(pos =>
                            {
                                if (pos.selected)
                                {
                                    var stackPos = GetSelectedPositionAgainSmallCardView(pos, AppModel.Instance, func, funcB);
                                    AppModel.Instance.allPositionAgainInShowingSmallListView.Add(pos.id, stackPos);
                                    stack.Children.Add(stackPos);
                                }
                            });
                        }
                    });
                }
            });
            return stack;
        }
        public static SwipeView GetSelectedPositionAgainSmallCardView(LeistungWSO leistung, AppModel model, ICommand func,ICommand funcB)
        {
            var item = new SwipeItem
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Remove_Text"],
                IconImageSource = "trash.png",
                BackgroundColor = Colors.DarkRed,
                Command = func,
                CommandParameter = leistung,
            };
            var swipeItems = new SwipeItems
            {
                Mode = SwipeMode.Execute,
            };
            swipeItems.Add(item);
            var swipe = new SwipeView
            {
                Margin = new Thickness(34, 1, 0, 1),
                BackgroundColor = Colors.Transparent,
                RightItems = swipeItems,
            };



            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (leistung.art == "Leistung" ? "leistung_symbol.png" :
                            (leistung.art == "Produkt" ? "produkt_symbol.png" :
                                (leistung.art == "Texte" ? "text_symbol.png" :
                                (leistung.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            //var _removeBtn = new ImageButton
            //{
            //    Margin = new Thickness(2, 0, 0, 0),
            //    HeightRequest = 24,
            //    WidthRequest = 24,
            //    VerticalOptions = LayoutOptions.Start,
            //    HorizontalOptions = LayoutOptions.Start,
            //    Source = "x_image_bold_red.png",
            //    BackgroundColor = Colors.Transparent,
            //    Command = func,
            //    CommandParameter = leistung
            //};

            var lb = new Label()
            {
                Text = leistung.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HeightRequest = 34,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var status = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + leistung.dstd.ToString("00") + ":" + leistung.dmin.ToString("00"),
                TextColor = Color.FromArgb("#999999"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = leistung.type == "1" && leistung.art != "Produkt",
            };
            var vGrid = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions = {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
            };
            vGrid.Add(lb, 0, 0);
            vGrid.Add(status, 0, 1);


            if (leistung.art == "Produkt")
            {
                var vAnzahlGrid = new Grid()
                {
                    Padding = new Thickness(5, 2, 5, 0),
                    Margin = new Thickness(0, 5, 0, 0),
                    RowSpacing = 0,
                    BackgroundColor = Color.FromArgb("#144d73"),
                    RowDefinitions = {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                };
                var lbanzahl = new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Prefix"] + Utils.getEinheitStr(leistung.einheit) + Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Suffix"],
                    TextColor = Color.FromArgb("#aaaaaa"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 11,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                };
                var SelectedPositionAgainSmallCardViewEntry = new CustomEntry()
                {
                    Margin = new Thickness(0, -17, 0, -5),
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                    TextColor = Colors.White,
                    FontSize = 16,
                    Keyboard = Keyboard.Numeric,
                    HeightRequest = 40,
                    Text = Utils.formatDEStr(decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1),
                    MinimumWidthRequest = 100,
                    HorizontalTextAlignment = TextAlignment.End,
                    BackgroundColor = Colors.Transparent
                };

                leistung.produktAnzahl = Utils.formatDEStr(decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? decimal.Parse(leistung.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1);
                SelectedPositionAgainSmallCardViewEntry.ReturnCommandParameter = leistung;
                SelectedPositionAgainSmallCardViewEntry.Unfocused -= UnfocusedAnzahlChange;
                SelectedPositionAgainSmallCardViewEntry.Unfocused += UnfocusedAnzahlChange;
                SelectedPositionAgainSmallCardViewEntry.TextChanged -= SelectedPositionAgainSmallCardViewEntryChanged;
                SelectedPositionAgainSmallCardViewEntry.TextChanged += SelectedPositionAgainSmallCardViewEntryChanged;
                vAnzahlGrid.Add(lbanzahl, 0, 0);
                vAnzahlGrid.Add(SelectedPositionAgainSmallCardViewEntry, 0, 1);

                var addBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#04532d"),
                    Children = {
            new Label()
            {
                Text = "+",
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0),
                Padding = new Thickness(0),
                        FontSize = 30,
                        HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            }

        }
                };
                addBtn.GestureRecognizers.Clear();
                var t_addBtn = new TapGestureRecognizer();
                t_addBtn.Tapped += (object o, TappedEventArgs ev) => { AddSubAnzahlChange(leistung, SelectedPositionAgainSmallCardViewEntry, 1); };
                addBtn.GestureRecognizers.Add(t_addBtn);
                var subBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#73042d"),
                    Children = {
            new Label()
            {
                Text = "-",
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(0),
                Padding = new Thickness(0),
                        FontSize = 30,
                        HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            }

        }
                };
                subBtn.GestureRecognizers.Clear();
                var t_subBtn = new TapGestureRecognizer();
                t_subBtn.Tapped += (object o, TappedEventArgs ev) => { AddSubAnzahlChange(leistung, SelectedPositionAgainSmallCardViewEntry, -1); };
                subBtn.GestureRecognizers.Add(t_subBtn);
                var ho_anzahlGrid = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    ColumnDefinitions =
        {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                };
                ho_anzahlGrid.Add(vAnzahlGrid, 0, 0);
                ho_anzahlGrid.Add(addBtn, 1, 0);
                ho_anzahlGrid.Add(subBtn, 2, 0);

                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(ho_anzahlGrid, 0, 2);
            }
            if (leistung.muell == 1)
            {
                var hmuell = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = leistung.muell == 1,
                    ColumnDefinitions = {
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = GridLength.Auto },
                    }
                };
                var imageMuellSign2 = new Image
                {
                    Margin = new Thickness(0, -6, 0, 0),
                    HeightRequest = 26,
                    WidthRequest = 26,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "muell_out.png" : "muell_in_tonne.png") : null,
                };
                var imageMuellSign = new Image
                {
                    Margin = new Thickness(0, -6, 0, 0),
                    HeightRequest = 26,
                    WidthRequest = 26,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "muell_out_tonne.png" : "muell_in.png") : null,
                };
                var lbMuell = new Label()
                {
                    Text = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "Ich werde RAUSSTELLEN" : "Ich werde REINSTELLEN") : "",
                    TextColor = Color.FromArgb(leistung.muell == 1 ? (leistung.inout.inout == 0 ? "#dd0000" : "#00aa00") : "#cccccc"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Start,
                };
                var hmuellquest = new Grid()
                {
                    Padding = new Thickness(5, 5, 5, 5),
                    Margin = new Thickness(5, 8, 0, 2),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = leistung.muell == 1,
                    BackgroundColor = Color.FromArgb("#1f74ad"),
                    ColumnDefinitions =
    {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
    }
                };
                hmuellquest.Add(new Image
                {
                    Margin = new Thickness(0, 0, 10, 0),
                    HeightRequest = 23,
                    WidthRequest = 23,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = "change.png",
                }, 0, 0);
                hmuellquest.Add(new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Change_Upper"],// + ( leistung.inout != null && leistung.inout.inout == 1 ? "RAUSSTELLEN":"REINSTELLEN"),
                    TextColor = Color.FromArgb("#ffffff"),
                    Margin = new Thickness(0),
                    Padding = new Thickness(0),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Start,
                }, 1, 0);
                if (funcB != null && leistung.muell == 1)
                {
                    hmuellquest.GestureRecognizers.Clear();
                    hmuellquest.GestureRecognizers.Add(new TapGestureRecognizer()
                    {
                        Command = funcB,
                        CommandParameter = new ChangeSelectedMuellPos
                        {
                            img = imageMuellSign,
                            img2 = imageMuellSign2,
                            lb = lbMuell,
                            pos = leistung
                        }
                    });
                }
                hmuell.Add(lbMuell, 0, 0);
                hmuell.Add(imageMuellSign, 1, 0);
                hmuell.Add(imageMuellSign2, 2, 0);

                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(hmuell, 0, 2);
                vGrid.Add(hmuellquest, 1, 3);
            }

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
                },
            };
            h.Add(imageL, 0, 0);
            h.Add(vGrid, 1, 0);
            swipe.Content = h;

            return swipe;// mainFrame;
        }

        public static void SelectedPositionAgainSmallCardViewEntryChanged(object sender, TextChangedEventArgs e)
        {
            if (_updatingProduktAnzahl)
                return;

            var entry = (CustomEntry)sender;
            var leiInWork = (LeistungWSO)entry.ReturnCommandParameter;

            // Nach dem aktuellen afterTextChanged-Call ausführen -> deutlich weniger Emoji2/Samsung-Probleme
            entry.Dispatcher.Dispatch(() =>
            {
                if (_updatingProduktAnzahl)
                    return;

                _updatingProduktAnzahl = true;
                try
                {
                    // Nur Ziffern behalten (du entfernst . und ,)
                    var raw = (entry.Text ?? string.Empty)
                        .Replace(".", string.Empty)
                        .Replace(",", string.Empty)
                        .Trim();

                    if (string.IsNullOrWhiteSpace(raw))
                        raw = "0"; // wichtig: nicht "0,00", weil wir gleich nur Ziffern parsen

                    // raw enthält jetzt nur Ziffern => InvariantCulture ist passend
                    if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                        v = 0m;

                    var t = v / 100m;
                    var formatted = Utils.formatDEStr(t);

                    // unnötige Setzungen vermeiden
                    if (!string.Equals(entry.Text, formatted, StringComparison.Ordinal))
                        entry.Text = formatted;

                    leiInWork.produktAnzahl = entry.Text;
                }
                finally
                {
                    _updatingProduktAnzahl = false;
                }
            });
        }





        public static void AnzahlAgainChange(object sender, FocusEventArgs e)
        {
            var entry = (CustomEntry)sender;
            entry.Text = Utils.formatDEStr(decimal.Parse(entry.Text, CultureInfo.GetCultureInfo("de-DE")));
            var leistung = (LeistungWSO)entry.ReturnCommandParameter;
            leistung.produktAnzahl = entry.Text;
        }

        public static VerticalStackLayout GetTicketInWorkPositionListView(AppModel model, ICommand func, ICommand delBemFunc)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 3),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };

            try
            {
                if (model.allPositionInWork == null) { return stack; }

                if (model.allPositionInWork.leistungen == null)
                {
                    if (model.allPositionInWork.ticket == null)
                    {
                        AppModel.Logger?.Warn("WARN: (Ticket) allPositionInWork or ticket missing in GetTicketInWorkPositionListView.");
                        return stack;
                    }
                    BuildingWSO building = null; 
                    if (model.allPositionInWork.ticket.objektid > 0)
                    {
                        building = BuildingWSO.LoadBuilding(model, model.allPositionInWork.ticket.objektid);
                    }

                    LeistungWSO lei = model.allPositionInWork.ticketLeistung;// c.leistungen.Find(f => f != null && f.id == lei.id);
                    if (lei == null)
                    {
                        AppModel.Logger?.Error("ERROR: (Ticket) Leistung ticketLeistung MISSING in GetTicketInWorkPositionListView.");
                        return stack;
                    }
                    
                    var stackPos = GetTicketWithOUTAuftragInWorkPositionSmallCardView(lei, model, func, delBemFunc);

                    stack.Children.Add(stackPos);
                }
                else if (model.allPositionInWork.leistungen != null)
                {
                    foreach (var lei in model.allPositionInWork.leistungen)
                    {
                        if (lei == null)
                            continue;

                        var building = BuildingWSO.LoadBuilding(model, lei.objektid);
                        if (building?.ArrayOfAuftrag == null)
                        {
                            AppModel.Logger?.Warn($"WARN: (Ticket) Building or ArrayOfAuftrag MISSING for InWork item {lei.id} (objektid={lei.objektid}).");
                            continue;
                        }

                        var order = building.ArrayOfAuftrag.Find(auf => auf != null && auf.id == lei.auftragid);
                        if (order == null)
                        {
                            AppModel.Logger?.Warn($"WARN: (Ticket) Auftrag MISSING (auftragid={lei.auftragid}).");
                            continue;
                        }

                        if (order.kategorien == null)
                        {
                            AppModel.Logger?.Warn($"WARN: (Ticket) MISSING Kategorie (auftragid={lei.auftragid}).");
                            continue;
                        }

                        var c = order.kategorien.Find(kat => kat != null && kat.id == lei.kategorieid);
                        if (c?.leistungen == null)
                        {
                            AppModel.Logger?.Warn($"WARN: (Ticket) Kategorie MISSING for InWork item {lei.id} (kategorieid={lei.kategorieid}).");
                            continue;
                        }

                        var l = c.leistungen.Find(f => f != null && f.id == lei.id);
                        if (l == null)
                        {
                            AppModel.Logger?.Warn($"WARN: (GetTicketInWorkPositionListView) Leistung MISSING for InWork item {lei.id}.");
                            continue;
                        }

                        var stackPos = GetInWorkPositionSmallCardView(order, c, l, lei, model, func, delBemFunc);
                        stack.Children.Add(stackPos);
                    }
                }

                return stack;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: (Ticket) LeistungWSO - GetInWorkPositionListView(): ");
                return stack;
            }
        }

        public static VerticalStackLayout GetInWorkPositionListView(AppModel model, ICommand func, ICommand delBemFunc)
        {
            var stack = new VerticalStackLayout
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 3),
                Spacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };

            try
            {
                if (model?.allPositionInWork?.leistungen == null)
                {
                    AppModel.Logger?.Warn("WARN: GetInWorkPositionListView called without allPositionInWork.leistungen.");
                    stack.Children.Add(new Label
                    {
                        Text = Services.LocalizationResourceManager.Instance["LeistungWSO_NoPositionsInProgress_Text"],
                        TextColor = Color.FromArgb("#cccccc"),
                        Margin = new Thickness(5, 5, 5, 5),
                        FontSize = 14,
                        LineBreakMode = LineBreakMode.WordWrap,
                    });
                    return stack;
                }

                foreach (var lei in model.allPositionInWork.leistungen)
                {
                    if (lei == null)
                        continue;

                    var building = model.LastBuilding ?? BuildingWSO.LoadBuilding(model, lei.objektid);
                    if (building?.ArrayOfAuftrag == null)
                    {
                        AppModel.Logger?.Warn($"WARN: Building or ArrayOfAuftrag missing for InWork item {lei.id} (objektid={lei.objektid}).");
                        continue;
                    }

                    var o = building.ArrayOfAuftrag.Find(auf => auf != null && auf.id == lei.auftragid);
                    if (o?.kategorien == null)
                    {
                        AppModel.Logger?.Warn($"WARN: Auftrag missing for InWork item {lei.id} (auftragid={lei.auftragid}).");
                        continue;
                    }

                    var c = o.kategorien.Find(kat => kat != null && kat.id == lei.kategorieid);
                    if (c?.leistungen == null)
                    {
                        AppModel.Logger?.Warn($"WARN: Kategorie missing for InWork item {lei.id} (kategorieid={lei.kategorieid}).");
                        continue;
                    }

                    var l = c.leistungen.Find(f => f != null && f.id == lei.id);
                    if (l == null)
                    {
                        AppModel.Logger?.Warn($"WARN: Leistung missing for InWork item {lei.id}.");
                        continue;
                    }

                    var stackPos = GetInWorkPositionSmallCardView(o, c, l, lei, model, func, delBemFunc);
                    stack.Children.Add(stackPos);
                }

                return stack;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: LeistungWSO - GetInWorkPositionListView(): ");
                return stack;
            }
        }


        public static Grid GetTicketWithOUTAuftragInWorkPositionSmallCardView(LeistungWSO leistung, AppModel model, ICommand func, ICommand delbemFunc)
        {
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (leistung.art == "Leistung" ? "leistung_symbol.png" :
                            (leistung.art == "Produkt" ? "produkt_symbol.png" :
                                (leistung.art == "Texte" ? "text_symbol.png" :
                                (leistung.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = leistung.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var order = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_NoOrder_Text"] ,
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
            };

            var vGrid = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            vGrid.Add(order, 0, 0);
            vGrid.Add(lb, 0, 1);
/*
            if(leistung.bemerkungen == null) { leistung.bemerkungen = new List<BemerkungWSO>(); }
            
            int bemCount = (leistung.bemerkungen != null ? leistung.bemerkungen.Count : 0);
            int vGridAddPosRow = 1;
            int maxBem = 3;
            int maxBil = 15;
            int bildAllCount = 0;
            int bildRestCount = -1;
            bool isBildMax = false;

            if (leistung.bemerkungen != null && leistung.bemerkungen.Count > 0)
            {
                foreach (var item in leistung.bemerkungen)
                {
                    if (item.photos != null && item.photos.Count > 0) { bildAllCount += item.photos.Count; }
                }
                isBildMax = bildAllCount >= maxBil;
                bildRestCount = maxBil - bildAllCount;

                foreach (var item in leistung.bemerkungen)
                {
                    int bildCount = 0;
                    if (item.photos != null && item.photos.Count > 0) { bildCount = item.photos.Count; }
                    bool bemIsInhalt = !String.IsNullOrEmpty(item.text) || bildCount > 0;
                    string text = item.text;
                    string displayText = text?.Length > 12 ? text.Substring(0, 12) + "..." : text;

                    vGridAddPosRow++;
                    vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    vGrid.Add(
                        new HorizontalStackLayout()
                        {
                            Padding = new Thickness(0, 0, 0, 0),
                            Margin = new Thickness(0, 5, 0, 0),
                            Spacing = 0,
                            HorizontalOptions = LayoutOptions.Fill,
                            Children = {
                                    new Border()
                                    {
                                        Padding = new Thickness(1, 1, 1, 1),
                                        Margin = new Thickness(3, 0, 3, 0),
                                        HorizontalOptions = LayoutOptions.Start,
                                        VerticalOptions = LayoutOptions.Center,
                                        BackgroundColor = Color.FromArgb(bemIsInhalt ? "#73042d" : "#144d73"),
                                        Content = new VerticalStackLayout
                                        {
                                            HeightRequest = 40,
                                            WidthRequest = 40,
                                            BackgroundColor = Color.FromArgb(bemIsInhalt ? "#73042d" : "#144d73"),
                                            VerticalOptions = LayoutOptions.Center,
                                            HorizontalOptions = LayoutOptions.Center,
                                            Spacing = 0,
                                            Padding = new Thickness(0, 0, 0, 0),
                                            Margin = new Thickness(0, 0, 0, 0),
                                                Children = {
                                                new Image
                                                {
                                                    Margin = new Thickness(0, 3, 0, 0),
                                                    HeightRequest = 30,
                                                    WidthRequest = 30,
                                                    VerticalOptions = LayoutOptions.Center,
                                                    HorizontalOptions = LayoutOptions.Center,
                                                    Source = bemIsInhalt ? "trash.png" : "cam_message_warn.png"
                                                }
                                            }
                                        },
                                        GestureRecognizers = { new TapGestureRecognizer()
                                            {
                                                Command = new Command<LeistungWSO>((l) =>
                                                {
                                                    if(bemIsInhalt){
                                                    leistung.bemerkungen.Remove(item);
                                                    delbemFunc.Execute(null);
                                                    }
                                                    else
                                                    {
                                                        leistung.bildRestCount = bildRestCount;
                                                        func.Execute(leistung);
                                                    }
                                                }),
                                                CommandParameter = leistung
                                            }
                                        }
                                    },
                                    new Label
                                    {
                                        Text = "[" + displayText + "]" +(bildCount > 0 ? (" + " + (bildCount == 1 ? " 1 Bild" : (bildCount + " Bilder"))):""),
                                        TextColor = Color.FromArgb("#ffffff"),
                                        Margin = new Thickness(12, 0, 0, 0),
                                        FontSize = 16,
                                        LineBreakMode = LineBreakMode.TailTruncation,
                                        HorizontalOptions = LayoutOptions.Fill,
                                        VerticalOptions = LayoutOptions.Center,
                                    }
                            },
                        }
                        , 0, vGridAddPosRow);
                }


            }
            if (!isBildMax)
            {
                leistung.bildRestCount = bildRestCount;

                int max = bildRestCount < 0 || bildRestCount > 5 ? 5 : bildRestCount;

                vGridAddPosRow++;
                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(
                    new HorizontalStackLayout()
                    {
                        Padding = new Thickness(0, 0, 0, 0),
                        Margin = new Thickness(0, 5, 0, 0),
                        Spacing = 0,
                        HorizontalOptions = LayoutOptions.Fill,
                        Children = {
                                    new Border()
                                    {
                                        Padding = new Thickness(1, 1, 1, 1),
                                        Margin = new Thickness(3, 0, 3, 0),
                                        HorizontalOptions = LayoutOptions.Start,
                                        VerticalOptions = LayoutOptions.Center,
                                        BackgroundColor = Color.FromArgb("#144d73"),
                                        Content = new VerticalStackLayout
                                        {
                                            HeightRequest = 40,
                                            WidthRequest = 40,
                                            BackgroundColor = Color.FromArgb("#144d73"),
                                            VerticalOptions = LayoutOptions.Center,
                                            HorizontalOptions = LayoutOptions.Center,
                                            Spacing = 0,
                                            Padding = new Thickness(0, 0, 0, 0),
                                            Margin = new Thickness(0, 0, 0, 0),
                                                Children = {
                                                new Image
                                                {
                                                    Margin = new Thickness(0, 3, 0, 0),
                                                    HeightRequest = 30,
                                                    WidthRequest = 30,
                                                    VerticalOptions = LayoutOptions.Center,
                                                    HorizontalOptions = LayoutOptions.Center,
                                                    Source =  "cam_message_warn.png"
                                                }
                                            }
                                        },
                                        GestureRecognizers = { new TapGestureRecognizer()
                                            {
                                                Command = func,
                                                CommandParameter = leistung
                                            }
                                        }
                                    },
                                    new Label
                                    {
                                        Text = max == 5 ? "Bemerkung hinzufügen" : $"Bemerkung hinzufügen ({max} Fotos erlaubt)",
                                        TextColor = Color.FromArgb("#ffffff"),
                                        Margin = new Thickness(12, 0, 0, 0),
                                        FontSize = 14,
                                        LineBreakMode = LineBreakMode.WordWrap,
                                        HorizontalOptions = LayoutOptions.Start,
                                        VerticalOptions = LayoutOptions.Center,
                                    }
                        },
                    }
                    , 0, vGridAddPosRow);

            }
            */

            var hGrid = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 5),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#99042d53"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            hGrid.Add(imageL, 0, 0);
            hGrid.Add(vGrid, 1, 0);
            return hGrid;
        }


        public static Grid GetInWorkPositionSmallCardView(AuftragWSO o, KategorieWSO c, LeistungWSO leistung, LeistungInWorkWSO leiInWork,
            AppModel model, ICommand func, ICommand delbemFunc)
        {
            bool isTicket = o.bezeichnung.Contains("Ticket #");
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (leistung.art == "Leistung" ? "leistung_symbol.png" :
                            (leistung.art == "Produkt" ? "produkt_symbol.png" :
                                (leistung.art == "Texte" ? "text_symbol.png" :
                                (leistung.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = leistung.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var order = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Order_Prefix"] + o.GetMobileText(),
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12, 
                FontAttributes = FontAttributes.Bold,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
            };
            var category = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Category_Prefix"] + c.GetMobileText(),
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
            };


            var vGrid = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            vGrid.Add(order, 0, 0);
            vGrid.Add(category, 0, 1);
            vGrid.Add(lb, 0, 2);



            int bemCount = (leiInWork.bemerkungen != null ? leiInWork.bemerkungen.Count : 0);
            int vGridAddPosRow = 2;
            int maxBem = 3;
            int maxBil = 15;
            int bildAllCount = 0;
            int bildRestCount = -1;
            bool isBildMax = false;

            if (leiInWork.bemerkungen != null && leiInWork.bemerkungen.Count > 0)
            {
                foreach (var item in leiInWork.bemerkungen)
                {
                    if (item.photos != null && item.photos.Count > 0) { bildAllCount += item.photos.Count; }
                }
                isBildMax = bildAllCount >= maxBil;
                bildRestCount = maxBil - bildAllCount;

                foreach (var item in leiInWork.bemerkungen)
                    {
                        int bildCount = 0;
                        if (item.photos != null && item.photos.Count > 0) { bildCount = item.photos.Count; }
                        bool bemIsInhalt = !String.IsNullOrEmpty(item.text) || bildCount > 0;
                        string text = item.text;
                        string displayText = text?.Length > 12 ? text.Substring(0, 12) + "..." : text;

                        vGridAddPosRow++;
                        vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                        vGrid.Add(
                            new HorizontalStackLayout()
                            {
                                Padding = new Thickness(0, 0, 0, 0),
                                Margin = new Thickness(0, 5, 0, 0),
                                Spacing = 0,
                                HorizontalOptions = LayoutOptions.Fill,
                                Children = {
                                    new Border()
                                    {
                                        Padding = new Thickness(1, 1, 1, 1),
                                        Margin = new Thickness(3, 0, 3, 0),
                                        HorizontalOptions = LayoutOptions.Start,
                                        VerticalOptions = LayoutOptions.Center,
                                        BackgroundColor = Color.FromArgb(bemIsInhalt ? "#73042d" : "#144d73"),
                                        Content = new VerticalStackLayout
                                        {
                                            HeightRequest = 40,
                                            WidthRequest = 40,
                                            BackgroundColor = Color.FromArgb(bemIsInhalt ? "#73042d" : "#144d73"),
                                            VerticalOptions = LayoutOptions.Center,
                                            HorizontalOptions = LayoutOptions.Center,
                                            Spacing = 0,
                                            Padding = new Thickness(0, 0, 0, 0),
                                            Margin = new Thickness(0, 0, 0, 0),
                                                Children = {
                                                new Image
                                                {
                                                    Margin = new Thickness(0, 3, 0, 0),
                                                    HeightRequest = 30,
                                                    WidthRequest = 30,
                                                    VerticalOptions = LayoutOptions.Center,
                                                    HorizontalOptions = LayoutOptions.Center,
                                                    Source = bemIsInhalt ? "trash.png" : "cam_message_warn.png"
                                                }
                                            }
                                        },
                                        GestureRecognizers = { new TapGestureRecognizer()
                                            {
                                                Command = new Command<LeistungWSO>((l) =>
                                                {
                                                    if(bemIsInhalt){
                                                    leiInWork.bemerkungen.Remove(item);
                                                    delbemFunc.Execute(null);
                                                    }
                                                    else
                                                    {
                                                        leistung.bildRestCount = bildRestCount;
                                                        func.Execute(leistung);
                                                    }
                                                }),
                                                CommandParameter = leistung
                                            } 
                                        }
                                    },
                                    new Label
                                    {
                                        Text = "[" + displayText + "]" +(bildCount > 0 ? (" + " + (bildCount == 1 ? " 1 Bild" : (bildCount + " Bilder"))):""),
                                        TextColor = Color.FromArgb("#ffffff"),
                                        Margin = new Thickness(12, 0, 0, 0),
                                        FontSize = 16,
                                        LineBreakMode = LineBreakMode.TailTruncation,
                                        HorizontalOptions = LayoutOptions.Fill,
                                        VerticalOptions = LayoutOptions.Center,
                                    }
                                },
                            }
                            , 0, vGridAddPosRow);
                    }

                
            }
            if (!isBildMax)
            {
                leistung.bildRestCount = bildRestCount;

                int max = bildRestCount < 0 || bildRestCount > 5 ? 5 : bildRestCount;

                vGridAddPosRow++;
                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(
                    new HorizontalStackLayout()
                    {
                        Padding = new Thickness(0, 0, 0, 0),
                        Margin = new Thickness(0, 5, 0, 0),
                        Spacing = 0,
                        HorizontalOptions = LayoutOptions.Fill,
                        Children = {
                                    new Border()
                                    {
                                        Padding = new Thickness(1, 1, 1, 1),
                                        Margin = new Thickness(3, 0, 3, 0),
                                        HorizontalOptions = LayoutOptions.Start,
                                        VerticalOptions = LayoutOptions.Center,
                                        BackgroundColor = Color.FromArgb("#144d73"),
                                        Content = new VerticalStackLayout
                                        {
                                            HeightRequest = 40,
                                            WidthRequest = 40,
                                            BackgroundColor = Color.FromArgb("#144d73"),
                                            VerticalOptions = LayoutOptions.Center,
                                            HorizontalOptions = LayoutOptions.Center,
                                            Spacing = 0,
                                            Padding = new Thickness(0, 0, 0, 0),
                                            Margin = new Thickness(0, 0, 0, 0),
                                                Children = {
                                                new Image
                                                {
                                                    Margin = new Thickness(0, 3, 0, 0),
                                                    HeightRequest = 30,
                                                    WidthRequest = 30,
                                                    VerticalOptions = LayoutOptions.Center,
                                                    HorizontalOptions = LayoutOptions.Center,
                                                    Source =  "cam_message_warn.png"
                                                }
                                            }
                                        },
                                        GestureRecognizers = { new TapGestureRecognizer()
                                            {
                                                Command = func,
                                                CommandParameter = leistung
                                            }
                                        }
                                    },
                                    new Label
                                    {
                                        Text = max == 5 ? "Bemerkung hinzufügen" : $"Bemerkung hinzufügen ({max} Fotos erlaubt)",
                                        TextColor = Color.FromArgb("#ffffff"),
                                        Margin = new Thickness(12, 0, 0, 0),
                                        FontSize = 14,
                                        LineBreakMode = LineBreakMode.WordWrap,
                                        HorizontalOptions = LayoutOptions.Start,
                                        VerticalOptions = LayoutOptions.Center,
                                    }
                        },
                    }
                    , 0, vGridAddPosRow);

            }


            if (leistung.art == "Produkt")
            {

                var ho_anzahl = new HorizontalStackLayout()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0, 5, 0, 0),
                    Spacing = 0
                };
                var lbanzahl = new Label()
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Prefix"] + Utils.getEinheitStr(leistung.einheit) + Services.LocalizationResourceManager.Instance["LeistungWSO_Count_Suffix"],
                    TextColor = Color.FromArgb("#aaaaaa"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 12,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                };

                decimal initAnzahl = decimal.Parse(leiInWork.anzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? 
                    decimal.Parse(leiInWork.anzahl, CultureInfo.GetCultureInfo("de-DE")) : 1;
                decimal defaultAnzahl = isTicket && leistung.nichtpauschal == 1 ? 0 : initAnzahl;
                leiInWork.anzahl = Utils.formatDEStr(defaultAnzahl);

                var InWorkPosSmallCardEntryAnzahl = new CustomEntry()
                {
                    Margin = new Thickness(0, -7, 0, -5),
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                    TextColor = Colors.White,
                    FontSize = 16,
                    Keyboard = Keyboard.Numeric,
                    HeightRequest = 40,
                    Text = Utils.formatDEStr(defaultAnzahl),
                    MinimumWidthRequest = 100,
                    HorizontalTextAlignment = TextAlignment.End,
                    BackgroundColor = Colors.Transparent
                };
                InWorkPosSmallCardEntryAnzahl.ReturnCommandParameter = leiInWork;
                InWorkPosSmallCardEntryAnzahl.Unfocused -= InWorkAnzahlChange;
                InWorkPosSmallCardEntryAnzahl.Unfocused += InWorkAnzahlChange;
                InWorkPosSmallCardEntryAnzahl.TextChanged -= InWorkPosSmallCardEntryAnzahlChanged;
                InWorkPosSmallCardEntryAnzahl.TextChanged += InWorkPosSmallCardEntryAnzahlChanged;

                var vanzahl = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 2, 5, 0),
                    Margin = new Thickness(0),
                    Spacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    BackgroundColor = Color.FromArgb("#144d73"),
                };
                var addBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 5, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    HorizontalOptions = LayoutOptions.Start,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#04532d"),
                    Children = {
                    new Label()
                    {
                        Text = "+",
                        TextColor = Color.FromArgb("#ffffff"),
                        Margin = new Thickness(0),
                        Padding = new Thickness(0),
                        FontSize = 24,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                    }

                }
                };
                addBtn.GestureRecognizers.Clear();
                var t_addBtn = new TapGestureRecognizer();
                t_addBtn.Tapped += (object ob, TappedEventArgs ev) => { InWorkAddSubAnzahlChange(leiInWork, InWorkPosSmallCardEntryAnzahl, 1); };
                addBtn.GestureRecognizers.Add(t_addBtn);
                var subBtn = new VerticalStackLayout()
                {
                    Padding = new Thickness(5, 5, 5, 2),
                    Margin = new Thickness(3, 0, 0, 0),
                    Spacing = 0,
                    HorizontalOptions = LayoutOptions.Start,
                    WidthRequest = 50,
                    BackgroundColor = Color.FromArgb("#73042d"),
                    Children = {
                    new Label()
                    {
                        Text = "-",
                        TextColor = Color.FromArgb("#ffffff"),
                        Margin = new Thickness(0),
                        Padding = new Thickness(0),
                        FontSize = 24,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                    }

                }
                };
                subBtn.GestureRecognizers.Clear();
                var t_subBtn = new TapGestureRecognizer();
                t_subBtn.Tapped += (object ob, TappedEventArgs ev) => { InWorkAddSubAnzahlChange(leiInWork, InWorkPosSmallCardEntryAnzahl, -1); };
                subBtn.GestureRecognizers.Add(t_subBtn);
                vanzahl.Children.Add(lbanzahl);
                vanzahl.Children.Add(InWorkPosSmallCardEntryAnzahl);
                ho_anzahl.Children.Add(vanzahl);
                ho_anzahl.Children.Add(addBtn);
                ho_anzahl.Children.Add(subBtn);

                if (isTicket)
                {
                    var imageAnzahlByTicket = new Image
                    {
                        StyleId = "imageAnzahlByTicket",
                        Margin = new Thickness(20, 0, 0, 0),
                        HeightRequest = 48,
                        WidthRequest = 48,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.End,
                        Source = "w0.png",
                        IsVisible = decimal.Parse(InWorkPosSmallCardEntryAnzahl.Text, CultureInfo.GetCultureInfo("de-DE")) == 0,
                    };
                    ho_anzahl.Children.Add(imageAnzahlByTicket);
                }

                vGridAddPosRow++;
                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(ho_anzahl, 0, vGridAddPosRow);
            }


            if (leistung.muell == 1)
            {
                var hmuell = new Grid()
                {
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    ColumnSpacing = 0,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = leistung.muell == 1,
                    ColumnDefinitions = {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                }
                };
                var imageMuellSign2 = new Image
                {
                    Margin = new Thickness(0, -6, 0, 0),
                    HeightRequest = 26,
                    WidthRequest = 26,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "muell_out.png" : "muell_in_tonne.png") : null,
                };
                var imageMuellSign = new Image
                {
                    Margin = new Thickness(0, -6, 0, 0),
                    HeightRequest = 26,
                    WidthRequest = 26,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.End,
                    Source = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "muell_out_tonne.png" : "muell_in.png") : null,
                };
                var lbMuell = new Label()
                {
                    Text = leistung.muell == 1 ? (leistung.inout.inout == 0 ? "Ich werde RAUSSTELLEN" : "Ich werde REINSTELLEN") : "",
                    TextColor = Color.FromArgb(leistung.muell == 1 ? (leistung.inout.inout == 0 ? "#dd0000" : "#00aa00") : "#cccccc"),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(5, 0, 0, 0),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Start,
                };
//                var hmuellquest = new Grid()
//                {
//                    Padding = new Thickness(5, 5, 5, 5),
//                    Margin = new Thickness(5, 8, 0, 2),
//                    ColumnSpacing = 0,
//                    HorizontalOptions = LayoutOptions.Fill,
//                    IsVisible = leistung.muell == 1,
//                    BackgroundColor = Color.FromArgb("#1f74ad"),
//                    ColumnDefinitions =
//{
//                new ColumnDefinition { Width = GridLength.Auto },
//                new ColumnDefinition { Width = GridLength.Auto },
//}
//                };
                //hmuellquest.Add(new Image
                //{
                //    Margin = new Thickness(0, 0, 10, 0),
                //    HeightRequest = 23,
                //    WidthRequest = 23,
                //    VerticalOptions = LayoutOptions.Start,
                //    HorizontalOptions = LayoutOptions.End,
                //    Source = "change.png",
                //}, 0, 0);
                //hmuellquest.Add(new Label()
                //{
                //    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Change_Upper"],// + ( leistung.inout != null && leistung.inout.inout == 1 ? "RAUSSTELLEN":"REINSTELLEN"),
                //    TextColor = Color.FromArgb("#ffffff"),
                //    Margin = new Thickness(0),
                //    Padding = new Thickness(0),
                //    FontSize = 16,
                //    HorizontalOptions = LayoutOptions.Start,
                //}, 1, 0);
                //if (funcB != null && leistung.muell == 1)
                //{
                //    hmuellquest.GestureRecognizers.Clear();
                //    hmuellquest.GestureRecognizers.Add(new TapGestureRecognizer()
                //    {
                //        Command = funcB,
                //        CommandParameter = new ChangeSelectedMuellPos
                //        {
                //            img = imageMuellSign,
                //            img2 = imageMuellSign2,
                //            lb = lbMuell,
                //            pos = leistung
                //        }
                //    });
                //}
                hmuell.Add(lbMuell, 0, 0);
                hmuell.Add(imageMuellSign, 1, 0);
                hmuell.Add(imageMuellSign2, 2, 0);

                //vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGridAddPosRow++;
                vGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                vGrid.Add(hmuell, 0, vGridAddPosRow);
                //vGrid.Add(hmuellquest, 1, 3);
            }

            var hGrid = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 5),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#99042d53"),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            hGrid.Add(imageL,0,0);
            hGrid.Add(vGrid,1,0);
            return hGrid;
        }


        static bool _updatingInWorkPosAnzahl;

        public static void InWorkPosSmallCardEntryAnzahlChanged(object sender, TextChangedEventArgs e)
        {
            if (_updatingInWorkPosAnzahl)
                return;

            var entry = (CustomEntry)sender;
            var leiInWork = (LeistungInWorkWSO)entry.ReturnCommandParameter;

            entry.Dispatcher.Dispatch(() =>
            {
                if (_updatingInWorkPosAnzahl)
                    return;

                _updatingInWorkPosAnzahl = true;
                try
                {
                    var raw = (entry.Text ?? string.Empty)
                        .Replace(".", string.Empty)
                        .Replace(",", string.Empty)
                        .Trim();

                    if (string.IsNullOrWhiteSpace(raw))
                        raw = "0"; // nicht "0,00" (wir parsen nur Ziffern)

                    if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                        v = 0m;

                    var t = v / 100m;
                    var formatted = Utils.formatDEStr(t);

                    if (!string.Equals(entry.Text, formatted, StringComparison.Ordinal))
                        entry.Text = formatted;

                    leiInWork.anzahl = entry.Text;
                }
                finally
                {
                    _updatingInWorkPosAnzahl = false;
                }
            });
        }



        //public static void InWorkAnzahlChange(object sender, FocusEventArgs e)
        //{
        //    var entry = (CustomEntry)sender;
        //    var leiInWork = (LeistungInWorkWSO)entry.ReturnCommandParameter;
        //    try
        //    {
        //        entry.Text = Utils.formatDEStr(decimal.Parse(entry.Text));
        //    }
        //    catch (Exception)
        //    {
        //        leiInWork.anzahl = "1,00";
        //        return;
        //    }
        //    leiInWork.anzahl = entry.Text;
        //}

        static bool _updatingInWorkAnzahl;

        public static void InWorkAnzahlChange(object sender, FocusEventArgs e)
        {
            if (_updatingInWorkAnzahl) return;

            var entry = (CustomEntry)sender;
            var leiInWork = (LeistungInWorkWSO)entry.ReturnCommandParameter;

            _updatingInWorkAnzahl = true;
            try
            {
                var text = (entry.Text ?? "").Trim();

                // typische Zwischenzustände abfangen
                if (text.StartsWith(".")) text = text.Substring(1);
                if (text.StartsWith(",")) text = "0" + text;
                if (string.IsNullOrWhiteSpace(text)) text = "0";

                // Optional: wenn Nutzer "." als Dezimaltrenner eingibt, in "," überführen:
                // (nur wenn du das wirklich unterstützen willst)
                text = text.Replace(".", ",");

                if (!decimal.TryParse(text, NumberStyles.Number, De, out var value))
                    value = 1.00m; // oder 0m, je nach Fachlogik

                var formatted = Utils.formatDEStr(value);

                if (entry.Text != formatted)
                    entry.Text = formatted;

                leiInWork.anzahl = entry.Text;
                UpdateAnzahlByTicketImageVisibility(entry, value);
            }
            finally
            {
                _updatingInWorkAnzahl = false;
            }
        }

        public static void InWorkAddSubAnzahlChange(LeistungInWorkWSO l, CustomEntry entry, int add)
            {
                var dec = (decimal.Parse(entry.Text, CultureInfo.GetCultureInfo("de-DE")) + add);
                if (dec < 0) { dec = 0; }
                entry.Text = Utils.formatDEStr(dec);
                l.anzahl = entry.Text;
                //if (AppModel.Instance.allPositionInWork != null && AppModel.Instance.allPositionInWork.leistungen != null
                //    && AppModel.Instance.allPositionInWork.leistungen.Count > 0)
                //{
                //    foreach (var lei in AppModel.Instance.allPositionInWork.leistungen)
                //    {
                //        if(lei.id == l.id)
                //        {
                //            lei.anzahl = l.anzahl;
                //        }
                //    }
                //    LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                //}
                UpdateAnzahlByTicketImageVisibility(entry, dec);
            }

        /// <summary>
        /// Blendet das "w0.png"-Symbol (Anzahl per Ticket noch nicht erfasst) nur ein,
        /// solange die Anzahl 0 ist. Sobald per +/- oder Texteingabe ein Wert &gt; 0
        /// gesetzt wird, wird das Symbol ausgeblendet (und umgekehrt).
        /// </summary>
        private static void UpdateAnzahlByTicketImageVisibility(CustomEntry entry, decimal anzahl)
        {
            try
            {
                // ho_anzahl ist das gemeinsame Elternelement von vanzahl (enthält entry), addBtn, subBtn und dem Bild
                var ho_anzahl = entry?.Parent?.Parent as Layout;
                if (ho_anzahl == null)
                    return;

                foreach (var child in ho_anzahl.Children)
                {
                    if (child is Image img && img.StyleId == "imageAnzahlByTicket")
                    {
                        img.IsVisible = anzahl == 0;
                        break;
                    }
                }
            }
            catch (Exception)
            {
                // Sichtbarkeits-Update ist rein kosmetisch, Fehler hier dürfen den Ablauf nicht stören
            }
        }


        public static Border GetInWorkPositionSmallCardView_DirektPos(AuftragWSO o, KategorieWSO c, LeistungWSO pos, LeistungWSO lei)
        {
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            var anzahl = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_CountSimple_Prefix"] + lei.anzahl,
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.einheit != "std" && pos.art == "Leistung",
            };
            var order = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Order_Prefix"] + o.GetMobileText(),
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
            };
            var category = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Category_Prefix"] + c.GetMobileText(),
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
            };
            var h = new StackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#99042d53"),
            };
            var v = new StackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };

            v.Children.Add(order);
            v.Children.Add(category);
            v.Children.Add(lb);
            v.Children.Add(anzahl);

            h.Children.Add(imageL);
            h.Children.Add(v);

            var mainFrame = new Border()
            {
                Padding = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(0, 5, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
            };

            return mainFrame;
        }

        public static Border GetInWorkPositionSmallCardView(AuftragWSO o, KategorieWSO c, LeistungWSO pos, LeistungInWorkWSO lei, AppModel model)
        {
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            Label anzahl = null;
            if (lei != null)
            {
                anzahl = new Label
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_CountSimple_Prefix"] + lei.anzahl,
                    TextColor = Color.FromArgb("#ffcc00"),
                    Margin = new Thickness(5, 0, 0, 0),
                    FontSize = 12,
                    LineBreakMode = LineBreakMode.WordWrap,
                    HorizontalOptions = LayoutOptions.Start,
                    IsVisible = pos.einheit != "std",
                };
            }
            Label order = null;
            if (o != null)
            {
                order = new Label
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Order_Prefix"] + o.GetMobileText(),
                    TextColor = Color.FromArgb("#ffffff"),
                    Margin = new Thickness(5, 0, 0, 0),
                    FontSize = 12,
                    LineBreakMode = LineBreakMode.WordWrap,
                    HorizontalOptions = LayoutOptions.Fill,
                };
            }

            Label category = null;
            if (c != null)
            {
                category = new Label
                {
                    Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Category_Prefix"] + c.GetMobileText(),
                    TextColor = Color.FromArgb("#ffffff"),
                    Margin = new Thickness(5, 0, 0, 0),
                    FontSize = 12,
                    LineBreakMode = LineBreakMode.WordWrap,
                    HorizontalOptions = LayoutOptions.Fill,
                };
            }
            var h = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#99042d53"),
                ColumnDefinitions = {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };
            var v = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions =                 {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };
            int gz = -1;
            if (order != null) { gz++; v.Add(order, 0, gz); }
            if (category != null){ gz++; v.Add(category, 0, gz); }
            gz++; v.Add(lb,0,gz);
            if (anzahl != null) { gz++; v.Add(anzahl, 0, gz); }

            h.Add(imageL,0,0);
            h.Add(v,0,1);

            var mainFrame = new Border()
            {
                Padding = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(0, 5, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
            };

            return mainFrame;
        }



        public static Border GetInWorkPositionSmallCardViewTicketLeistung(LeistungWSO pos, AppModel model)
        {
            //var _prio = CalcOverdue(pos);
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            var order = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_NoOrder_Text"],
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
            };
            var h = new Grid()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                ColumnSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#99042d53"),
                ColumnDefinitions = {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };
            var v = new Grid()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                RowSpacing = 0,
                HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions =                 {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            v.Add(order, 0, 0);
            v.Add(lb, 0, 1);

            h.Add(imageL, 0, 0);
            h.Add(v, 0, 1);

            var mainFrame = new Border()
            {
                Padding = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(0, 5, 0, 5),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
            };

            return mainFrame;
        }



        public static StackLayout GetPositionInWork(LeistungWSO l, AppModel model)
        {
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 26,
                WidthRequest = 26,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Source = "worker_in_progress_warn_red.png"
            };
            var lb = new Label()
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_CurrentlyInProgress_Text"],
                TextColor = Color.FromArgb("#ff0000"),
                Margin = new Thickness(5, 0, 5, 0),
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.TailTruncation,
            };


            var h = new StackLayout()
            {
                Padding = new Thickness(5, 2, 5, 2),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Start,
            };
            h.Children.Add(imageL);
            h.Children.Add(lb);
            return h;
        }

        public static StackLayout GetPositionWarning(LeistungWSO l)
        {
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 18,
                WidthRequest = 18,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Source = l.prio.image,
                IsVisible = l.prio.showWarn,
            };
            var lb = new Label()
            {
                Text = l.prio.warnText,
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 5, 0),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.WordWrap,
            };

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(l.prio.badgeColor),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center,
                Margin = new Thickness(0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 5 },
                IsVisible = l.prio.showBadge && (l.prio.days > 10000000 ? false : true),
                Content = new Label
                {
                    Text = Int32.Parse((l.prio.days > 10000000 ? "0" : l.prio.days + "")).ToString(),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    FontSize = 12,
                    TextColor = Colors.White,
                    HorizontalTextAlignment = TextAlignment.Center
                }
            };

            var h = new StackLayout()
            {
                Padding = new Thickness(5, 1, 5, 1),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Start,
                BackgroundColor = Color.FromArgb(l.prio.barColor),
                IsVisible = l.prio.showWarn,
            };
            h.Children.Add(imageL);
            h.Children.Add(lb);
            h.Children.Add(badge);
            return h;
        }


        public static StackLayout GetWarningLineText(string text, string barColor)
        {
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 18,
                WidthRequest = 18,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Source = "warn_triangle_yellow.png",
            };
            var lb = new Label()
            {
                Text = text,
                TextColor = Color.FromArgb("#ffffff"),
                Margin = new Thickness(5, 0, 5, 0),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.WordWrap,
            };

            var h = new StackLayout()
            {
                Padding = new Thickness(5, 1, 5, 1),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Start,
                BackgroundColor = Color.FromArgb(barColor),
            };
            h.Children.Add(imageL);
            h.Children.Add(lb);
            return h;
        }


        public static Border GetPositionWinterCardView(LeistungWSO pos)
        {
            pos.prio ??= new Prio();
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var direkt = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1",
            };
            var typ = new Label
            {
                Text = pos.timeval + "" + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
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
                BackgroundColor = Color.FromArgb(pos.nichtpauschal == 1 ? "#044320" : "#042d53"),
            };

            var v = new StackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            v.Children.Add(direkt);
            v.Children.Add(typ);

            if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            {
                v.Children.Add(GetWarningLineText(pos.prio.warnText, pos.prio.barColor));
            }

            h.Children.Add(imageL);
            h.Children.Add(v);

            var mainFrame = new Border()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(60, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + pos.id,
            };


            return mainFrame;
        }



        public static Border GetPositionTodoCardView(LeistungWSO pos, AppModel model, bool onlyText)
        {
            pos.prio ??= new Prio();
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };

            var lb = new Label
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };

            var direkt = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1" && !onlyText,
            };

            var typ = new Label
            {
                Text = pos.timeval + "" + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = !onlyText,
            };

            var imageMuellSign2 = new Image
            {
                Margin = new Thickness(0, -32, 0, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "muell_sign.png",
            };

            var imageMuellSign = new Image
            {
                Margin = new Thickness(0, -32, -8, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = pos.muell == 1 ? (pos.inout.inout == 1 ? "muell_out_tonne.png" : "muell_in_tonne.png") : null,
            };

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(pos.prio.badgeColor),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                Margin = new Thickness(-13, -3, 0, 0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 5 },
                IsVisible = pos.prio.showBadge && (pos.prio.days > 10000000 ? false : true),
                Content = new Label
                {
                    Text = Int32.Parse((pos.prio.days > 10000000 ? "0" : pos.prio.days + "")).ToString(),
                    Margin = new Thickness(0),
                    Padding = new Thickness(0),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    FontSize = 10,
                    TextColor = Colors.White,
                    FontAttributes = FontAttributes.Bold,
                    MinimumWidthRequest = 20,
                    LineBreakMode = LineBreakMode.NoWrap,
                    HorizontalTextAlignment = TextAlignment.Center
                }
            };

            var hmuell = new Grid
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                HeightRequest = 1,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = pos.muell == 1,
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = GridLength.Star },
            new ColumnDefinition { Width = GridLength.Auto }
        }
            };

            hmuell.Add(imageMuellSign, 1, 0);
            hmuell.Add(imageMuellSign2, 1, 0);

            var contentGrid = new Grid
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                HorizontalOptions = LayoutOptions.Fill,
                RowSpacing = 0
            };

            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            int currentRow = 0;

            contentGrid.Add(lb, 0, currentRow++);
            contentGrid.Add(direkt, 0, currentRow++);
            contentGrid.Add(typ, 0, currentRow++);

            if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            {
                contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                contentGrid.Add(GetWarningLineText(pos.prio.warnText, pos.prio.barColor), 0, currentRow++);
            }

            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentGrid.Add(hmuell, 0, currentRow++);

            var h = new Grid
            {
                Padding = new Thickness(5),
                Margin = new Thickness(0),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb(pos.nichtpauschal == 1 ? "#044320" : "#042d53"),
                ColumnSpacing = 0,
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = GridLength.Auto },
            new ColumnDefinition { Width = GridLength.Auto },
            new ColumnDefinition { Width = GridLength.Star }
        }
            };

            h.Add(imageL, 0, 0);
            h.Add(badge, 1, 0);
            h.Add(contentGrid, 2, 0);

            var mainFrame = new Border
            {
                Padding = new Thickness(0),
                Margin = new Thickness(60, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + pos.id,
            };

            return mainFrame;
        }



        public static Border GetPositionTodoCardViewTicket(LeistungWSO pos, AppModel model, bool inwork)
        {
            pos.prio ??= new Prio();
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };

            var lb = new Label
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };

            var direkt = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1",
            };

            var typ = new Label
            {
                Text = pos.nichtpauschal == 1 ? "Nach Bedarf" : pos.timeval,
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                FontAttributes = pos.nichtpauschal == 1 ? FontAttributes.Bold : FontAttributes.None,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
            };


            var contentGrid = new Grid
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                HorizontalOptions = LayoutOptions.Fill,
                RowSpacing = 0
            };

            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            int currentRow = 0;

            contentGrid.Add(lb, 0, currentRow++);
            contentGrid.Add(direkt, 0, currentRow++);
            contentGrid.Add(typ, 0, currentRow++);

            //if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            //{
            //    contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            //    contentGrid.Add(GetWarningLineText(pos.prio.warnText, pos.prio.barColor), 0, currentRow++);
            //}                        

            var h = new Grid
            {
                Padding = new Thickness(5),
                Margin = new Thickness(0),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#042d53"),
                ColumnSpacing = 0,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };


            if (inwork)
            {
                var warn = GetPositionInWork(pos, model);
                warn.Margin = new Thickness(-35, 5, 0, 0);
                contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                contentGrid.Add(warn, 0, currentRow++);
            }

            h.Add(imageL, 0, 0);
            h.Add(contentGrid, 2, 0);

            var mainFrame = new Border
            {
                Padding = new Thickness(0),
                Margin = new Thickness(30, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + pos.id,
            };

            return mainFrame;
        }



        public static Border GetPositionTodoCardView_aaa(LeistungWSO pos, AppModel model, bool onlyText)
        {
            var imageL = new Image
            {
                Margin = new Thickness(0, 0, 5, 0),
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                Source = (pos.art == "Leistung" ? "leistung_symbol.png" :
                            (pos.art == "Produkt" ? "produkt_symbol.png" :
                                (pos.art == "Texte" ? "text_symbol.png" :
                                (pos.art == "Check" ? "check_white.png" :
                                    "quest.png"
                         ))))
            };
            var lb = new Label()
            {
                Text = pos.GetMobileText(),
                TextColor = Color.FromArgb("#cccccc"),
                Margin = new Thickness(5, 0, 5, 1),
                FontSize = 12,
                HorizontalOptions = LayoutOptions.Start,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var direkt = new Label
            {
                Text = Services.LocalizationResourceManager.Instance["LeistungWSO_Direkterfassung_Prefix"] + pos.dstd.ToString("00") + ":" + pos.dmin.ToString("00"),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = pos.type == "1" && !onlyText,
            };
            var typ = new Label
            {
                Text = pos.timeval + "" + Services.LocalizationResourceManager.Instance["LeistungWSO_Zuletzt_Prefix"] + (pos.prio != null && pos.prio.lastWorkDate != null ? pos.prio.lastWorkDate.Value.ToString("dd.MM.yyyy") : Services.LocalizationResourceManager.Instance["LeistungWSO_NotKnown_Text"]),
                TextColor = Color.FromArgb("#ffcc00"),
                Margin = new Thickness(5, 0, 0, 0),
                FontSize = 12,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Start,
                IsVisible = !onlyText,
            };
            var h = new StackLayout()
            {
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb(pos.nichtpauschal == 1 ? "#044320" : "#042d53"),
            };
            var hmuell = new StackLayout()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Spacing = 0,
                HeightRequest = 1,
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Fill,
                IsVisible = pos.muell == 1
            };
            var imageMuellSign2 = new Image
            {
                Margin = new Thickness(0, -32, 0, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = "muell_sign.png",
            };
            var imageMuellSign = new Image
            {
                Margin = new Thickness(0, -32, -8, 0),
                HeightRequest = 32,
                WidthRequest = 32,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Source = pos.muell == 1 ? (pos.inout.inout == 1 ? "muell_out_tonne.png" : "muell_in_tonne.png") : null,
            };
            hmuell.Children.Add(imageMuellSign);
            hmuell.Children.Add(imageMuellSign2);
            var v = new StackLayout()
            {
                Padding = new Thickness(0, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 0,
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Fill,
            };
            v.Children.Add(lb);
            v.Children.Add(direkt);
            v.Children.Add(typ);

            if (double.Parse(pos.lastwork) == 0 && pos.timevaldays > 0)
            {
                v.Children.Add(GetWarningLineText(pos.prio.warnText, pos.prio.barColor));
            }

            v.Children.Add(hmuell);

            var badge = new Border
            {
                BackgroundColor = Color.FromArgb(pos.prio.badgeColor),
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.3f, Radius = 5, Offset = new Point(2, 2) },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                Margin = new Thickness(-13, -3, 0, 0),
                Padding = new Thickness(4, 2, 4, 2),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 5 },
                IsVisible = pos.prio.showBadge && (pos.prio.days > 10000000 ? false : true),
                Content = new Label
                {
                    Text = Int32.Parse((pos.prio.days > 10000000 ? "0" : pos.prio.days + "")).ToString(),
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    FontSize = 10,
                    TextColor = Colors.White,
                    FontAttributes = FontAttributes.Bold,
                    MinimumWidthRequest = 50,
                    LineBreakMode = LineBreakMode.NoWrap,
                    HorizontalTextAlignment = TextAlignment.Center
                }
            };
            h.Children.Add(imageL);
            h.Children.Add(badge);

            h.Children.Add(v);

            var mainFrame = new Border()
            {
                Padding = new Thickness(0),
                Margin = new Thickness(60, 1, 0, 1),
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Colors.Transparent,
                Content = h,
                ClassId = "" + pos.id,
            };

            return mainFrame;
        }


    }
    public class Prio
    {
        public string warnText = "";
        public string barColor = "";
        public ImageSource image = null;
        public string badgeColor = "";
        public double days = 100000000;
        public double underDays = 1360; // unter 4 Jahre (Anzeigen)
        public DateTime? lastWorkDate = null;
        public DateTime? nextWorkDate = null;
        public bool showBadge = true;
        public bool showWarn = true;

        public Prio()
        {
        }

        public static Prio GetLeistungPrio(LeistungWSO l, AppModel model)
        {
            var prio = new Prio();
            double limitDays = 1;

            // Leistungen/Produkte nach Bedarf oder Nach etc.
            if (l.timevaldays == 0)
            {
                //prio.days = prio.days;
                if (double.Parse(l.lastwork) > 0)
                {
                    prio.lastWorkDate = UnixTimeStampToDateTime(double.Parse(l.lastwork)).Date;
                }
                else
                {
                    prio.lastWorkDate = null;
                }
                prio.nextWorkDate = null;

                prio.badgeColor = "#009900";
                prio.barColor = l.nichtpauschal == 1 ? "#70044320" : "#70ff8000";
                prio.showBadge = false;
                prio.warnText = Services.LocalizationResourceManager.Instance["LeistungWSO_Execution_Prefix"] + (l.nichtpauschal == 1 ? (l.timeval + Services.LocalizationResourceManager.Instance["LeistungWSO_Optional_Suffix"]) : l.timeval);
                prio.image = l.nichtpauschal == 1 ? "quest.png" : "time.png";
            }
            else if (double.Parse(l.lastwork) == 0 && l.timevaldays > 0)
            {
                // Wurde noch nie ausgeführt !!!
                //prio.days = prio.days;
                prio.lastWorkDate = null;
                prio.nextWorkDate = null;
                prio.badgeColor = "#009900";
                prio.barColor = "#70cccccc";
                prio.showBadge = false;
                prio.warnText = Services.LocalizationResourceManager.Instance["LeistungWSO_NotExecutedYet_Text"];
                //prio.image = model.imagesBase.InfoCircle;
                prio.image = "ic_info_b.png";//AppModel._Instance.imagesBase.InfoCircle,
            }
            else if (long.Parse(l.lastwork) > 1 && l.timevaldays > 0)
            {
                if (String.IsNullOrWhiteSpace(l.workat)) { l.workat = "" + (double.Parse(l.lastwork) + (double.Parse("" + l.timevaldays) * 24 * 60 * 60 * 1000)); }
                prio.days = (UnixTimeStampToDateTime(double.Parse(l.workat)).Date - DateTime.Now.Date).TotalDays;
                prio.lastWorkDate = UnixTimeStampToDateTime(double.Parse(l.lastwork)).Date;
                prio.nextWorkDate = DateTime.Now.Date.AddDays(prio.days);

                prio.badgeColor = prio.days < 0 ? "#ff0000" : (prio.days < limitDays ? "#ffcc00" : "#009900");
                prio.barColor = prio.days < 0 ? "#50ff0000" : (prio.days < limitDays ? "#50ffcc00" : "#50009900");
                prio.warnText = prio.days < 0 ? "Überfällig seit (Tagen): " : (prio.days < limitDays ? "Heute fällig! " : "Erst fällig in (Tagen) ");
                prio.image = prio.days < 0 ? "warn_triangle_yellow.png" : (prio.days < limitDays ? "warn_triangle_white.png" : "time.png");
            }
            prio.showWarn = prio.days < 1 || true;

            return prio;
        }
        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp / 1000).ToLocalTime();
            return dtDateTime;
        }

    }

    public class ChangeSelectedMuellPos
    {
        public LeistungWSO pos;
        public Label lb;
        public Image img;
        public Image img2;
    }


}
