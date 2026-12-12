using CommunityToolkit.Maui.Core.Platform;
using Google.Apis.Services;
using Google.Apis.Translate.v2;
using Google.Cloud.Translation.V2;
using iPMCloud.Mobile.Helpers;
using iPMCloud.Mobile.Interfaces;
using iPMCloud.Mobile.Services;
using iPMCloud.Mobile.Views;
using iPMCloud.Mobile.vo;
using iPMCloud.Mobile.vo.GlobalObjects;
using iPMCloud.Mobile.vo.wso;
using MetadataExtractor.Formats.Photoshop;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Animations;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
// TODO: Xamarin.RangeSlider not MAUI-compatible - needs replacement
// using Xamarin.RangeSlider.Forms;

//using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
// TODO: Xamarin.RangeSlider not MAUI-compatible - needs replacement
// using Xamarin.RangeSlider.Forms;

//using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
// TODO: Xamarin.RangeSlider not MAUI-compatible - needs replacement
// using Xamarin.RangeSlider.Forms;

//using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;
// TODO: Xamarin.RangeSlider not MAUI-compatible - needs replacement
// using Xamarin.RangeSlider.Forms;

//using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Layouts;
using Microsoft.Maui.Storage;
// TODO: NativeMedia not MAUI-compatible - needs replacement with Microsoft.Maui.Media
// using NativeMedia;
//using Plugin.Permissions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using ZXing.Net.Maui;
//using static Android.Icu.Text.Transliterator;
//using static AndroidX.Room.FtsOptions;
//using static System.Net.Mime.MediaTypeNames;
//using static Android.Graphics.ColorSpace;
//https://docs.microsoft.com/de-de/xamarin/essentials/preferences?tabs=android

namespace iPMCloud.Mobile
{
    public partial class MainPage : ContentPage
    {
        // private BackgroundWorker backgroundWorker = new BackgroundWorker();

        // Forwarding properties for elements moved into DSGVOPageContainerView
        //private Grid DSGVOPage_Container => DSGVOPageContainerView.ContainerGrid;
        //private Border btn_back_dsgvo => DSGVOPageContainerView.BtnBackDsgvo;
        private WorkerPageContainerView _workerPageContainerView;
        private PersonTimesPageView _personTimesPageView;
        private WorkerPageContainerView WorkerPageContainerView => _workerPageContainerView ??= new WorkerPageContainerView();
        private PersonTimesPageView PersonTimesPageView => _personTimesPageView ??= new PersonTimesPageView();

        // Forwarding properties for elements moved into WorkerPageContainerView
        private Grid WorkerPage_Container => WorkerPageContainerView.ContainerGrid;
        private Border btn_worker_back => WorkerPageContainerView.BtnWorkerBack;
        private VerticalStackLayout btn_workercategorysearch => WorkerPageContainerView.BtnWorkercategorysearch;
        private VerticalStackLayout btn_workernamesearch => WorkerPageContainerView.BtnWorkernamesearch;
        private VerticalStackLayout btn_workerbuildingsearch => WorkerPageContainerView.BtnWorkerbuildingsearch;
        private Label lb_workerbuildingsearche => WorkerPageContainerView.LbWorkerbuildingsearche;
        private CustomEntry entry_workersearch => WorkerPageContainerView.EntryWorkersearch;
        private ScrollView list_worker_scroll => WorkerPageContainerView.ListWorkerScroll;
        private StackLayout list_worker => WorkerPageContainerView.ListWorker;



        public DisplayInfo di = DeviceDisplay.MainDisplayInfo;
        public double density = 0;//> di.Density;           // px pro dp
        public double screenWidthDp = 0;//> di.Width / di.Density;
        public double screenHeightDp = 0;//> di.height / di.Density;

        public string lastPlanTab = "A";
        public string lastPlanTabView = "A";


        public bool isInitialize = false;
        public bool _isShowing = false;
        private bool _isOpeningWorkerModal = false;
        private bool _isOpeningPersonTimesModal = false;

        private iPMCloud.Mobile.Services.IUploadService _uploadService;
        private iPMCloud.Mobile.Services.IBackgroundSyncService _backgroundSyncService;


        public MainPage()
        {
            isInitialize = true;

            InitializeComponent();

            density = di.Density;
            screenWidthDp = di.Width / di.Density;
            screenHeightDp = di.Height / di.Density;
            if (screenWidthDp > 382) { screenWidthDp = 382; }
            if (screenHeightDp > 650) { screenHeightDp = 650; }
            //MainPageAgain();
        }

        /// <summary>
        /// Wird bei jeder Änderung der tatsächlichen Fenstergröße der Page aufgerufen -
        /// insbesondere relevant für iPad Split View / Slide Over, bei dem sich die
        /// Fensterbreite/-höhe ändert, OHNE dass sich die physische Geräteausrichtung
        /// (Rotation) ändert. DeviceDisplay.MainDisplayInfo liefert in diesem Fall weiterhin
        /// die volle physische Bildschirmgröße des Geräts, nicht die tatsächliche App-Fenstergröße -
        /// daher werden screenWidthDp/screenHeightDp hier aus den von MAUI gelieferten,
        /// bereits in Device-Independent-Units vorliegenden Werten aktualisiert.
        /// </summary>
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);

            if (width <= 0 || height <= 0)
                return;

            if (Math.Abs(screenWidthDp - width) < 0.5 && Math.Abs(screenHeightDp - height) < 0.5)
                return;

            screenWidthDp = width;
            screenHeightDp = height;
            if (screenWidthDp > 382) { screenWidthDp = 382; }
            if (screenHeightDp > 650) { screenHeightDp = 650; }

            RefreshDynamicLayoutsForSizeChange();
        }

        /// <summary>
        /// Aktualisiert die Breiten-/Höhenangaben von aktuell sichtbaren, dynamisch
        /// aufgebauten Bereichen (Ticketdetails, Check-Popups), die beim Öffnen fest
        /// anhand von screenWidthDp/screenHeightDp berechnet wurden. Ohne diesen Refresh
        /// bleiben diese Bereiche bei einer Größenänderung des Fensters (z. B. iPad Split
        /// View) auf den zuletzt bekannten Werten stehen, was zu abgeschnittenen oder
        /// überlappenden Inhalten führt.
        /// </summary>
        private void RefreshDynamicLayoutsForSizeChange()
        {
            try
            {
                if (editticket_container != null && editticket_container.IsVisible && currentTicket != null)
                {
                    CreateTicketInfoCard(currentTicket);
                }

                if (CheckPage_Signature_Container != null && CheckPage_Signature_Container.IsVisible)
                {
                    CheckPage_position_Container2.WidthRequest = screenWidthDp;
                    checkQuestStack_signature_scroll.HeightRequest =
                        screenHeightDp - checkQuestStack_signature_scroll.Y - 13;
                }

                if (CheckPage_Bem_Container != null && CheckPage_Bem_Container.IsVisible)
                {
                    CheckPage_Bem_Container.WidthRequest = screenWidthDp;
                    CheckPage_Bem_inner_Container.WidthRequest = screenWidthDp;
                    CheckPage_Bem_inner_Container.HeightRequest = screenHeightDp;
                }

                if (CheckPage_Container != null && CheckPage_Container.IsVisible)
                {
                    CheckPage_Container.WidthRequest = screenWidthDp;
                    CheckPage_position_Container.WidthRequest = screenWidthDp;
                }

                if (popupContainer_quest_personpicker != null && popupContainer_quest_personpicker.IsVisible)
                {
                    popupContainer_quest_personpicker_inner.HeightRequest = screenHeightDp - 100;
                    popupContainer_quest_personpicker_inner.WidthRequest = screenWidthDp - 40;
                }

                if (popupContainer_quest_direktbuchen != null && popupContainer_quest_direktbuchen.IsVisible)
                {
                    popupContainer_quest_direktbuchen_st.WidthRequest = screenWidthDp - 20;
                    popupContainer_quest_direktbuchen_st.HeightRequest = screenHeightDp - 120;
                }

                if (popupContainer_quest_sendlog != null && popupContainer_quest_sendlog.IsVisible)
                {
                    popupContainer_container_sendlog.WidthRequest = screenWidthDp - 40;
                }

                if (popupContainer_quest_sendlog_fail != null && popupContainer_quest_sendlog_fail.IsVisible)
                {
                    popupContainer_container_sendlog_fail.WidthRequest = screenWidthDp - 40;
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: RefreshDynamicLayoutsForSizeChange");
            }
        }

        public async void MainPageAgain()
        {
            try
            {

                isInitialize = true;
                //AppModel.Instance.anImage = backgroundIMG;

                AppModel.Instance.MainPageOverlay = overlay;

                AppModel.Instance._showall_again_OrderCategory_frame = btn_back_inBuildingOrder_category_showall_again;
                AppModel.Instance._showall_OrderCategory_frame = btn_back_inBuildingOrder_category_showall;

                // Show spinner immediately so the page looks responsive, then yield to
                // allow the first frame to paint before heavy initialization runs.
                overlay.IsVisible = true;
                await Task.Yield();


                AppModel.Instance.Lang = Lang.Load();

                ShowDisconnected();

                // GPS/Standort ist optional: Ein ausgeschaltetes GPS oder eine verweigerte
                // Standort-Berechtigung darf die App nicht blockieren. Die restliche
                // Initialisierung läuft deshalb immer weiter, unabhängig vom GPS-Status.
                var checkPerm = await CheckLocationPermissionsAndInitGps();
                if (!checkPerm)
                {
                    AppModel.Logger.Warn("WARN: GPS/Standort nicht verfügbar oder Berechtigung verweigert - App wird ohne GPS fortgesetzt.");
                }

                //if(AppModel.Instance.AllBuildings == null || AppModel.Instance.AllBuildings.Count == 0)
                //{
                //   AppModel.Instance.InitBuildingsAsync();
                //}
                
                SyncPN();
                
                CheckAllSyncFromUpload(true);
                InitStartPageHandlers();

                //ObjektPlanWeekMobile.Delete(AppModel.Instance);
                // Objekte sycnen erforderlich nach 4 Stunden
                SyncBuilding();

                // ***  Wird mit BuildSync ausgeführt !!! ***
                // ***  Init_PlanTabs(((int)DateTime.Now.DayOfWeek));
                // Gespeichert PlanPerson KW vom Mobile Laden wenn vorhanden.
                if (AppModel.Instance.AppControll.showObjektPlans)
                {
                    //var PlanResponse = ObjektPlanWeekMobile.Load(AppModel.Instance);
                    //if (PlanResponse != null) { AppModel.Instance.PlanResponse = PlanResponse; }
                    Fill_DayPicker();
                }

                GetChecksInfo(checkInfoLastView);

                // Load position data on a background thread to avoid blocking the UI thread.
                // LeistungPackWSO.Load only reads AppModel data and performs I/O; the result
                // is assigned back on the UI thread after the await completes.
                AppModel.Instance.allPositionInWork = await Task.Run(() => LeistungPackWSO.Load(AppModel.Instance));

                ShowMainPage();


                frame_plantabA.Margin = new Thickness(0, -3, 2, 0);
                frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
                frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
                frame_plantabC.Margin = new Thickness(0, 0, 2, 0);
                frame_planConA.IsVisible = true;
                frame_planConB.IsVisible = false;
                frame_planConCe.IsVisible = false;
                frame_planConC.IsVisible = false;
                frame_planConCInWork.IsVisible = false;
                ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;
                box_buildingInformation2.IsVisible = true;

                CheckBackgroundDataUsageAsync();
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error("Fehler in MainPageAgain: " + ex.Message + " | StackTrace: " + ex.StackTrace);
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_GenericError_Title"], Services.LocalizationResourceManager.Instance["MainPage_GenericError_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }


        private int checkInfoLastView = 7;  // 7 = offene/faellige    99 = alle
        private async void GetChecksInfo(int view, bool showLoader = false)
        {
            if (AppModel.Instance.AppControll.showChecks)
            {
                if (showLoader)
                {
                    overlay.IsVisible = true;
                    await Task.Delay(1);
                }

                if (view != 0)
                {
                    checkInfoLastView = view;
                }

                var result = await AppModel.Instance.Connections.GetChecksInfo(AppModel.Instance.Person.id, checkInfoLastView);
                if (result != null && result.checks != null)
                {
                    AppModel.Instance.ChecksInfoResponse = result;
                    CheckClass.SaveChecksInfo(AppModel.Instance.ChecksInfoResponse);
                }
                else
                {
                    var loadResp = CheckClass.LoadChecksInfo();
                    AppModel.Instance.ChecksInfoResponse = loadResp;// Wenn keine da, dann New Response()
                }

                SetChecksCount();

                if (showLoader || true)
                {
                    BuildChecksInfoList();
                }
            }
        }


        private async void BuildChecksInfoList()
        {



            //Checklisten nicht anzeigen wenn diese nochim UpladStack sind!
            var stackChecks = CheckClass.LoadAllFromUploadStack();
            List<Int32> inStackIds = new List<Int32>();
            if (stackChecks != null && stackChecks.Count > 0) { stackChecks.ForEach(_ => { inStackIds.Add(_.id); }); }

            AppModel.Instance.ChecksInfoResponse.checks = AppModel.Instance.ChecksInfoResponse.checks.Where(_ => !inStackIds.Contains(_.checkA_id)).ToList();
            var checks = AppModel.Instance.ChecksInfoResponse.checks.OrderBy(_ => _.naeststeFaelligkeitDate);

            frame_planListCeoffen.Children.Clear();// = null;
            frame_planListCefaellig.Children.Clear();// = null;
            frame_planListCeerl.Children.Clear();// = null;

            var oa = checks.Where(_ => _.lastStateOfCheck_a == "Offen").ToList();
            var ob = checks.Where(_ => _.lastStateOfCheck_a != "Offen"
                    && _.naeststeFaelligkeitDate < 8
                    && _.berechnunginterval > 0).ToList();
            var oc = checks.Where(_ => (_.lastStateOfCheck_a != "Offen"
                && _.naeststeFaelligkeitDate >= 8)
                || (_.lastStateOfCheck_a != "Offen"
                && _.berechnunginterval == 0)).ToList();

            foreach (var oaI in oa)
            {
                frame_planListCeoffen.Children.Add(Check.GetOffeneList(
                    oaI, screenWidthDp, new Command<IntBoolParam>(StartOrOpenCheckA)
                    ));
            }
            foreach (var obI in ob)
            {
                frame_planListCefaellig.Children.Add(Check.GetOffeneList(
                obI, screenWidthDp, new Command<IntBoolParam>(StartOrOpenCheckA)
                ));
            }
            if (checkInfoLastView == 99)
            {
                foreach (var ocI in oc)
                {
                    frame_planListCeerl.Children.Add(Check.GetOffeneList(
                    ocI, screenWidthDp, new Command<IntBoolParam>(StartOrOpenCheckA)
                    ));
                }
                frame_planConCe_erlhead.IsVisible = true;
            }
            else
            {
                frame_planConCe_erlhead.IsVisible = false;
            }


            SetChecksCount();
            overlay.IsVisible = false;
            await Task.Delay(1);
        }


        public async void SelectedObjektAufterNotScan_Check(IntBoolParam intBol)
        {
            if (AppModel.Instance.allPositionInWork != null)
            {
                popupContainer_info_notscan_titel.Text = Services.LocalizationResourceManager.Instance["MainPage_Attention_Title"];
                popupContainer_info_notscan_text.Text = Services.LocalizationResourceManager.Instance["MainPage_WorkStillActive_SelectObject_Message"];
                popupContainer_info_notscan_okbtn.GestureRecognizers.Clear();
                var tgr_over_ns = new TapGestureRecognizer();
                tgr_over_ns.Tapped += (object o, TappedEventArgs ev) => { popupContainer_info_notscan.IsVisible = false; };
                tgr_over_ns.Tapped += (object o, TappedEventArgs ev) => { popupContainer_info_notscan.IsVisible = false; };
                popupContainer_info_notscan_okbtn.GestureRecognizers.Add(tgr_over_ns);
                btn_endselectedcancel.GestureRecognizers.Clear();
                popupContainer_info_notscan.IsVisible = true;
            }
            else
            {
                overlay.IsVisible = true;
                await Task.Delay(1);
                AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = intBol.val;
                // Zurücksetzten aller States für die Auswahl der Ausführungen
                AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
                AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = intBol.val;
                AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == intBol.val);
                AppModel.Instance.SettingModel.SaveSettings();
                list_notscan.Children.Clear();
                if (intBol.bol) { ShowMainPage(); }
                else
                {
                    await lastBuilding_Container.FadeToAsync(0, 500, Easing.SpringOut);
                    SetLastBuilding();
                    await lastBuilding_Container.FadeToAsync(1, 500, Easing.SpringIn);
                    overlay.IsVisible = false;
                    await Task.Delay(1);
                }
            }
        }






        private int checkQuestIndex = 0;
        public async void StartOrOpenCheckA(IntBoolParam intBol)
        {
            AppModel.Instance.selectedCheckA = null;
            AppModel.Instance.selectedCheckInfo = null;
            overlay.IsVisible = true;
            await Task.Delay(50);


            foreach (var check in AppModel.Instance.ChecksInfoResponse.checks)
            {
                if (check.id == intBol.val && AppModel.Instance.selectedCheckInfo == null)
                {
                    AppModel.Instance.selectedCheckInfo = check;
                }
            }


            if (AppModel.Instance.AppControll.direktBuchenPos)
            {
                if (AppModel.Instance.allPositionInWork != null)
                {
                    popupContainer_info_notscan_titel.Text = Services.LocalizationResourceManager.Instance["MainPage_Attention_Title"];
                    popupContainer_info_notscan_text.Text = Services.LocalizationResourceManager.Instance["MainPage_WorkStillActive_SelectObjectOrChecklist_Message"];
                    popupContainer_info_notscan_okbtn.GestureRecognizers.Clear();
                    var tgr_over_ns = new TapGestureRecognizer();
                    tgr_over_ns.Tapped += (object o, TappedEventArgs ev) => { popupContainer_info_notscan.IsVisible = false; };
                    tgr_over_ns.Tapped += (object o, TappedEventArgs ev) => { popupContainer_info_notscan.IsVisible = false; };
                    popupContainer_info_notscan_okbtn.GestureRecognizers.Add(tgr_over_ns);
                    btn_endselectedcancel.GestureRecognizers.Clear();
                    popupContainer_info_notscan.IsVisible = true;
                    AppModel.Instance.selectedCheckInfo = null;
                    overlay.IsVisible = false;
                    await Task.Delay(1);
                    return;
                }

                if (AppModel.Instance.LastBuilding == null || (AppModel.Instance.LastBuilding != null
                    && AppModel.Instance.LastBuilding.id != AppModel.Instance.selectedCheckInfo.objektid))
                {
                    // letztes Objekt ist NICHT GLEICH
                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = AppModel.Instance.selectedCheckInfo.objektid;
                    // Zurücksetzten aller States für die Auswahl der Ausführungen
                    AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = AppModel.Instance.selectedCheckInfo.objektid;
                    AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == AppModel.Instance.selectedCheckInfo.objektid);
                    try
                    {
                        AppModel.Logger.Info("CHECK-IN (OHNE QR-SCAN): " + AppModel.Instance.LastBuilding.strasse + " " + AppModel.Instance.LastBuilding.hsnr + AppModel.Instance.LastBuilding.plz + " " + AppModel.Instance.LastBuilding.ort);
                    }
                    catch (Exception) { }
                    AppModel.Instance.SettingModel.SaveSettings();

                    await lastBuilding_Container.FadeToAsync(0, 500, Easing.SpringOut);
                    SetLastBuilding();
                    await lastBuilding_Container.FadeToAsync(1, 500, Easing.SpringIn);
                    overlay.IsVisible = false;
                    await Task.Delay(1);
                }
                StartOrOpenCheckA_next(intBol);
            }
            else
            {
                overlay.IsVisible = false;
                await Task.Delay(1);
                // OBJEKT SCANEN !!!
                if (AppModel.Instance.LastBuilding != null
                    && AppModel.Instance.LastBuilding.id == AppModel.Instance.selectedCheckInfo.objektid)
                {
                    StartOrOpenCheckA_next(intBol);
                }
                else
                {
                    if (AppModel.Instance.allPositionInWork != null 
                        && (AppModel.Instance.allPositionInWork.ticket != null))
                    {
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_OpenWork_Title"],
                            Services.LocalizationResourceManager.Instance["MainPage_ChecklistCannotBeEdited_Message"],
                            Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                    else
                    {
                        ShowBuildingScanPage_Check(intBol);
                    }
                }
            }
        }
        IntBoolParam intBol_Check = null;
        private async void ShowBuildingScanPage_Check(IntBoolParam intBol)
        {
            intBol_Check = intBol;
            ShowBuildingScanPage(true);
        }
        public bool MethodAfterScan_check()
        {
            //lay_buildingscan.Children.Clear();
            ShowMainPage();
            if (AppModel.Instance.LastBuilding != null
                && AppModel.Instance.LastBuilding.id == AppModel.Instance.selectedCheckInfo.objektid)
            {
                StartOrOpenCheckA_next(intBol_Check);
            }
            return true;
        }

        public async void StartOrOpenCheckA_next(IntBoolParam intBol)
        {
            overlay.IsVisible = false;
            await Task.Delay(1);
            intBol_Check = intBol;
            var existCheckAInWork = CheckClass.GiveCheckAToWork();
            if (existCheckAInWork == -1 || (existCheckAInWork > 0 && existCheckAInWork == AppModel.Instance.selectedCheckInfo.checkA_id))
            {
                if (!intBol.bol)
                {
                    // Keine Offene
                    popupContainer_quest_startcheckquest.IsVisible = true;
                }
                else
                {
                    StartOrOpenCheckA_next_now(intBol_Check);
                }
            }
            else
            {
                overlay.IsVisible = false;
                await Task.Delay(1);
                // Es wird noch eine bearbeitet "Offen"
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Checklist_Title"], Services.LocalizationResourceManager.Instance["MainPage_ChecklistInProgress_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                //popupContainer_dialog_titel.Text = "CHECKLISTE";
                //popupContainer_dialog_text.Text = "Diese Checkliste kann nicht gestartet werden, da Sie aktuell noch eine andere Checkliste in bearbeitung haben und zuerst fertig stellen müssen.";
                //popupContainer_dialog.IsVisible = true;

                //popupContainer_dialog_btn_ok.GestureRecognizers.Clear();
                //var tgr_popupContainer_dialog_btn_ok = new TapGestureRecognizer();
                //tgr_popupContainer_dialog_btn_ok.Tapped += (object o, TappedEventArgs ev) =>
                //{
                //    popupContainer_dialog.IsVisible = false;
                //    popupContainer_dialog_btn_ok.GestureRecognizers.Clear();
                //};
                //popupContainer_dialog_btn_ok.GestureRecognizers.Add(tgr_popupContainer_dialog_btn_ok);

                intBol_Check = null;
            }
        }
        public async void StartOrOpenCheckA_next_start()
        {
            popupContainer_quest_startcheckquest.IsVisible = false;
            StartOrOpenCheckA_next_now(intBol_Check);
        }
        public async void StartOrOpenCheckA_next_cancel()
        {
            intBol_Check = null;
            popupContainer_quest_startcheckquest.IsVisible = false;
        }

        public async void StartOrOpenCheckA_next_now(IntBoolParam intBol)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            var list = AppModel.Instance.ChecksInfoResponse.checks;


            if (!intBol.bol)// Keine Offene
            {
                // Starte eine neu Befragung und öffne direkt zur Bearbeitung
                var result = await Task.Run(() => { return AppModel.Instance.Connections.StartCheck(intBol.val); });
                if (result != null)
                {
                    // Wenn es schonmal die Befragung (CheckA) gegeben hatte, dann löschen und aktuelle verwenden
                    var delCheckA = CheckClass.DeleteCheckA(result.id);
                    result.start = JavaScriptDateConverter.Convert(DateTime.Now);
                    CheckClass.SaveCheckA(result);
                    AppModel.Instance.selectedCheckA = result;
                    UpdateChecksInfoResponse(intBol.val);
                }
                else
                {
                    // DIALOG - Konnte nicht geladen werden!
                    // NUR ONLINE MÖGLICH
                    if (!AppModel.Instance.IsInternet)
                    {
                        overlay.IsVisible = false;
                        await Task.Delay(1);
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_NotOnline_Title"],
                            Services.LocalizationResourceManager.Instance["MainPage_NotOnline_ChecklistMessage"],
                            Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                    else
                    {
                        overlay.IsVisible = false;
                        await Task.Delay(1);
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ChecklistStartError_Title"],
                            Services.LocalizationResourceManager.Instance["MainPage_ChecklistStartError_Message"],
                            Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                    return;
                }
            }
            else
            {
                // Öffne offene Befragung und weiter bearbeiten
                var checkA = CheckClass.LoadCheckA(AppModel.Instance.selectedCheckInfo.checkA_id);
                if (checkA != null)
                {
                    AppModel.Instance.selectedCheckA = checkA;
                }
                else
                {
                    // Offen Befragung wurde noch nicht gespeichert!   Hole Offene Befragung
                    var result = await AppModel.Instance.Connections.GetCheckA(AppModel.Instance.selectedCheckInfo.checkA_id);
                    if (result != null)
                    {
                        result.start = JavaScriptDateConverter.Convert(DateTime.Now);
                        CheckClass.SaveCheckA(result);
                        AppModel.Instance.selectedCheckA = result;
                        UpdateChecksInfoResponse(intBol.val);
                    }
                    else
                    {
                        // DIALOG - Konnte nicht geladen werden!
                        // NUR ONLINE MÖGLICH
                        if (!AppModel.Instance.IsInternet)
                        {
                            overlay.IsVisible = false;
                            await Task.Delay(1);
                            await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_NotOnline_Title"],
                                Services.LocalizationResourceManager.Instance["MainPage_NotOnline_ChecklistMessage"],
                                Services.LocalizationResourceManager.Instance["Common_OK"]);
                        }
                        else
                        {
                            overlay.IsVisible = false;
                            await Task.Delay(1);
                            await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ChecklistStartError_Title"],
                                Services.LocalizationResourceManager.Instance["MainPage_ChecklistStartError_Message"],
                                Services.LocalizationResourceManager.Instance["Common_OK"]);
                        }
                        return;
                    }

                }
            }

            CheckPage_Container.WidthRequest = screenWidthDp;
            CheckPage_position_Container.WidthRequest = screenWidthDp;
            CheckPage_Container.IsVisible = true;

            BuildChecksInfoList();

            if (AppModel.Instance.selectedCheckA != null)
            {
                //btn_check_sub.GestureRecognizers.Clear();
                //var tgr_btn_check_sub = new TapGestureRecognizer();
                //tgr_btn_check_sub.Tapped += (object o, TappedEventArgs ev) => { checkQuestIndex--; BuildCheckQuestStack(); };
                //btn_check_sub.GestureRecognizers.Add(tgr_btn_check_sub);
                //btn_check_add.GestureRecognizers.Clear();
                //var tgr_btn_check_add = new TapGestureRecognizer();
                //tgr_btn_check_add.Tapped += (object o, TappedEventArgs ev) => { checkQuestIndex++; BuildCheckQuestStack(); };
                //btn_check_add.GestureRecognizers.Add(tgr_btn_check_add);
                //btn_check_ready.GestureRecognizers.Clear();
                //var tgr_btn_check_ready = new TapGestureRecognizer();
                //tgr_btn_check_ready.Tapped += (object o, TappedEventArgs ev) => { SetReadyCheckA(); };
                //btn_check_ready.GestureRecognizers.Add(tgr_btn_check_ready);

                btn_info_check_text1.Text = AppModel.Instance.selectedCheckA.bezeichnung 
                    + " Datum: " + JavaScriptDateConverter.Convert(long.Parse(AppModel.Instance.selectedCheckA.datum)).ToString("dd.MM.yyyy");
                frame_info_check_badge.Children.Clear();
                frame_info_check_badge.Children.Add(Check.GetBadgeFrame(AppModel.Instance.selectedCheckInfo.naeststeFaelligkeitDate, 30));

                BuildCheckQuestStack();
            }
            overlay.IsVisible = false;
            await Task.Delay(1);
        }

        public void UpdateChecksInfoResponse(Int32 checkid, string state = "Offen")
        {
            foreach (var check in AppModel.Instance.ChecksInfoResponse.checks)
            {
                if (check.id == checkid)
                {
                    check.lastStateOfCheck_a = state;
                }
            }
            if (AppModel.Instance.selectedCheckInfo != null)
            {
                AppModel.Instance.selectedCheckInfo.lastStateOfCheck_a = state;
            }
            CheckClass.SaveChecksInfo(AppModel.Instance.ChecksInfoResponse);
            BuildChecksInfoList();
        }

        public void UpdateChecksInfoResponseWhenDeleteCheckA(Int32 checkid)
        {
            foreach (var check in AppModel.Instance.ChecksInfoResponse.checks)
            {
                if (check.id == checkid)
                {
                    check.checkA_id = 0;
                    check.lastStateOfCheck_a = "-";
                }
            }
            AppModel.Instance.selectedCheckInfo = null;
            AppModel.Instance.selectedCheckA = null;
            CheckClass.SaveChecksInfo(AppModel.Instance.ChecksInfoResponse);
            BuildChecksInfoList();
        }


        public void OpenDelCheckA()
        {
            popupContainer_quest_delcheckquest.IsVisible = true;
        }
        public async void DelCheckA_now()
        {
            popupContainer_quest_delcheckquest.IsVisible = false;

            var result = await AppModel.Instance.Connections.DelCheckA(AppModel.Instance.selectedCheckA.id);
            if (result)
            {
                CheckClass.DeleteCheckA(AppModel.Instance.selectedCheckA.id);
                UpdateChecksInfoResponseWhenDeleteCheckA(AppModel.Instance.selectedCheckInfo.id);
                checkQuestStack.Children.Clear();
                CheckPage_Container.IsVisible = false;
            }
        }
        public void DelCheckA_cancel()
        {
            popupContainer_quest_delcheckquest.IsVisible = false;
        }


        public void BuildCheckQuestStack()
        {
            if (checkQuestIndex < 0)
            { checkQuestIndex = 0; }
            if (checkQuestIndex >= AppModel.Instance.selectedCheckA.antworten.Count)
            { checkQuestIndex = AppModel.Instance.selectedCheckA.antworten.Count - 1; }

            int i = 0;
            string holdKatName = "";
            checkQuestStack.Children.Clear();
            CheckLeistungAntwort quest = null;
            AppModel.Instance.selectedCheckA.antworten.ForEach(q =>
            {
                // Wenn "kat" LEER - dann ist für Mobile deaktiviert!
                if (!String.IsNullOrWhiteSpace(q.kat))
                {
                    if (holdKatName != q.kat)
                    {
                        checkQuestStack.Children.Add(Check.GetQuestKategorieHeader(q.kat));
                    }
                    switch (q.type)
                    {
                        case "0":// Ja / Nein / Keine
                            checkQuestStack.Children.Add(Check.GetQuestMain_0(q));
                            break;
                        case "1":// Text
                            checkQuestStack.Children.Add(Check.GetQuestMain_1(q));
                            break;
                        case "2":// Wert
                            checkQuestStack.Children.Add(Check.GetQuestMain_2(q));
                            break;
                        case "3":// Bild
                            checkQuestStack.Children.Add(Check.GetQuestMain_3(q));
                            break;
                        case "4":// Multi
                            if (q.multi == 1)
                            {
                                checkQuestStack.Children.Add(Check.GetQuestMain_4a(q));
                            }
                            else
                            {
                                checkQuestStack.Children.Add(Check.GetQuestMain_4b(q));
                            }
                            break;
                        case "7":// Unterschrift
                            checkQuestStack.Children.Add(Check.GetQuestMain_7(q));
                            break;
                        case "10":// Text
                            checkQuestStack.Children.Add(Check.GetQuestMain_10(q));
                            break;
                    }
                    holdKatName = q.kat;
                }

                if (i == checkQuestIndex) { quest = q; }
                i++;
            });

            //Spacer
            checkQuestStack.Children.Add(
                new StackLayout
                {
                    HeightRequest = 100,
                    MinimumHeightRequest = 100,
                    HorizontalOptions = LayoutOptions.Fill
                });

            UpdateCheckAState();
        }

        public void UpdateCheckAState()
        {
            //checkQuestStack_scroll.HeightRequest = this.Height - checkQuestStack_scroll.Y - img_info_check_typ_container.Height - 6;

            int antMax = AppModel.Instance.selectedCheckA.antworten.Where(_ => _.required == 1 && _.isReady && _.type != "10").Count();
            int antVon = AppModel.Instance.selectedCheckA.antworten.Where(_ => _.required == 1 && _.type != "10").Count();
            int diff = antVon - antMax;

            info_check_text2a.IsVisible = antMax != antVon;
            btn_notice_save_check_ready.IsVisible = antMax == antVon;
            info_check_text1a.Text = string.Format(Services.LocalizationResourceManager.Instance["MainPage_TotalQuestions_Format"], AppModel.Instance.selectedCheckA.antworten.Where(_ => _.type != "10").Count());
            info_check_text2a.Text = "(Pflicht) " + AppModel.Instance.selectedCheckA.antworten.Where(_ => _.required == 1 && _.isReady && _.type != "10").Count()
                + " von " + AppModel.Instance.selectedCheckA.antworten.Where(_ => _.required == 1 && _.type != "10").Count() + " beantwortet";
        }

        public async void CloseCheckA(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1000);

            CheckClass.SaveCheckA(AppModel.Instance.selectedCheckA);
            CheckPage_Container.IsVisible = false;
            // Update CheckInfo mit CheckA
            foreach (var check in AppModel.Instance.ChecksInfoResponse.checks)
            {
                if (check.id == AppModel.Instance.selectedCheckInfo.id)
                {
                    check.checkA_id = AppModel.Instance.selectedCheckA.id;
                    check.lastStateOfCheck_a = "Offen";
                }
            }
            CheckClass.SaveChecksInfo(AppModel.Instance.ChecksInfoResponse);

            await Task.Delay(1000);
            // Befragung speichern und pausieren
            AppModel.Instance.selectedCheckA.antworten.ForEach(_ => _.ClearGui());
            checkQuestStack.Children.Clear();
            overlay.IsVisible = false;
        }

        public async void btn_ReadyCheckAToUploadTapped_check_bem(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            // Convert CheckA to RealRequestCheckA
            AppModel.Instance.selectedCheckA = Check.ConvertToCheckARequest(AppModel.Instance.selectedCheckA);
            AppModel.Instance.selectedCheckA.end = JavaScriptDateConverter.Convert(DateTime.Now);
            foreach (var item in AppModel.Instance.ChecksInfoResponse.checks)
            {
                if (AppModel.Instance.selectedCheckA.refid == item.id)
                {
                    DateTime newFaellig = DateTime.Now;// JavaScriptDateConverter.Convert(long.Parse(item.gueltigbis), 0);
                    if (item.berechnunginterval == 30)
                    {
                        item.gueltigbis = JavaScriptDateConverter.Convert(newFaellig.AddMonths(1)).ToString(); // nächste Ausführung
                        item.naeststeFaelligkeitDate = 30;
                    }
                    else
                    {
                        item.gueltigbis = JavaScriptDateConverter.Convert(newFaellig.AddDays(item.berechnunginterval)).ToString(); // nächste Ausführung 
                        item.naeststeFaelligkeitDate = item.berechnunginterval;
                    }
                    if (item.berechnunginterval == 0)
                    {
                        item.gueltigbis = "0";
                    }
                    item.lastStateOfCheck_a = "Erledigt";
                }
            }
            CheckClass.SaveChecksInfo(AppModel.Instance.ChecksInfoResponse);
            BuildChecksInfoList();

            // Set Guids
            foreach (var antwort in AppModel.Instance.selectedCheckA.antworten)
            {
                antwort.check_guid = AppModel.Instance.selectedCheckA.guid;
                antwort.guid = Guid.NewGuid().ToString();
                if (antwort.bem != null)
                {
                    antwort.bem.antwort_guid = antwort.guid;
                    antwort.bem.guid = Guid.NewGuid().ToString();
                    if (antwort.bem.imgs != null && antwort.bem.imgs.Count > 0)
                    {
                        foreach (var img in antwort.bem.imgs)
                        {
                            img.bem_guid = antwort.bem.guid;
                            img.guid = Guid.NewGuid().ToString();
                            CheckLeistungAntwortBemImg.Save(img);
                            img.url = "";
                        }
                        ;
                    }
                }
            }
            ;

            if (CheckClass.ToUploadStack(AppModel.Instance.selectedCheckA))
            {
                CheckClass.DeleteCheckA(AppModel.Instance.selectedCheckA.id);
                CheckAllSyncFromUpload();
            }

            await Task.Delay(1000);
            //AppModel.Instance.selectedCheckA.antworten.ForEach(_ => _.ClearGui());
            checkQuestStack.Children.Clear();
            CheckPage_Container.IsVisible = false;

            // //GetChecksInfo(checkInfoLastView, true);
            overlay.IsVisible = false;
            await Task.Delay(1);
        }

        public async void OpenCheckA_Singature(CheckLeistungAntwort quest)
        {
            SignatureResult result = await SignatureModalPage.ShowAsync(this);
            if (result is null)
            {
                quest.img_sig.Source = null;
                //quest.signPad.Clear();
                return;
            }

            byte[] pngBytes = result.PngBytes;
            ImageSource signatureImage = result.Image;

            await quest.Tap_a7_ReturnSig(pngBytes, signatureImage);
            quest.img_sig.Source = signatureImage;
        }

        public void OpenCheckA_Singatureaa(CheckLeistungAntwort quest)
        {
            CheckPage_position_Container2.WidthRequest = screenWidthDp;
            checkQuestStack_signature_scroll.HeightRequest = screenHeightDp - checkQuestStack_signature_scroll.Y - 13;
            checkQuestStack_signature.Children.Clear();
            quest.signPad = Check.GetSignElement();
            //checkQuestStack_signature.Children.Add(Check.GetQuestMain_7_PopUp(quest));
            CheckPage_Signature_Container.IsVisible = true;
        }
        public void CloseCheckA_Singature(object sender, EventArgs e)
        {
            CheckPage_Signature_Container.IsVisible = false;
        }

        public async void SetCheckAToReady(object sender, EventArgs e)
        {
            // Befragung beenden
            checkQuestStack.Children.Clear();
            CheckPage_Container.IsVisible = false;
        }



        private bool _SelectedPosForNotice_check_bem_isquest = false;
        private CheckLeistungAntwort _SelectedPosForNotice_check_bem = null;

        public async void ShowNoticeView_check_bem(CheckLeistungAntwort quest, bool isQuest = false, bool isSign = false)
        {
            _SelectedPosForNotice_check_bem_isquest = isQuest;
            double w = screenWidthDp;
            double h = screenHeightDp;

            CheckPage_Bem_Container.WidthRequest = w;
            CheckPage_Bem_inner_Container.WidthRequest = w;
            CheckPage_Bem_inner_Container.HeightRequest = h;
            btn_takePhoto_frame_check_bem.IsVisible = true;
            btn_takePhotoAttachment_frame_check_bem.IsVisible = true;

            entry_notice_container_check_bem.IsVisible = !isQuest || isSign;
            photobar_check_bem.IsVisible = !isSign;
            CheckPage_Bem_Title.Text = !isQuest ? Services.LocalizationResourceManager.Instance["MainPage_Comment_Title"] : Services.LocalizationResourceManager.Instance["MainPage_AddImages_Title"];

            overlay.IsVisible = true;
            await Task.Delay(1);

            //_SelectedBemerkungForNotice_check_bem = new BemerkungWSO();
            if (quest.bemWSO == null) { quest.bemWSO = new BemerkungWSO(); }
            _SelectedPosForNotice_check_bem = quest;

            var stackPos = Check.GetQuestMain_3_inlay(quest);
            noticeFor_Pos_check_bem.Children.Clear();
            noticeFor_Pos_check_bem.Children.Add(stackPos);
            if (quest.bemWSO != null && quest.bemWSO.photos != null && quest.bemWSO.photos.Count > 0)
            {
                foreach (var ph in quest.bemWSO.photos)
                {
                    if (ph.bytes != null && ph.bytes.Length > 0)
                    {
                        ph.stack = BildWSO.GetAttachmentForNoticeElement(
                                ImageSource.FromStream(() => new MemoryStream(ph.bytes)),
                                 new DateTime(long.Parse(ph.name)).ToString("dd.MM.yyyy-HH:mm:ss"),
                                 null);

                        var frame = (Border)((StackLayout)(ph.stack.Children[0])).Children[2];
                        frame.GestureRecognizers.Clear();
                        frame.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<BildWSO>(RemoveBildInWork_check_bem), CommandParameter = ph });
                        noticePhotoStack_check_bem.Children.Add(ph.stack);
                    }
                }
                btn_takePhoto_frame_check_bem.IsVisible = (_SelectedPosForNotice_check_bem.bemWSO.photos.Count < 3);
                btn_takePhotoAttachment_frame_check_bem.IsVisible = (_SelectedPosForNotice_check_bem.bemWSO.photos.Count < 3);
            }
            if (quest.bemWSO != null)
            {
                entry_notice_check_bem.Text = quest.bemWSO.text;
            }


            //CheckNoticeFalid_check_bem();

            CheckPage_Bem_Container.IsVisible = true;

            await Task.Delay(1);
            overlay.IsVisible = false;
        }

        public void btn_NoticeBackTapped_check_bem(object sender, EventArgs e)
        {
            this.Focus();
            entry_notice_check_bem.Text = "";
            noticePhotoStack_check_bem.Children.Clear();
            CheckPage_Bem_Container.IsVisible = false;
        }

        public async void btn_NoticeSaveTapped_check_bem(object sender, EventArgs e)
        {
            this.Focus();
            if (!String.IsNullOrWhiteSpace(entry_notice_check_bem.Text.Trim())
                || (_SelectedPosForNotice_check_bem.bemWSO.photos != null
                && _SelectedPosForNotice_check_bem.bemWSO.photos.Count > 0))
            {
                overlay.IsVisible = true;
                await Task.Delay(1);

                _SelectedPosForNotice_check_bem.bemWSO.prio = 0;
                _SelectedPosForNotice_check_bem.bemWSO.gruppeid = AppModel.Instance.selectedCheckInfo.gruppeid;
                _SelectedPosForNotice_check_bem.bemWSO.personid = AppModel.Instance.Person.id;
                _SelectedPosForNotice_check_bem.bemWSO.objektid = AppModel.Instance.selectedCheckA.objektid;
                _SelectedPosForNotice_check_bem.bemWSO.leistungid = _SelectedPosForNotice_check_bem.id;
                _SelectedPosForNotice_check_bem.bemWSO.datum = JavaScriptDateConverter.Convert(DateTime.Now);
                _SelectedPosForNotice_check_bem.bemWSO.text = !_SelectedPosForNotice_check_bem_isquest ? entry_notice_check_bem.Text.Trim() : "";
                _SelectedPosForNotice_check_bem.bemWSO.id = 0;

                if (_SelectedPosForNotice_check_bem_isquest)
                {
                    _SelectedPosForNotice_check_bem.Tap_a3_Pic_Refresh();
                }
                else
                {
                    _SelectedPosForNotice_check_bem.Tap_a_Bem_Refresh();
                }
                await Task.Delay(1);

                entry_notice_check_bem.Text = "";
                noticePhotoStack_check_bem.Children.Clear();


                CheckPage_Bem_Container.IsVisible = false;

                await Task.Delay(1);
                overlay.IsVisible = false;

            }
            else
            {
                _SelectedPosForNotice_check_bem.bemWSO = new BemerkungWSO();
                if (_SelectedPosForNotice_check_bem_isquest)
                {
                    _SelectedPosForNotice_check_bem.Tap_a3_Pic_Refresh();
                }
                else
                {
                    _SelectedPosForNotice_check_bem.Tap_a_Bem_Refresh();
                }

                CheckPage_Bem_Container.IsVisible = false;
            }
        }




        public async Task btn_takePhoto_check_bem(object sender, EventArgs e)
        {
            if (_SelectedPosForNotice_check_bem.bemWSO?.photos?.Count >= 3)
            {
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_LimitReached_Title"], Services.LocalizationResourceManager.Instance["MainPage_MaxThreePhotos_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                return;
            }


            overlay.IsVisible = true;
            await Task.Delay(1);

            AppModel.Instance.UseExternHardware = true;

            try
            {

                var photo = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions
                {
                    CompressionQuality = 75,
                    MaximumHeight = 1024,
                    MaximumWidth = 1024,
                    RotateImage = true,
                    SelectionLimit = 1,
                    PreserveMetaData = true
                });

                if (photo != null)
                {
                    var photoResponse = await PhotoResize.CreatePhotoResponseAsync(photo);
                    var reCo = new Command<BildWSO>(RemoveBildInWork_check_bem);

                    long bildName = DateTime.Now.Ticks;
                    var bildWSO = new BildWSO(_SelectedPosForNotice_check_bem.guid)
                    {
                        bytes = photoResponse.imageBytes,
                        name = bildName.ToString(),
                        stack = BildWSO.GetAttachmentForNoticeElement(
                            photoResponse.GetImageSourceAsThumb(),
                            new DateTime(bildName).ToString("dd.MM.yyyy-HH:mm:ss"),
                            reCo)
                    };
                    var frame = (Border)((StackLayout)(bildWSO.stack.Children[0])).Children[2];
                    frame.GestureRecognizers.Clear();
                    frame.GestureRecognizers.Add(new TapGestureRecognizer()
                    {
                        Command = reCo,
                        CommandParameter = bildWSO
                    });

                    //BildWSO.Save(AppModel.Instance, bildWSO);
                    //_selectedBemerkungForNotice.photos.Add(bildWSO);
                    //noticePhotoStack.Children.Add(bildWSO.stack);
                    //CheckNoticeFalid();

                    if (bildWSO != null)
                    {
                        // BildWSO.Save(AppModel.Instance, bild);
                        _SelectedPosForNotice_check_bem.bemWSO.photos.Add(bildWSO);
                        noticePhotoStack_check_bem.Children.Add(bildWSO.stack);

                        UpdatePhotoButtonsVisibility_check_bem();
                    }
                }
            }
            //catch (PhotoPickerException photoEx)
            //{
            //    AppModel.Logger.Error(
            //        photoEx,
            //        $"(btn_takePhoto_check_bem) Kamera-Fehler in Schritt '{photoEx.Stage}' ({photoEx.FailureKind}).");
            //    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], photoEx.UserMessage, Services.LocalizationResourceManager.Instance["Common_OK"]);
            //}
            catch (OperationCanceledException)
            {
                // Benutzer hat abgebrochen
            }
            catch (Exception ex)
            {
                // Andere Fehler
                AppModel.Logger.Error(ex, "(btn_takePhoto_check_bem) Unerwarteter Fehler beim Foto aufnehmen.");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_PhotoNotCaptured_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            finally
            {
                AppModel.Instance.UseExternHardware = false;
                overlay.IsVisible = false;
            }
        }
        private void UpdatePhotoButtonsVisibility_check_bem()
        {
            var bemWSO = _SelectedPosForNotice_check_bem?.bemWSO;
            if (bemWSO?.photos != null)
            {
                bool hasSpace = bemWSO.photos.Count < 3;
                btn_takePhoto_frame_check_bem.IsVisible = hasSpace;
                btn_takePhotoAttachment_frame_check_bem.IsVisible = hasSpace;
            }
        }

        public async Task btn_pickPhotos_check_bem(object sender, EventArgs e)
        {
            int zp = 0;
            if (_SelectedPosForNotice_check_bem.bemWSO?.photos?.Count >= 3)
            {
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_LimitReached_Title"], Services.LocalizationResourceManager.Instance["MainPage_MaxThreePhotos_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                return;
            }
            if (_SelectedPosForNotice_check_bem.bemWSO?.photos != null)
            {
                zp = _SelectedPosForNotice_check_bem.bemWSO.photos.Count;
            }

            AppModel.Instance.UseExternHardware = true;

            try
            {
                if (!MediaPicker.IsCaptureSupported)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_CameraNotAvailable_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                overlay.IsVisible = true;
                _ = Task.Delay(1);


                var options = new MediaPickerOptions
                {
                    CompressionQuality = 75,
                    MaximumHeight = 1024,
                    MaximumWidth = 1024,
                    SelectionLimit = 3 - zp,
                    PreserveMetaData = true,
                    RotateImage = true
                };
#if !IOS
                //options.RotateImage = true;
#endif

                var photos = await MediaPicker.PickPhotosAsync(options);
                //var photos = await iPMCloud.Mobile.Services.MediaPickerCompat.PickPhotosAsync(options);


                if (photos != null && photos.Count() > 0)
                {
                    foreach (var photo in photos)
                    {
                        var reCo = new Command<BildWSO>(RemoveBildInWork_check_bem);

                        var photoResponse = await PhotoResize.CreatePhotoResponseAsync(photo);

                        long bildName = DateTime.Now.Ticks;
                        var bildWSO = new BildWSO(_SelectedPosForNotice_check_bem.guid)
                        {
                            bytes = photoResponse.imageBytes,
                            name = bildName.ToString(),
                            stack = BildWSO.GetAttachmentForNoticeElement(
                                photoResponse.GetImageSourceAsThumb(),
                                new DateTime(bildName).ToString("dd.MM.yyyy-HH:mm:ss"),
                                reCo)
                        };
                        var frame = (Border)((StackLayout)(bildWSO.stack.Children[0])).Children[2];
                        frame.GestureRecognizers.Clear();
                        frame.GestureRecognizers.Add(new TapGestureRecognizer()
                        {
                            Command = reCo,
                            CommandParameter = bildWSO
                        });


                        if (bildWSO != null)
                        {
                            // BildWSO.Save(AppModel.Instance, bildWSO);
                            _SelectedPosForNotice_check_bem.bemWSO.photos.Add(bildWSO);
                            noticePhotoStack_check_bem.Children.Add(bildWSO.stack);

                            // UI Update
                            if (_SelectedPosForNotice_check_bem.bemWSO?.photos != null)
                            {
                                bool hasSpace = _SelectedPosForNotice_check_bem.bemWSO.photos.Count < 3;
                                btn_takePhoto_frame_check_bem.IsVisible = hasSpace;
                                btn_takePhotoAttachment_frame_check_bem.IsVisible = hasSpace;
                            }
                        }

                    }
                }
            }
            catch (FeatureNotSupportedException exn)
            {
                // Kamera wird nicht unterstützt
                AppModel.Logger.Error($"Fehler Kamera wird nicht unterstützt: {exn.Message}");
            }
            catch (PermissionException exp)
            {
                // Berechtigungen wurden nicht erteilt
                AppModel.Logger.Error("Keine Kamera-Berechtigung (1): " + exp.Message + " :: " + exp.StackTrace);
            }
            catch (OperationCanceledException)
            {
                // Benutzer hat abgebrochen
            }
            catch (Exception ex)
            {
                // Andere Fehler
                AppModel.Logger.Error($"Fehler beim Foto aufnehmen: {ex.Message}");
            }
            finally
            {

                AppModel.Instance.UseExternHardware = false;
                overlay.IsVisible = false;
            }
        }


        public async void RemoveBildInWork_check_bem(BildWSO b)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            noticePhotoStack_check_bem.Children.Remove(b.stack);
            //await Task.Delay(1);
            //BildWSO.Delete(AppModel.Instance, b);
            await Task.Delay(1);
            _SelectedPosForNotice_check_bem.bemWSO.photos.Remove(b);
            btn_takePhoto_frame_check_bem.IsVisible = (_SelectedPosForNotice_check_bem.bemWSO.photos.Count < 3);
            btn_takePhotoAttachment_frame_check_bem.IsVisible = (_SelectedPosForNotice_check_bem.bemWSO.photos.Count < 3);
            //CheckNoticeFalid_check_bem();

            await Task.Delay(1);
            overlay.IsVisible = false;
        }





        private static bool _backgroundDataPromptShown;

        protected override void OnAppearing()
        {
            base.OnAppearing();

            Task.Run(async () => await Ticket.LoadTicketsFromBackendAsync());

            CheckBackgroundDataUsageAsync();

            // Der ReaderView haelt auf Android die Kamera-Session dauerhaft (CameraX bindet die
            // Kamera bereits beim Erstellen des Handlers). Deshalb wird er als Kamera-Besitzer
            // registriert, damit die Taschenlampe ueber ihn geschaltet werden kann, wenn die
            // native SetTorchMode-API mit CAMERA_IN_USE fehlschlaegt.
            if (ReaderView != null)
            {
                FlashlightManager.RegisterCameraOwner(ReaderView);
            }

            // Reset camera state when returning to MainPage (e.g., after company change)
            // This ensures the camera is properly reinitialized
            if (ReaderView != null && ReaderView.IsDetecting)
            {
                try
                {
                    // Stop any active camera session
                    ReaderView.IsDetecting = false;
                    ReaderView.IsTorchOn = false;

#if ANDROID
                    // On Android, explicitly reset visibility and opacity
                    ReaderView.IsVisible = false;
                    ReaderView.Opacity = 0.0;

                    // Reset options to ensure clean state
                    //ReaderView.Options = null;
#endif

                }
                catch (Exception ex)
                {
                    AppModel.Logger.Error($"[MainPage] OnAppearing - Error resetting ReaderView: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Prüft auf Android, ob die Hintergrunddatennutzung für die App eingeschränkt ist,
        /// und fordert den Nutzer bei Bedarf einmalig auf, diese in den Systemeinstellungen zu aktivieren.
        /// </summary>
        private const string BackgroundDataDontAskAgainKey = "BackgroundDataPrompt_DontAskAgain";

        private async void CheckBackgroundDataUsageAsync()
        {
#if ANDROID
            AppModel.Logger.Info("[MainPage] CheckBackgroundDataUsageAsync - Start. PromptShown(Session)={0}, DontAskAgain={1}", _backgroundDataPromptShown, Preferences.Get(BackgroundDataDontAskAgainKey, false));

            if (_backgroundDataPromptShown || Preferences.Get(BackgroundDataDontAskAgainKey, false))
            {
                AppModel.Logger.Info("[MainPage] CheckBackgroundDataUsageAsync - Abbruch: bereits gezeigt oder 'Nicht mehr fragen' aktiv.");
                return;
            }

            try
            {
                var backgroundDataInfo = ResolveService<IBackgroundDataInfo>();
                if (backgroundDataInfo == null)
                {
                    AppModel.Logger.Warn("[MainPage] CheckBackgroundDataUsageAsync - IBackgroundDataInfo nicht via DependencyService auflösbar.");
                    return;
                }

                bool isRestricted = backgroundDataInfo.IsBackgroundDataRestricted();
                AppModel.Logger.Info($"[MainPage] CheckBackgroundDataUsageAsync - IsBackgroundDataRestricted={isRestricted}");

                if (!isRestricted)
                {
                    return;
                }

                _backgroundDataPromptShown = true;

                bool openSettings = await DisplayAlertAsync(
                    Services.LocalizationResourceManager.Instance["MainPage_BackgroundDataUsage_Title"],
                    Services.LocalizationResourceManager.Instance["MainPage_BackgroundDataUsage_Message"],
                    Services.LocalizationResourceManager.Instance["MainPage_OpenSettings"],
                    Services.LocalizationResourceManager.Instance["MainPage_Later"]);

                if (openSettings)
                {
                    backgroundDataInfo.StartSetting();
                }
                else
                {
                    bool dontAskAgain = await DisplayAlertAsync(
                        Services.LocalizationResourceManager.Instance["MainPage_Hint_Title"],
                        Services.LocalizationResourceManager.Instance["MainPage_DontAskAgainQuestion_Message"],
                        Services.LocalizationResourceManager.Instance["MainPage_DontAskAgain"],
                        Services.LocalizationResourceManager.Instance["MainPage_AskAgain"]);

                    if (dontAskAgain)
                    {
                        Preferences.Set(BackgroundDataDontAskAgainKey, true);
                    }
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"[MainPage] CheckBackgroundDataUsageAsync - Error: {ex.Message}", ex);
            }
#endif
        }

        #if ANDROID
        /// <summary>
        /// Löst einen Service aus dem MAUI-Dependency-Injection-Container auf.
        /// DependencyService (Xamarin.Forms-Kompatibilität) hat sich in diesem Projekt als nicht
        /// zuverlässig auflösbar erwiesen; die Services werden stattdessen in MauiProgram.cs
        /// per builder.Services registriert und hierüber abgerufen.
        /// </summary>
        private static T ResolveService<T>() where T : class
        {
            var services = IPlatformApplication.Current?.Services;
            if (services == null)
            {
                AppModel.Logger.Warn($"[MainPage] ResolveService<{typeof(T).Name}> - IPlatformApplication.Current.Services ist null.");
                return null;
            }

            return services.GetService<T>();
        }
#endif

        protected override void OnDisappearing()
        {

            if (ReaderView != null)
            {
                System.Diagnostics.Debug.WriteLine("[MainPage] OnDisappearing - Stopping ReaderView");
                try
                {
                    ReaderView.IsDetecting = false;
                    ReaderView.IsTorchOn = false;

                    // Entferne die Scanner-Registrierung
                    FlashlightManager.UnregisterScanner();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[MainPage] OnDisappearing - Error stopping ReaderView: {ex.Message}");
                }
            }

            if (AppModel.Instance._cts != null && !AppModel.Instance._cts.IsCancellationRequested)
                AppModel.Instance._cts.Cancel();
            base.OnDisappearing();
        }

        private async Task<bool> CheckLocationPermissionsAndInitGps()
        {
            var checkPermissionGPSMessage = await AppModel.Instance.CheckPermissionGPS();
            if (!String.IsNullOrWhiteSpace(checkPermissionGPSMessage))
            {
                checkPermissionGPSMessage = checkPermissionGPSMessage.Replace(";", "\n\n");
                //await DisplayAlertAsync("Berechtigungsproblem!", checkPermissionGPSMessage, "OK");
                //AppModel.Instance.PageNavigator.NavigateTo(TFPageNavigator.PAGE_CLOSEAPP);
                return false;
            }

            return await AppModel.Instance.InitGPSTimer();
        }

        /*********/
        /* PAGES */
        /*********/

        // Back To LoginPage
        private async void BackToLoginPage()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            //AppModel.Instance.SendLogZipFile();

            AppModel.Instance.State.IsBackTappedToLogin = true;

            ClearPageViews();
            ClearPlanDataView();
            StartPage_Container.IsVisible = true;


            AppModel.Instance.PageNavigator.NavigateTo(TFPageNavigator.PAGE_STARTPAGE);
            return;
        }

        public async void ShowMainPage()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            ClearPageViews();
            StartPage_Container.IsVisible = true;

            SetLastBuilding();
            await Task.Delay(1);


            // Selektierte Arbeiten zur Ausführung (noch nicht gestartete Arbeiten)
            btn_showselected_pos_container.IsVisible = AppModel.Instance.allSelectedPositionToWork.Count > 0;
            btn_showselected_pos_container_not.IsVisible = !(AppModel.Instance.allSelectedPositionToWork.Count > 0);
            await Task.Delay(1);
            btn_showselected_pos_container2.IsVisible = AppModel.Instance.allSelectedPositionToWork.Count > 0;

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;


            var dt = String.IsNullOrEmpty(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) ?
                DateTime.Now.AddDays(-2) : new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
            box_buildingInformation.Children.Clear();
            box_buildingInformation.Children.Add(BuildingWSO.GetBuildingInformation(AppModel.Instance, dt));

            await Task.Delay(1);
            SetChecksCount();
        }


        //private async void ShowPN_Page()
        //{
        //    isInitialize = true;
        //    overlay.IsVisible = true;
        //    await Task.Delay(1);

        //    ClearPageViews();
        //    PN_Page_Container.IsVisible = true;


        //    await Task.Delay(1);
        //    overlay.IsVisible = false;
        //    isInitialize = false;
        //}
        public void btn_PN_BackTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }

        private async void ShowDSGVOPage()
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            MainMenuTapped_Done(false);
            await DSGVOPageContainerView.ShowAsync(this);
            overlay.IsVisible = false;
        }


        private async void ShowWorkerPage()
        {
            if (_isOpeningWorkerModal) { return; }
            _isOpeningWorkerModal = true;
            isInitialize = true;
            overlay.IsVisible = true;
            try
            {
                await Task.Delay(1);

                if (!Navigation.ModalStack.Contains(WorkerPageContainerView))
                {
                    await Navigation.PushModalAsync(WorkerPageContainerView, animated: false);
                }
                WorkerPage_Container.IsVisible = true;

                // Handwerker nach Kategorien start anzeigen
                if (workerSelectedViewIndex == 0)
                {
                    // Wenn noch nicht aufgerufen, dann Initialisieren
                    //btn_WorkerCategorySearchTapped(null, null);
                    btn_WorkerBuildingSearchTapped(null, null);
                }

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            finally
            {
                _isOpeningWorkerModal = false;
            }
        }

        private async void ShowNachbuchenPage(int pos)
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            ClearPageViews();
            NachbuchenPage_Container.IsVisible = true;
            btn_nachbuchen_Tapped(pos);

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;
        }




        //private async void ShowBuildingScanPage(bool isCheck)
        //{
        //    try
        //    {
        //        var result = await ScanObjModalPage.ScanAsync(this);
        //        if (!string.IsNullOrWhiteSpace(result))
        //        {
        //            var sp = result.Replace("http://www.ipm-cloud.de/?objektid=", "")
        //                           .Split(new[] { "_" }, StringSplitOptions.RemoveEmptyEntries);

        //            if (sp != null && sp.Length > 0)
        //            {
        //                var CustomerNumber = sp.Length == 1 ? "1" : "" + sp[1];
        //                Int32 buildingid = Int32.Parse(sp[0]);

        //                if (CustomerNumber == AppModel.Instance.SettingModel.SettingDTO.CustomerNumber)
        //                {
        //                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = buildingid;

        //                    if (buildingid > 0 && AppModel.Instance.AllBuildings != null && AppModel.Instance.AllBuildings.Count > 0)
        //                    {
        //                        AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
        //                        AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = buildingid;
        //                        AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == buildingid);

        //                        AppModel.Logger.Info("CHECK-IN: " + AppModel.Instance.LastBuilding.strasse + " " +
        //                                                 AppModel.Instance.LastBuilding.hsnr + " " +
        //                                                 AppModel.Instance.LastBuilding.plz + " " +
        //                                                 AppModel.Instance.LastBuilding.ort);

        //                    }

        //                    AppModel.Instance.SettingModel.SaveSettings();

        //                    AppModel.Instance.UseExternHardware = false;
        //                    if (isCheck)
        //                    {
        //                        MethodAfterScan_check();
        //                    }
        //                    else
        //                    {
        //                        ShowMainPage();
        //                    }
        //                }
        //                else
        //                {
        //                    await DisplayAlertAsync("QR-Code nicht erkannt!",
        //                        "Dieser QR-Code ist zwar ein iPM-Cloud Code jedoch gehört er nicht zum Registrieten Unternehmen! Bitte Probieren Sie es noch einmal oder melden Sie sich in Ihrer Zentrale.",
        //                        "OK");
        //                    AppModel.Instance.UseExternHardware = false;
        //                }
        //            }
        //            else
        //            {
        //                await DisplayAlertAsync("QR-Code nicht erkannt!",
        //                    "Dieser QR-Code kann nicht verwendet werden. Bitte Probieren Sie es noch einmal.",
        //                    "OK");
        //                AppModel.Instance.UseExternHardware = false;
        //            }

        //        }
        //        else
        //        {
        //            AppModel.Instance.UseExternHardware = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await DisplayAlertAsync("Fehler beim Scannen!", "QR-Code konnte nicht gelesen werden.", "OK");
        //        AppModel.Instance.UseExternHardware = false;
        //    }
        //}



        private async void ShowBuildingNotScanPage()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            ClearPageViews();
            NotScanPage_Container.IsVisible = true;
            btn_notscan_allTapped(null, null);
            entry_notscansearch.Focus();

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;
        }
        public async void btn_notscan_allTapped(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            list_notscan.IsVisible = false;
            //todoRangeSlider_container.IsVisible = true;
            entry_notscansearch.Text = "";
            entry_notscansearch_container.IsVisible = true;
            await Task.Delay(1);
            list_notscan.Children.Clear();
            await list_notscan_scroll.ScrollToAsync(0, 0, false);
            //_holdLastTodoList = 1;
        }
        public async void BuildNotScanList(string s)
        {
            list_notscan.Children.Clear();
            await list_notscan_scroll.ScrollToAsync(0, 0, false);
            await Task.Delay(1);
            list_notscan.Children.Add(BuildingWSO.GetObjektNotScanListView(AppModel.Instance, new Command<IntBoolParam>(SelectedObjektAufterNotScan), s));
            await Task.Delay(1);
            list_notscan.IsVisible = true;
            overlay.IsVisible = false;
        }
        private async void Entry_notscansearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            list_notscan.IsVisible = true;
            await Task.Delay(1);
            BuildNotScanList(e.NewTextValue.ToLower());
        }
        public async void SelectedObjektAufterNotScan(IntBoolParam intBol)
        {
            if (AppModel.Instance.allPositionInWork != null)
            {
                popupContainer_info_notscan_titel.Text = Services.LocalizationResourceManager.Instance["MainPage_Attention_Title"];
                popupContainer_info_notscan_text.Text = Services.LocalizationResourceManager.Instance["MainPage_WorkStillActive_SelectObject_Message"];
                popupContainer_info_notscan_okbtn.GestureRecognizers.Clear();
                var tgr_over_ns = new TapGestureRecognizer();
                tgr_over_ns.Tapped += (object o, TappedEventArgs ev) => { popupContainer_info_notscan.IsVisible = false; };
                tgr_over_ns.Tapped += (object o, TappedEventArgs ev) => { popupContainer_info_notscan.IsVisible = false; };
                popupContainer_info_notscan_okbtn.GestureRecognizers.Add(tgr_over_ns);
                btn_endselectedcancel.GestureRecognizers.Clear();
                popupContainer_info_notscan.IsVisible = true;
            }
            else
            {
                overlay.IsVisible = true;
                await Task.Delay(1);
                AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = intBol.val;
                // Zurücksetzten aller States für die Auswahl der Ausführungen
                AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
                AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = intBol.val;
                AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == intBol.val);
                try
                {
                    AppModel.Logger.Info("CHECK-IN (OHNE QR-SCAN): " + AppModel.Instance.LastBuilding.strasse + " " + AppModel.Instance.LastBuilding.hsnr + AppModel.Instance.LastBuilding.plz + " " + AppModel.Instance.LastBuilding.ort);
                }
                catch (Exception) { }
                AppModel.Instance.SettingModel.SaveSettings();
                list_notscan.Children.Clear();
                if (intBol.bol) { ShowMainPage(); }
                else
                {
                    await lastBuilding_Container.FadeToAsync(0, 500, Easing.SpringOut);
                    SetLastBuilding();
                    await lastBuilding_Container.FadeToAsync(1, 500, Easing.SpringIn);
                    overlay.IsVisible = false;
                    await Task.Delay(1);
                }
            }
        }


        private void ShowBuildingScanPage(bool isCheck)
        {
            ShowBuildingScanPageALL(isCheck);

        }

        //private async void ShowBuildingScanPageAndroid(bool isCheck)
        //{
        //    try
        //    {
        //        overlay.IsVisible = true;
        //        await Task.Delay(1);

        //        var result = await ScanObjModalPage.ScanAsync(this);
        //        if (string.IsNullOrWhiteSpace(result))
        //        {
        //            await Task.Delay(1);
        //            overlay.IsVisible = false;
        //            AppModel.Instance.UseExternHardware = false;
        //            //await DisplayAlertAsync("Fehler beim Scannen!", "QR-Code konnte nicht gelesen werden.", "OK");
        //            return;
        //        }
        //        const string marker = "objektid=";
        //        var markerIndex = result?.IndexOf(marker) ?? -1;

        //        if (markerIndex >= 0)
        //        {
        //            var sp = result.Substring(markerIndex + marker.Length)
        //                           .Split(new[] { "_" }, StringSplitOptions.RemoveEmptyEntries);

        //            if (sp != null && sp.Length > 0 && Int32.TryParse(sp[0], out Int32 buildingid))
        //            {
        //                var CustomerNumber = sp.Length == 1 ? "1" : "" + sp[1];
        //                if (CustomerNumber == AppModel.Instance.SettingModel.SettingDTO.CustomerNumber)
        //                {
        //                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = buildingid;

        //                    if (buildingid > 0 && AppModel.Instance.AllBuildings != null && AppModel.Instance.AllBuildings.Count > 0)
        //                    {
        //                        AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
        //                        AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = buildingid;
        //                        AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == buildingid);

        //                        AppModel.Logger.Info("CHECK-IN: " + AppModel.Instance.LastBuilding.strasse + " " +
        //                                                 AppModel.Instance.LastBuilding.hsnr + " " +
        //                                                 AppModel.Instance.LastBuilding.plz + " " +
        //                                                 AppModel.Instance.LastBuilding.ort);

        //                    }

        //                    AppModel.Instance.SettingModel.SaveSettings();

        //                    AppModel.Instance.UseExternHardware = false;
        //                    await Task.Delay(1);
        //                    overlay.IsVisible = false;
        //                    if (isCheck)
        //                    {
        //                        MethodAfterScan_check();
        //                    }
        //                    else
        //                    {
        //                        ShowMainPage();
        //                    }
        //                }
        //                else
        //                {
        //                    await Task.Delay(1);
        //                    overlay.IsVisible = false;
        //                    await DisplayAlertAsync("QR-Code nicht erkannt!",
        //                        "Dieser QR-Code ist zwar ein iPM-Cloud Code jedoch gehört er nicht zum Registrieten Unternehmen! Bitte Probieren Sie es noch einmal oder melden Sie sich in Ihrer Zentrale.",
        //                        "OK");
        //                    AppModel.Instance.UseExternHardware = false;
        //                }
        //            }
        //            else
        //            {
        //                await Task.Delay(1);
        //                overlay.IsVisible = false;
        //                await DisplayAlertAsync("QR-Code nicht erkannt!",
        //                    "Dieser QR-Code kann nicht verwendet werden. Bitte Probieren Sie es noch einmal.",
        //                    "OK");
        //                AppModel.Instance.UseExternHardware = false;
        //            }

        //        }
        //        else
        //        {
        //            await Task.Delay(1);
        //            overlay.IsVisible = false;
        //            await DisplayAlertAsync("Fehler beim Scannen!", "QR-Code konnte nicht gelesen werden.", "OK");
        //            AppModel.Instance.UseExternHardware = false;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        await Task.Delay(1);
        //        overlay.IsVisible = false;
        //        await DisplayAlertAsync("Fehler beim Scannen!", "QR-Code konnte nicht gelesen werden.", "OK");
        //        AppModel.Instance.UseExternHardware = false;
        //    }
        //}

        private bool __isCheck = false;
        private bool __isOutScan = false;
        private int __scanHandled = 0; // 0 = idle, 1 = processing; use Interlocked for thread-safe access

        // EXPERIMENTELL: Setzen Sie dies auf true, wenn Samsung-Geräte immer noch Probleme haben
        // Dies deaktiviert alle Delays und verwendet minimale Einstellungen
        private const bool USE_ULTRA_FAST_MODE = true;

        private async void ShowBuildingScanPageALL(bool isCheck)
        {
            try
            {

                __isCheck = isCheck;
                __isOutScan = false;
                Interlocked.Exchange(ref __scanHandled, 0);

                var hasCameraPermission = await PermissionHelper.EnsureCameraPermissionAsync(
                    "ScanObjModalPage.ScanAsync",
                    async () => await DisplayAlertAsync(
                        Services.LocalizationResourceManager.Instance["MainPage_CameraPermissionDenied_Title"],
                        Services.LocalizationResourceManager.Instance["MainPage_CameraPermissionDenied_Message"],
                        Services.LocalizationResourceManager.Instance["Common_OK"]));
                if (!hasCameraPermission)
                {
                    AppModel.Logger.Error("ShowBuildingScanPageIOS: Kamerazugriff verweigert");
                    return;
                }

                overlay.IsVisible = true;
                await Task.Delay(1);

                view_ScanObjModalPage.IsEnabled = true;

                btn_back_inAddRegScan.GestureRecognizers.Clear();
                var tgr7 = new TapGestureRecognizer();
                tgr7.Tapped -= OnCancelScanObjClicked;
                tgr7.Tapped += OnCancelScanObjClicked;
                btn_back_inAddRegScan.GestureRecognizers.Add(tgr7);
                btn_back_inAddRegScan.InputTransparent = false;

                view_ScanObjModalPage.IsVisible = true;

#if ANDROID
                // Android-spezifische Initialisierung für Kamera

                // Reset to clean state first (wichtig nach Firmenwechsel!)
                try
                {
                    ReaderView.IsDetecting = false;
                    ReaderView.IsTorchOn = false;
                    ReaderView.IsVisible = false;
                    ReaderView.Opacity = 0.0;
                    ReaderView.Options = null;
                    if (!USE_ULTRA_FAST_MODE)
                    {
                        await Task.Delay(100); // Kürzeres Cleanup-Delay
                    }
                    // Ultra-Fast-Mode: kein Delay
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Warn($"[MainPage] Reset error (non-critical): {ex.Message}");
                }


                // Warten auf View-Layout - minimal  
                if (!USE_ULTRA_FAST_MODE)
                {
                    await Task.Delay(50);
                }
                // Ultra-Fast-Mode: kein Delay

                // Sichtbarkeit und Opazität sicherstellen
                ReaderView.IsVisible = true;
                ReaderView.Opacity = 1.0;


                // Layout-Update erzwingen
                ReaderView.InvalidateMeasure();

                // Kamera-Optionen setzen - Aggressiv optimiert für schnelles Scannen auf Samsung
                // Basierend auf funktionierende Xamarin-Einstellungen
                ReaderView.Options = new ZXing.Net.Maui.BarcodeReaderOptions
                {
                    Formats = ZXing.Net.Maui.BarcodeFormat.QrCode,
                    AutoRotate = true,
                    Multiple = false,
                    TryHarder = false, // False für schnelleres Scannen
                    TryInverted = true, // Hilft bei invertierten QR-Codes
                    DelayBetweenAnalyzingFrames = USE_ULTRA_FAST_MODE ? 30 : 50,
                    InitialDelayBeforeAnalyzingFrames = USE_ULTRA_FAST_MODE ? 0 : 100,
                    DelayBetweenContinuousScans = USE_ULTRA_FAST_MODE ? 0 : 100,
                    CharacterSet = "UTF-8",
                    CameraResolutionSelector = availableResolutions =>
                    {
                        var resolutions = availableResolutions.ToList();

                        // Log verfügbare Auflösungen für Debugging
                        AppModel.Logger.Info($"[MainPage] Available resolutions: {string.Join(", ", resolutions.Select(r => $"{r.Width}x{r.Height}"))}");

                        if (USE_ULTRA_FAST_MODE)
                        {
                            // Ultra-Fast-Mode: Niedrigste sinnvolle Auflösung für maximale Speed
                            var selected = resolutions
                                .Where(r => r.Width >= 640 && r.Height >= 480) // Minimum VGA
                                .OrderBy(r => r.Width * r.Height) // Niedrigste zuerst
                                .FirstOrDefault() ?? resolutions.First();

                            AppModel.Logger.Info($"[MainPage] ULTRA FAST MODE - Selected resolution: {selected.Width}x{selected.Height}");
                            return selected;
                        }
                        else
                        {
                            // Standard: Mittlere Auflösung (720p Bereich)
                            var selected = resolutions
                                .OrderBy(r => Math.Abs((r.Width * r.Height) - (1280 * 720)))
                                .ThenByDescending(r => r.Width * r.Height)
                                .First();

                            AppModel.Logger.Info($"[MainPage] Selected resolution: {selected.Width}x{selected.Height}");
                            return selected;
                        }
                    }
                };

                // Kürzeres Delay für schnellere Kamera-Initialisierung
                // Samsung braucht etwas Zeit, aber nicht zu viel
                //if (!USE_ULTRA_FAST_MODE)
                //{
                //    //await Task.Delay(150);
                //}
                // Ultra-Fast-Mode: kein Delay

#endif

                ReaderView.IsTorchOn = false;
                ReaderView.IsDetecting = true;

                // Registriere den Scanner für zentrale Taschenlampen-Steuerung
                FlashlightManager.RegisterScanner(ReaderView);

#if ANDROID
                System.Diagnostics.Debug.WriteLine("[MainPage] IsDetecting = true - Camera should now be active");

                // Minimales Check-Delay für Samsung-Geräte
                await Task.Delay(50);
                System.Diagnostics.Debug.WriteLine($"[MainPage] 50ms after IsDetecting=true - IsDetecting={ReaderView.IsDetecting}");
#endif

                await Task.Delay(1);
                overlay.IsVisible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MainPage] ERROR in ShowBuildingScanPageALL: {ex.Message}");
                AppModel.Logger?.Error($"ShowBuildingScanPageALL error: {ex}");
                OnCancelScanObjClicked(null, null);
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ScanError_Title"], Services.LocalizationResourceManager.Instance["MainPage_ScanError_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }
        private async void ReaderView_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            // Atomically claim the event; discard duplicates / rapid repeated fires.
            if (Interlocked.CompareExchange(ref __scanHandled, 1, 0) != 0) return;

            var result = e.Results?.FirstOrDefault()?.Value;

            // BarcodesDetected may fire on a background thread – marshal all UI work to the main thread.
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                try
                {
                    if (overlay == null)
                    {
                        AppModel.Logger?.Error("ERROR: overlay is null in ReaderView_BarcodesDetected");
                        return;
                    }

                    overlay.IsVisible = true;
                    await Task.Delay(1);

                    if (string.IsNullOrWhiteSpace(result))
                    {
                        OnCancelScanObjClicked(null, null);
                        return;
                    }

                    const string marker = "objektid=";
                    var markerIndex = result?.IndexOf(marker) ?? -1;

                    if (markerIndex >= 0)
                    {
                        var sp = result.Substring(markerIndex + marker.Length)
                                       .Split(new[] { "_" }, StringSplitOptions.RemoveEmptyEntries);

                        if (sp != null && sp.Length > 0 && Int32.TryParse(sp[0], out Int32 buildingid))
                        {
                            var CustomerNumber = sp.Length == 1 ? "1" : "" + sp[1];

                            // Null-Check für SettingModel und SettingDTO
                            if (AppModel.Instance?.SettingModel?.SettingDTO == null)
                            {
                                AppModel.Logger?.Error("ERROR: SettingModel or SettingDTO is null in ReaderView_BarcodesDetected");
                                OnCancelScanObjClicked(null, null);
                                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_SettingsNotLoaded_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                                return;
                            }

                            if (!__isOutScan)
                            {
                                if (CustomerNumber == AppModel.Instance.SettingModel.SettingDTO.CustomerNumber)
                                {
                                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = buildingid;

                                    if (buildingid > 0 && AppModel.Instance.AllBuildings != null && AppModel.Instance.AllBuildings.Count > 0)
                                    {
                                        AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
                                        AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = buildingid;
                                        AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == buildingid);

                                        if (AppModel.Instance.LastBuilding != null)
                                        {
                                            AppModel.Logger.Info("CHECK-IN: " + AppModel.Instance.LastBuilding.strasse + " " +
                                                                 AppModel.Instance.LastBuilding.hsnr + " " +
                                                                 AppModel.Instance.LastBuilding.plz + " " +
                                                                 AppModel.Instance.LastBuilding.ort);
                                        }
                                        else
                                        {
                                            AppModel.Logger.Warn("WARN: CHECK-IN Objekt mit ID " + buildingid + " nicht gefunden in AllBuildings (List).");
                                        }

                                    }

                                    AppModel.Instance.SettingModel.SaveSettings();

                                    OnCancelScanObjClicked(null, null);

                                    if (__isCheck)
                                    {
                                        MethodAfterScan_check();
                                    }
                                    else
                                    {
                                        ShowMainPage();
                                    }
                                }
                                else
                                {

                                    OnCancelScanObjClicked(null, null);
                                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_QrNotRecognized_Title"],
                                        Services.LocalizationResourceManager.Instance["MainPage_QrWrongCompany_Message"],
                                        Services.LocalizationResourceManager.Instance["Common_OK"]);
                                }
                            }
                            else
                            {
                                AppModel.Instance.OutScanBuilding = null;
                                if (CustomerNumber == AppModel.Instance.SettingModel.SettingDTO.CustomerNumber)
                                {
                                    if (AppModel.Instance.AllBuildings != null && AppModel.Instance.AllBuildings.Count > 0)
                                    {
                                        AppModel.Instance.OutScanBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == buildingid);
                                        if (AppModel.Instance.OutScanBuilding != null)
                                        {
                                            AppModel.Logger.Info("CHECK-OUT: " + AppModel.Instance.OutScanBuilding.strasse + " " +
                                                                 AppModel.Instance.OutScanBuilding.hsnr + " " +
                                                                 AppModel.Instance.OutScanBuilding.plz + " " +
                                                                 AppModel.Instance.OutScanBuilding.ort);
                                        }
                                        else
                                        {
                                            AppModel.Logger.Warn("WARN: CHECK-OUT Objekt mit ID " + buildingid + " nicht gefunden in AllBuildings (List).");
                                        }
                                    }

                                    OnCancelScanObjClicked(null, null);
                                    MethodAfterOutScan();
                                }
                                else
                                {
                                    OnCancelScanObjClicked(null, null);
                                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_QrNotRecognized_Title"],
                                        Services.LocalizationResourceManager.Instance["MainPage_QrWrongCompany_Message"],
                                        Services.LocalizationResourceManager.Instance["Common_OK"]);
                                }
                            }


                        }
                        else
                        {
                            OnCancelScanObjClicked(null, null);
                            await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_QrNotRecognized_Title"],
                                Services.LocalizationResourceManager.Instance["MainPage_QrNotUsable_Message"],
                                Services.LocalizationResourceManager.Instance["Common_OK"]);
                        }

                    }
                    else
                    {
                        OnCancelScanObjClicked(null, null);
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ScanError_Title"], Services.LocalizationResourceManager.Instance["MainPage_ScanError_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                }
                catch (Exception ex)
                {
                    AppModel.Logger?.Error($"ERROR in ReaderView_BarcodesDetected: {ex.Message}\n{ex.StackTrace}");
                    OnCancelScanObjClicked(null, null);
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_UnexpectedError_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                }
            });
        }

        private async void OnCancelScanObjClicked(object sender, TappedEventArgs e)
        {

            await Task.Delay(1);
            __isCheck = false;
            __isOutScan = false;
            overlay.IsVisible = false;

            try
            {
                ReaderView.IsTorchOn = false;
                ReaderView.IsDetecting = false;

                // Entferne die Scanner-Registrierung
                FlashlightManager.UnregisterScanner();

#if ANDROID
                // On Android, reset visibility and options for clean restart
                await Task.Delay(100);
                ReaderView.IsVisible = false;
                ReaderView.Opacity = 0.0;
                ReaderView.Options = null;
                // Hinweis: Der Handler wird bewusst NICHT getrennt. Auf diesem Gerät/dieser
                // ZXing-Version bleibt die Kamera-Session auch nach IsDetecting=false aktiv.
                // Solange der Handler verbunden bleibt, kann die Taschenlampe weiterhin über
                // den ReaderView (Kamera-Besitzer) geschaltet werden (siehe FlashlightManager).
#endif
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"OnCancelScanObjClicked camera error: {ex.Message}");
            }

            view_ScanObjModalPage.IsEnabled = false;
            view_ScanObjModalPage.IsVisible = false;
            await Task.Delay(100);
            AppModel.Instance.UseExternHardware = false;
        }


        private void FlashCameraClicked(object sender, EventArgs e)
        {
            ReaderView.IsTorchOn = !ReaderView.IsTorchOn;
        }

        private void ShowBuildingOutScanPage()
        {
            if(AppModel.Instance.allPositionInWork != null && 
                AppModel.Instance.allPositionInWork.ticket != null)
            {
                ShowBuildingOutScanPageTicket();
                return;
            }
#if ANDROID
            ShowBuildingOutScanPageAndroid();
#else
            ShowBuildingOutScanPageIOS();
#endif
        }

        private async void ShowBuildingOutScanPageTicket()
        {
            try
            {
                overlay.IsVisible = true;
                await Task.Delay(1);

                SavesRunningWorksOverTicket(false);

                await Task.Delay(1);
                overlay.IsVisible = false;
            }
            catch (Exception ex)
            {
                await Task.Delay(1);
                overlay.IsVisible = false;
                AppModel.Logger?.Error($"ShowBuildingOutScanPageTicket error: {ex}");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_TicketCloseError_Title"], ex.Message, Services.LocalizationResourceManager.Instance["Common_OK"]);
            }

        }

        public bool OverTicketAuftragInWork()
        {           
            AppModel.Instance.UseExternHardware = false;
            if (AppModel.Instance.OutScanBuilding != null)
            {
                if (AppModel.Instance.OutScanBuilding.id == AppModel.Instance.LastBuilding.id)
                {
                    SavesRunningWorksOverTicket(false);
                    ShowMainPage();
                    return true;
                }
                else
                {
                    popupContainer_quest_overtootherBuilding.IsVisible = true;
                    SavesRunningWorksOver(true);
                }
            }
            return false;
        }

        private async void ShowBuildingOutScanPageAndroid()
        {
            try
            {
                //System.Diagnostics.Debug.WriteLine("[MainPage:OutScanAndroid] Starting...");

                __isOutScan = true;
                Interlocked.Exchange(ref __scanHandled, 0);

                overlay.IsVisible = true;
                await Task.Delay(1);

                view_ScanObjModalPage.IsEnabled = true;

                btn_back_inAddRegScan.GestureRecognizers.Clear();
                var tgr7 = new TapGestureRecognizer();
                tgr7.Tapped -= OnCancelScanObjClicked;
                tgr7.Tapped += OnCancelScanObjClicked;
                btn_back_inAddRegScan.GestureRecognizers.Add(tgr7);
                btn_back_inAddRegScan.InputTransparent = false;

                view_ScanObjModalPage.IsVisible = true;

                // Android-spezifische Initialisierung für Kamera (gleich wie in ShowBuildingScanPageALL)
                //System.Diagnostics.Debug.WriteLine("[MainPage:OutScanAndroid] Resetting ReaderView to clean state...");

                // Reset to clean state first (wichtig nach Firmenwechsel!)
                try
                {
                    ReaderView.IsDetecting = false;
                    ReaderView.IsTorchOn = false;
                    ReaderView.IsVisible = false;
                    ReaderView.Opacity = 0.0;
                    ReaderView.Options = null;
                    await Task.Delay(150);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[MainPage:OutScanAndroid] Reset error (non-critical): {ex.Message}");
                }

                //System.Diagnostics.Debug.WriteLine("[MainPage:OutScanAndroid] Starting camera initialization...");
                await Task.Delay(100);
                ReaderView.IsVisible = true;
                ReaderView.Opacity = 1.0;
                ReaderView.InvalidateMeasure();

                ReaderView.Options = new ZXing.Net.Maui.BarcodeReaderOptions
                {
                    Formats = ZXing.Net.Maui.BarcodeFormats.TwoDimensional,
                    AutoRotate = true,
                    Multiple = false,
                    DelayBetweenAnalyzingFrames = 30,
                    InitialDelayBeforeAnalyzingFrames = 0,
                    DelayBetweenContinuousScans = 0,
                    CharacterSet = "ISO-8859-1",
                    CameraResolutionSelector = availableResolutions =>
                    {
                        var resolutions = availableResolutions.ToList();
                        var selected = resolutions
                            .OrderBy(r => Math.Abs((r.Width * r.Height) - (1280 * 720)))
                            .ThenBy(r => Math.Abs(r.Width - 1280) + Math.Abs(r.Height - 720))
                            .First();
                        //System.Diagnostics.Debug.WriteLine($"[MainPage:OutScanAndroid] Selected resolution: {selected.Width}x{selected.Height}");
                        return selected;
                    }
                };

                await Task.Delay(700);
                //System.Diagnostics.Debug.WriteLine("[MainPage:OutScanAndroid] Enabling camera detection...");

                ReaderView.IsDetecting = true;


                await Task.Delay(500);
                //System.Diagnostics.Debug.WriteLine($"[MainPage:OutScanAndroid] Camera active - IsDetecting={ReaderView.IsDetecting}");


                await Task.Delay(1);
                overlay.IsVisible = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"ShowBuildingOutScanPageAndroid error: {ex}");
                OnCancelScanObjClicked(null, null);
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ScanError_Title"], Services.LocalizationResourceManager.Instance["MainPage_ScanError_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }

        }

        private async void ShowBuildingOutScanPageIOS()
        {
            try
            {
                __isOutScan = true;
                Interlocked.Exchange(ref __scanHandled, 0);

                overlay.IsVisible = true;
                await Task.Delay(1);

                view_ScanObjModalPage.IsEnabled = true;

                btn_back_inAddRegScan.GestureRecognizers.Clear();
                var tgr7 = new TapGestureRecognizer();
                tgr7.Tapped -= OnCancelScanObjClicked;
                tgr7.Tapped += OnCancelScanObjClicked;
                btn_back_inAddRegScan.GestureRecognizers.Add(tgr7);
                btn_back_inAddRegScan.InputTransparent = false;

                view_ScanObjModalPage.IsVisible = true;

                ReaderView.IsDetecting = true;


                await Task.Delay(1);
                overlay.IsVisible = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"[MainPage:OutScan] ERROR: {ex.Message}", ex);
                OnCancelScanObjClicked(null, null);
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ScanError_Title"], Services.LocalizationResourceManager.Instance["MainPage_ScanError_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }

        }

        public bool MethodAfterOutScan()
        {
            if (AppModel.Instance.AppControll.direktBuchenPos)
            {
                if (AppModel.Instance.allPositionInWork != null &&
                AppModel.Instance.allPositionInWork.ticket != null)
                {
                    ShowBuildingOutScanPageTicket();
                    return true;
                }
                try
                {
                    string b = "";
                    if (AppModel.Instance.LastBuilding != null && !String.IsNullOrWhiteSpace(AppModel.Instance.LastBuilding.hsnr))
                    {
                        b = ": " + AppModel.Instance.LastBuilding.strasse + " " + AppModel.Instance.LastBuilding.hsnr + AppModel.Instance.LastBuilding.plz + " " + AppModel.Instance.LastBuilding.ort;
                    }
                    AppModel.Logger.Info("CHECK-OUT (OHNE QR-SCAN) " + b);
                }
                catch (Exception) { }
                SavesRunningWorksOver(false);
                ShowMainPage();
                return true;
            }
            else
            {
                AppModel.Instance.UseExternHardware = false;
                //lay_buildingoutscan.Children.Clear();
                if (AppModel.Instance.OutScanBuilding != null)
                {
                    if (AppModel.Instance.OutScanBuilding.id == AppModel.Instance.LastBuilding.id)
                    {
                        SavesRunningWorksOver(false);
                        ShowMainPage();
                        return true;
                    }
                    else
                    {
                        popupContainer_quest_overtootherBuilding.IsVisible = true;
                        SavesRunningWorksOver(true);
                    }
                }
            }
            return false;
        }
        private async void AuftraegeAuswaehlenView()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            ClearPageViews();
            BuildingOrderPage_Container.IsVisible = true;

            ShowOrderPage();

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;
        }
        private async void ShowOrderPage()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            BuildingOrderPage_category_Container.IsVisible = false;
            BuildingOrderPage_position_Container.IsVisible = false;

            buildingorderlist_category_container.Children.Clear();

            buildingorderlist_order_container.Children.Clear();
            buildingorderlist_order_container.Children.Add(AuftragWSO.GetOrderListView(AppModel.Instance, new Command<AuftragWSO>(SelectOrder)));
            BuildingOrderPage_order_Container.IsVisible = true;

            AppModel.Instance.LastSelectedOrder = null;
            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;
        }
        public async void SelectOrder(AuftragWSO order)
        {
            AppModel.Instance.LastSelectedOrder = order;
            lb_inBuildingOrder_category_text.Text = "" + order.GetMobileText();// + " \nNr.: " + order.id + "  Typ: " + order.typ;
            ShowOrderCategoryPage(order);
        }

        private async void ShowOrderCategoryPage(AuftragWSO order)
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            BuildingOrderPage_order_Container.IsVisible = false;
            BuildingOrderPage_position_Container.IsVisible = false;

            buildingorderlist_category_container.Children.Clear();
            buildingorderlist_category_container.Children.Add(KategorieWSO.GetCategoryListView(AppModel.Instance, new Command<KategorieWSO>(SelectCategory)));
            BuildingOrderPage_category_Container.IsVisible = true;

            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;
        }

        public void btn_showall_OrderCategoryTapped(object sender, EventArgs e)
        {
            AppModel.Instance._showall_OrderCategory = !AppModel.Instance._showall_OrderCategory;
            btn_back_inBuildingOrder_category_showall_txt.Text = AppModel.Instance._showall_OrderCategory ? Services.LocalizationResourceManager.Instance["MainPage_ShowMine_Text"] : Services.LocalizationResourceManager.Instance["MainPage_ShowAll_Text"];

            buildingorderlist_category_container.Children.Clear();
            buildingorderlist_category_container.Children.Add(KategorieWSO.GetCategoryListView(AppModel.Instance, new Command<KategorieWSO>(SelectCategory)));
            BuildingOrderPage_category_Container.IsVisible = true;
        }

        public async void SelectCategory(KategorieWSO category)
        {
            AppModel.Instance.LastSelectedCategory = category;
            lb_inBuildingOrder_categorypos_text.Text = AppModel.Instance.LastSelectedOrder.GetMobileText(); // + " \nNr.: " + AppModel.Instance.LastSelectedOrder.id + "  Typ: " + AppModel.Instance.LastSelectedOrder.typ;
            lb_inBuildingOrder_position_text.Text = category.GetMobileText();
            ShowOrderPositionPage();
        }
        private async void ShowOrderPositionPage()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            await Task.Delay(1);

            BuildingOrderPage_order_Container.IsVisible = false;
            BuildingOrderPage_category_Container.IsVisible = false;

            buildingorderlist_position_container.Children.Clear();
            buildingorderlist_position_container.Children.Add(LeistungWSO.GetPositionListView(AppModel.Instance, new Command<LeistungWSO>(SelectPositionToWork)));
            BuildingOrderPage_position_Container.IsVisible = true;

            AppModel.Instance.LastSelectedPosition = null;

            await Task.Delay(1);
            overlay.IsVisible = false;
            isInitialize = false;
        }
        public async void SelectPositionToWork(LeistungWSO position)
        {
            bool inWork = false;
            if (AppModel.Instance.allPositionInWork != null)
            {
                var foundInWork = AppModel.Instance.allPositionInWork.leistungen.Find(l => l.id == position.id);
                inWork = foundInWork != null;
            }
            if (position.disabled || inWork) { return; }

            overlay.IsVisible = true;
            await Task.Delay(100);

            AppModel.Instance.LastSelectedPosition = position;
            Border framePos = null;
            var selPost = AppModel.Instance.allSelectedPositionToWork.Find(p => p.id == position.id);
            if (selPost != null)
            {
                // entfernen da schon selectiert 
                AppModel.Instance.allSelectedPositionToWork.Remove(position);
                if (AppModel.Instance.allPositionInShowingListView.TryGetValue(position.id, out framePos))
                {
                    position.selected = false;
                    framePos.Content = LeistungWSO.GetPositionCardView(position, AppModel.Instance, ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command).Content;
                }
            }
            else
            {
                // hinzufügen
                AppModel.Instance.allSelectedPositionToWork.Add(position);
                if (AppModel.Instance.allPositionInShowingListView.TryGetValue(position.id, out framePos))
                {
                    position.selected = true;
                    framePos.Content = LeistungWSO.GetSelectedPositionCardView(position, AppModel.Instance, ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command).Content;
                }
            }
            btn_showselected_pos_container.IsVisible = AppModel.Instance.allSelectedPositionToWork.Count > 0;
            btn_showselected_pos_container_not.IsVisible = !(AppModel.Instance.allSelectedPositionToWork.Count > 0);
            //btn_showselected_pos_container2.IsVisible = AppModel.Instance.allSelectedPositionToWork.Count > 0;
            CheckForOptionalToWork();

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void RemoveSelectPositionFromToWork(LeistungWSO position)
        {
            Border framePos;
            SwipeView swipePos;
            // entfernen da schon selectiert 
            AppModel.Instance.allSelectedPositionToWork.Remove(position);
            if (AppModel.Instance.allPositionInShowingListView.TryGetValue(position.id, out framePos))
            {
                framePos.Content = LeistungWSO.GetPositionCardView(position, AppModel.Instance, ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command).Content;
            }
            if (AppModel.Instance.allPositionInShowingSmallListView.TryGetValue(position.id, out swipePos))
            {
                swipePos.IsVisible = false;
            }

            btn_showselected_pos_container.IsVisible = AppModel.Instance.allSelectedPositionToWork.Count > 0;
            btn_showselected_pos_container_not.IsVisible = !(AppModel.Instance.allSelectedPositionToWork.Count > 0);
            btn_showselected_pos_container2.IsVisible = AppModel.Instance.allSelectedPositionToWork.Count > 0;
            CheckForOptionalToWork();

            position.selected = false;
            if (AppModel.Instance.allSelectedPositionToWork.Count == 0)
            {
                //await Task.Delay(100);
                AuswahlAnzeigenTapped_Done(false);
                //await Task.Delay(100);
                if (BuildingOrderPage_order_Container.IsVisible)
                {
                    buildingorderlist_order_container.Children.Clear();
                    buildingorderlist_order_container.Children.Add(AuftragWSO.GetOrderListView(AppModel.Instance, new Command<AuftragWSO>(SelectOrder)));
                }
            }
        }
        public async void CheckForOptionalToWork()
        {
            //return;
            AppModel.Instance.IsOptionalToWork = false;

            if (AppModel.Instance.allSelectedPositionToWork.Count == 0)
            {
                // alles zurücksetzen / in alle Aufträg / alle Kategorien / alle Leistungen
                AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                {
                    o.kategorien.ForEach(c =>
                    {
                        c.leistungen.ForEach(l =>
                        {
                            l.disabled = false;
                            //if (l.selected)
                            //{
                            Border framePos;
                            if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                            {
                                var func = ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command;
                                bool inWork = false;
                                if (AppModel.Instance.allPositionInWork != null)
                                {
                                    var foundInWork = AppModel.Instance.allPositionInWork.leistungen.Find(le => le.id == l.id);
                                    inWork = foundInWork != null;
                                }
                                framePos.Content = inWork ? LeistungWSO.GetInWorkPositionCardView(l, AppModel.Instance, func).Content
                                : LeistungWSO.GetPositionCardView(l, AppModel.Instance, func).Content;
                            }
                            //}
                        });
                    });
                });
            }
            else if (AppModel.Instance.allSelectedPositionToWork.Count > 0)
            {
                var foundProduktPos = AppModel.Instance.allSelectedPositionToWork.Find(i => (i.art == "Produkt"));
                var foundOPPos = AppModel.Instance.allSelectedPositionToWork.Find(i => (i.art == "Leistung" && i.nichtpauschal == 1));
                var foundRegPos = AppModel.Instance.allSelectedPositionToWork.Find(i => (i.art == "Leistung" && i.nichtpauschal == 0));
                // erste Einträge prüfen IsOptional
                if (foundOPPos != null)
                {
                    // OP Leistung gefunden dann keine Regulären leistungen zulassen
                    AppModel.Instance.IsOptionalToWork = true;
                    lb_PosSelectionType_text.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyOptionalPositionsActive_Message"];
                    lb_PosSelectionType_text2.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyOptionalPositionsActive_Message"];
                }
                else if (foundRegPos != null)
                {
                    // Reguläre Leistung gefunden dann keine OP's Leistunge/Produkte/etc. zulassen
                    AppModel.Instance.IsOptionalToWork = false;
                    lb_PosSelectionType_text.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyPlannedPositionsActive_Message"];
                    lb_PosSelectionType_text2.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyPlannedPositionsActive_Message"];
                }
                if (foundOPPos != null || foundRegPos != null)
                {
                    // check nach prüfen alle enable/disable setzten
                    AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                    {
                        o.kategorien.ForEach(c =>
                        {
                            c.leistungen.ForEach(l =>
                            {
                                bool inWork = false;
                                if (AppModel.Instance.allPositionInWork != null)
                                {
                                    var foundInWork = AppModel.Instance.allPositionInWork.leistungen.Find(le => le.id == l.id);
                                    inWork = foundInWork != null;
                                }
                                ICommand func = null;
                                Border framePos;
                                if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                                {
                                    func = ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command;
                                }

                                if (AppModel.Instance.IsOptionalToWork)
                                {
                                    // Nur OPTIONALE
                                    if (l.art == "Leistung" && l.nichtpauschal == 1)
                                    {
                                        l.disabled = false;
                                        if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                                        {
                                            var stackPos = inWork ? LeistungWSO.GetInWorkPositionCardView(l, AppModel.Instance, func)
                                            : (l.disabled ? LeistungWSO.GetDisabledPositionCardView(l, AppModel.Instance, func)
                                            : (l.selected ? LeistungWSO.GetSelectedPositionCardView(l, AppModel.Instance, func)
                                            : LeistungWSO.GetPositionCardView(l, AppModel.Instance, func)));
                                            framePos.Content = stackPos.Content;
                                        }
                                    }
                                    else if (l.art == "Leistung" && l.nichtpauschal == 0)
                                    {
                                        l.disabled = true;
                                        if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                                        {
                                            framePos.Content = inWork ? LeistungWSO.GetInWorkPositionCardView(l, AppModel.Instance, func).Content
                                            : LeistungWSO.GetDisabledPositionCardView(l, AppModel.Instance, func).Content;
                                        }
                                    }
                                }
                                else
                                {
                                    if (l.art == "Leistung" && l.nichtpauschal == 1)
                                    {
                                        l.disabled = true;
                                        if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                                        {
                                            framePos.Content = inWork ? LeistungWSO.GetInWorkPositionCardView(l, AppModel.Instance, func).Content
                                            : LeistungWSO.GetDisabledPositionCardView(l, AppModel.Instance, func).Content;
                                        }
                                    }
                                    else
                                    {
                                        l.disabled = false;
                                        if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                                        {
                                            var stackPos = inWork ? LeistungWSO.GetInWorkPositionCardView(l, AppModel.Instance, func)
                                            : (l.selected ? LeistungWSO.GetSelectedPositionCardView(l, AppModel.Instance, func)
                                            : LeistungWSO.GetPositionCardView(l, AppModel.Instance, func));
                                            framePos.Content = stackPos.Content;
                                        }
                                    }
                                }
                            });
                        });
                    });
                }
                else
                {
                    // alles zurücksetzen 
                    AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                    {
                        o.kategorien.ForEach(c =>
                        {
                            c.leistungen.ForEach(l =>
                            {
                                //if(!l.selected)
                                //{
                                l.disabled = false;
                                Border framePos;
                                if (AppModel.Instance.allPositionInShowingListView.TryGetValue(l.id, out framePos))
                                {
                                    var func = ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command;
                                    bool inWork = false;
                                    if (AppModel.Instance.allPositionInWork != null)
                                    {
                                        var foundInWork = AppModel.Instance.allPositionInWork.leistungen.Find(le => le.id == l.id);
                                        inWork = foundInWork != null;
                                    }

                                    var stackPos = inWork ? LeistungWSO.GetInWorkPositionCardView(l, AppModel.Instance, func)
                                    : (l.selected ? LeistungWSO.GetSelectedPositionCardView(l, AppModel.Instance, func)
                                    : LeistungWSO.GetPositionCardView(l, AppModel.Instance, func));
                                    framePos.Content = stackPos.Content;
                                }

                                //}
                            });
                        });
                    });
                    lb_PosSelectionType_text.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyProductsSelectedSoFar_Message"];
                    lb_PosSelectionType_text2.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyProductsSelectedSoFar_Message"];
                }
            }

        }



        public async void TapNoticeFromPosInWorkTicketLeistung(LeistungWSO position)
        {
            await ShowNoticeViewTicketLeistung(false, position, "inwork");
        }

        private async Task ShowNoticeViewTicketLeistung(bool prio, LeistungWSO pos = null, string backTo = null)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            View posCard = null;
            if (pos != null)
            {
                posCard = LeistungWSO.GetInWorkPositionSmallCardView(null, null, pos, null, AppModel.Instance);
            }

            await Task.Delay(1);
            overlay.IsVisible = false;
            if (pos == null) { return; }

            var result = await NoticeModalPage.ShowAsync(this, pos, backTo, prio, posCard);

            if (result != null)
            {
                overlay.IsVisible = true;
                await Task.Delay(1);

                result.Bemerkung.gruppeid = AppModel.Instance.LastBuilding?.gruppeid ?? 0;
                result.Bemerkung.personid = AppModel.Instance.Person.id;
                //result.Bemerkung.objektid = AppModel.Instance.LastBuilding?.id ?? 0;
                result.Bemerkung.leistungid = 0;
                result.Bemerkung.datum = DateTime.Now.Ticks;

                if (result.Pos != null)
                {
                    var posInWork = AppModel.Instance.allPositionInWork.leistungen.Find(p => p.id == result.Pos.id);
                    posInWork.bemerkungen ??= new List<BemerkungWSO>();

                    pos.bemerkungen ??= new List<BemerkungWSO>();
                    result.Bemerkung.leistungid = posInWork.id;
                    pos.bemerkungen.Add(result.Bemerkung);
                    posInWork.bemerkungen.Add(result.Bemerkung);
                    LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                }

                await Task.Delay(1);
                overlay.IsVisible = false;
            }

            ShowRunningWorksView();
        }


        private async void ShowRunningWorksViewAfterDeleteBemerkungInTicketLeistung()
        {
            try
            {
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                // Wenn Bemerkung aus Leistung gelöscht wird!
                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);

                ClearPageViews();
                RunningWorksPage_Container.Margin = new Thickness(0, 0, 0, 0);
                RunningWorksPage_Container.IsVisible = true;
                btn_RunningWorksOverP_Name.IsVisible = true;
                RunningWorksPage_head_Container.IsVisible = true;

                ShowRunningWorksPage();

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: ShowRunningWorksView(): ");
            }
        }

        private async void ShowRunningWorksViewAfterDeleteBemerkung()
        {
            try
            {
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                // Wenn Bemerkung aus Leistung gelöscht wird!
                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);

                ClearPageViews();
                RunningWorksPage_Container.Margin = new Thickness(0, 0, 0, 0);
                RunningWorksPage_Container.IsVisible = true;
                btn_RunningWorksOverP_Name.IsVisible = false;
                RunningWorksPage_head_Container.IsVisible = true;

                ShowRunningWorksPage();

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: ShowRunningWorksView(): ");
            }
        }
        
        
        public async void ShowRunningTicketWorksView(object obj, EventArgs e)
        {
            try
            {
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                ClearPageViews();
                btn_RunningWorksOverP_Name.IsVisible = true;
                StartPage_Container.IsVisible = true;
                RunningWorksPage_Container.IsVisible = true;
                RunningWorksPage_head_Container.IsVisible = false;
                RunningWorksPage_Container.Margin = new Thickness(0,54,0,0);

                ShowRunningWorksPage();

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: ShowRunningWorksView(): ");
            }
        }


        private async void ShowRunningTicketAuftragWorksView(object o, EventArgs e)
        {
            ShowRunningWorksView();
        }
        private async void ShowRunningWorksView()
        {
            try
            {
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                var isTicket = AppModel.Instance.allPositionInWork != null
                    && AppModel.Instance.allPositionInWork.ticket != null;
                var isTicketWithAuftrag = AppModel.Instance.allPositionInWork != null
                    && AppModel.Instance.allPositionInWork.ticket != null
                    && AppModel.Instance.allPositionInWork.ticket.auftragid > 0;

                ClearPageViews();
                btn_RunningWorksOverP_Name.IsVisible = isTicket;
                RunningWorksPage_Container.Margin = new Thickness(0, 0, 0, 0);
                RunningWorksPage_Container.IsVisible = true; 
                RunningWorksPage_head_Container.IsVisible = true;

                ShowRunningWorksPage();

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: ShowRunningWorksView(): ");
            }
        }

        private async void ShowRunningWorksPage()
        {
            try
            { 
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                var isTicket = AppModel.Instance.allPositionInWork != null 
                    && AppModel.Instance.allPositionInWork.ticket != null;
                var isTicketWithAuftrag = AppModel.Instance.allPositionInWork != null
                    && AppModel.Instance.allPositionInWork.ticket != null 
                    && AppModel.Instance.allPositionInWork.ticket.auftragid > 0;

                var startDT = new DateTime(AppModel.Instance.allPositionInWork.startticks);
                var endDT = DateTime.Now;
                var ts = (endDT - startDT);

                timespan_inwork.Clear();
                timespan_inwork.Add(new Image
                {
                    Margin = new Thickness(0, 0, 10, 0),
                    HeightRequest = 30,
                    WidthRequest = 30,
                    VerticalOptions = LayoutOptions.Center,
                    Source = "time.png"
                }, 0, 0);
                timespan_inwork.Add(new Label
                {
                    Text = startDT.ToString("dd.MM.yy") + "\n" + startDT.ToString("HH:mm"),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    FontSize = 16,
                    TextColor = Colors.White,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0)
                }, 1, 0);
                timespan_inwork.Add(new Label
                {
                    Text = " - ",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    FontSize = 14,
                    TextColor = Colors.Yellow,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0)
                }, 2, 0);
                timespan_inwork.Add(new Label
                {
                    Text = endDT.ToString("dd.MM.yy") + "\n" + endDT.ToString("HH:mm"),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    FontSize = 16,
                    TextColor = Colors.White,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0)
                }, 3, 0);
                timespan_inwork.Add(new Label
                {
                    Text = " = ",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    FontSize = 14,
                    TextColor = Colors.White,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0)
                }, 4, 0);
                timespan_inwork.Add(new Label
                {
                    Text = (ts.TotalDays > 1 ? ts.ToString("%d") + "T " : "") + ts.ToString(@"hh\:mm"),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    FontSize = 20,
                    TextColor = Colors.Yellow,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 0),
                    Padding = new Thickness(0, 0, 0, 0)
                }, 5, 0);
                runningworks_list.Children.Clear();
                if (isTicket)
                {
                    runningworks_list.Children.Add(LeistungWSO.GetTicketInWorkPositionListView(AppModel.Instance,
                        new Command<LeistungWSO>(TapNoticeFromPosInWorkTicketLeistung),
                        new Command(ShowRunningWorksViewAfterDeleteBemerkungInTicketLeistung)));
                }
                else
                {
                    runningworks_list.Children.Add(LeistungWSO.GetInWorkPositionListView(AppModel.Instance,
                        new Command<LeistungWSO>(TapNoticeFromPosInWork),
                        new Command(ShowRunningWorksViewAfterDeleteBemerkung)));
                }
                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error(ex, "ERROR: ShowRunningWorksPage(): ");
            }
        }


        private async void ShowDayOverPage()
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            MainMenuTapped_Done(false);
            await DayOverPageView.ShowAsync(this);
            overlay.IsVisible = false;
        }


        public async void TapNoticeFromPosInWorkDirektPosMuell(LeistungWSO p)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            //var l = new LeistungWSO
            //{
            //    leiInWork = p,
            //    id = p.id,
            //    auftragid = p.auftragid,
            //    objektid = p.objektid,
            //    kategorieid = p.kategorieid,
            //    gruppeid = p.gruppeid,
            //    anzahl = p.anzahl,
            //    lastwork = p.lastwork,
            //    inout = p.inout,
            //    winterservice = p.winterservice,
            //    workat = p.workat,
            //};
            await ShowNoticeViewDirektPos(false, p, "muellpos");

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void TapNoticeFromPosInWorkDirektPos(LeistungWSO position)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            await ShowNoticeViewDirektPos(false, position, "winterpos");

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        private async Task ShowNoticeViewDirektPos(bool prio, LeistungWSO pos = null, string backTo = null)
        {
            View posCard = null;
            BemerkungWSO existingBemerkung = null;
            if (pos != null)
            {
                BuildingWSO building = BuildingWSO.LoadBuilding(AppModel.Instance, pos.objektid);
                var o = building.ArrayOfAuftrag.Find(auf => auf.id == pos.auftragid);
                var c = o.kategorien.Find(kat => kat.id == pos.kategorieid);
                var l = c.leistungen.Find(f => f.id == pos.id);
                posCard = LeistungWSO.GetInWorkPositionSmallCardView_DirektPos(o, c, l, l);

                if (_SelectedBemerkungForNoticeList_DirektPos != null)
                {
                    existingBemerkung = _SelectedBemerkungForNoticeList_DirektPos
                        .FirstOrDefault(item => item.id == pos.id)?.bem;
                }
            }

            var result = await NoticeDirektPosModalPage.ShowAsync(this, pos, backTo, prio, posCard, existingBemerkung);
            if (result == null)
            {
                return;
            }

            overlay.IsVisible = true;
            await Task.Delay(1);
            if (result.IsDeleted)
            {
                UpdateDirektPosNotice(result.Pos, null);
            }
            else if (result.Bemerkung != null)
            {
                result.Bemerkung.gruppeid = result.Pos.gruppeid;
                result.Bemerkung.personid = AppModel.Instance.Person.id;
                result.Bemerkung.objektid = result.Pos.objektid;
                result.Bemerkung.leistungid = result.Pos.id;
                result.Bemerkung.datum = DateTime.Now.Ticks;
                UpdateDirektPosNotice(result.Pos, result.Bemerkung);
            }
            overlay.IsVisible = false;
            await Task.Delay(1);
        }

        private void UpdateDirektPosNotice(LeistungWSO position, BemerkungWSO bemerkung)
        {
            if (position == null || _SelectedBemerkungForNoticeList_DirektPos == null)
            {
                return;
            }

            foreach (var item in _SelectedBemerkungForNoticeList_DirektPos)
            {
                if (item.id != position.id)
                {
                    continue;
                }

                item.bem = bemerkung;
                if (item.bem == null)
                {
                    item.badge.Text = "";
                    item.badgeStack.IsVisible = false;
                }
                else
                {
                    item.badge.Text = "" + (item.bem.photos.Count + (string.IsNullOrWhiteSpace(item.bem.text) ? 0 : 1));
                    item.badgeStack.IsVisible = item.bem.photos.Count() > 0 || !string.IsNullOrWhiteSpace(item.bem.text);
                }
                return;
            }
        }



        public async void TapNoticeFromPosInWork(LeistungWSO position)
        {
            await ShowNoticeView(false, position, "inwork");
        }

        private async Task ShowNoticeView(bool prio, LeistungWSO pos = null, string backTo = null)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            View posCard = null;
            if (pos != null)
            {
                BuildingWSO building = AppModel.Instance.LastBuilding
                    ?? BuildingWSO.LoadBuilding(AppModel.Instance, pos.objektid);
                var o = building.ArrayOfAuftrag.Find(auf => auf.id == pos.auftragid);
                var c = o.kategorien.Find(kat => kat.id == pos.kategorieid);
                var l = c.leistungen.Find(f => f.id == pos.id);
                var lInWork = AppModel.Instance.allPositionInWork.leistungen.Find(f => f.id == pos.id);
                posCard = LeistungWSO.GetInWorkPositionSmallCardView(o, c, l, lInWork, AppModel.Instance);
            }

            await Task.Delay(1);
            overlay.IsVisible = false;

            var result = await NoticeModalPage.ShowAsync(this, pos, backTo, prio, posCard);

            if (result != null)
            {
                overlay.IsVisible = true;
                await Task.Delay(1);

                result.Bemerkung.gruppeid = AppModel.Instance.LastBuilding?.gruppeid ?? 0;
                result.Bemerkung.personid = AppModel.Instance.Person.id;
                result.Bemerkung.objektid = AppModel.Instance.LastBuilding?.id ?? 0;
                result.Bemerkung.leistungid = 0;
                result.Bemerkung.datum = DateTime.Now.Ticks;

                if (result.Pos != null)
                {
                    var posInWork = AppModel.Instance.allPositionInWork.leistungen.Find(p => p.id == result.Pos.id);
                    posInWork.bemerkungen ??= new List<BemerkungWSO>();
                    result.Bemerkung.leistungid = result.Pos.id;
                    posInWork.bemerkungen.Add(result.Bemerkung);
                    LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                }
                else
                {
                    BemerkungWSO.ToUploadStack(AppModel.Instance, result.Bemerkung);
                    CheckAllSyncFromUpload(); //SyncSingleNotice();
                }

                await Task.Delay(1);
                overlay.IsVisible = false;
            }

            if (result?.BackTo == "inwork")
            {
                ShowRunningWorksView();
            }
            else
            {
                ShowMainPage();
            }
        }

        private async void ShowObjectValuesView()
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            btn_objectValuesNowTapped(null, null);

            ClearPageViews();

            ObjectValues_BuildingInfo.Children.Clear();
            //ObjectValues_BuildingInfo.Children.Add(Elements.GetBoxViewLine());
            ObjectValues_BuildingInfo.Children.Add(BuildingWSO.GetBuildingInfoElement(AppModel.Instance.LastBuilding, AppModel.Instance));
            //ObjectValues_BuildingInfo.Children.Add(Elements.GetBoxViewLine());

            ObjectValuesStack.Children.Clear();
            var vStack = ObjektDataWSO.GetObjektDataListView(AppModel.Instance, new Command<ObjektDataWSO>(TapObjektData), overlay);
            ObjectValuesStack.Children.Add(vStack);

            ObjectValuesStackChangedToday.Children.Clear();
            var vStackToday = ObjektDataWSO.GetObjektDataListView(AppModel.Instance, new Command<ObjektDataWSO>(TapObjektData), overlay, true);
            ObjectValuesStackChangedToday.Children.Add(vStackToday);

            AppModel.Instance.selectedObjectValue = null;

            ObjectValuesPage_Container.IsVisible = true;
            ObjectValuesPage_position_Container.IsVisible = true;

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void btn_objectValuesNowTapped(object sender, EventArgs e)
        {
            scroll_ObjectValuesStack.IsVisible = true;
            scroll_ObjectValuesStackChangedToday.IsVisible = false;
            btn_objectValuesNow.BackgroundColor = Color.FromArgb("#999999");
            btn_objectValuesToday.BackgroundColor = Color.FromArgb("#042d53");
        }
        public async void btn_objectValuesTodayTapped(object sender, EventArgs e)
        {
            scroll_ObjectValuesStack.IsVisible = false;
            scroll_ObjectValuesStackChangedToday.IsVisible = true;
            btn_objectValuesNow.BackgroundColor = Color.FromArgb("#042d53");
            btn_objectValuesToday.BackgroundColor = Color.FromArgb("#999999");
        }

        public async void TapObjektData(ObjektDataWSO od)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            AppModel.Instance.selectedObjectValue = od;
            ShowObjectValuesEditView();
        }
        private async void ShowObjectValuesEditView()
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            ClearPageViews();

            ObjectValues_BuildingInfo_edit.Children.Clear();
            ObjectValues_BuildingInfo_edit.Children.Add(Elements.GetBoxViewLine());
            ObjectValues_BuildingInfo_edit.Children.Add(BuildingWSO.GetBuildingInfoElement(AppModel.Instance.LastBuilding, AppModel.Instance));
            ObjectValues_BuildingInfo_edit.Children.Add(Elements.GetBoxViewLine());
            ObjectValues_BuildingInfo_edit.Children.Add(ObjektDataWSO.GetObjektValueInfoElement(AppModel.Instance.selectedObjectValue, AppModel.Instance, null));
            ObjectValues_BuildingInfo_edit.Children.Add(Elements.GetBoxViewLine());

            ObjectValues_Info_edit.Children.Clear();
            ObjectValues_Info_edit.Children.Add(ObjektDataWSO.EditObjektValueField(AppModel.Instance.selectedObjectValue, AppModel.Instance,
                new Command<ObjektDataWSO>(SaveObjektValue),
                new Command(SwitchObjectValueFlashlight),
                new Command(OpenCamObjectValuesView)));

            ObjectValuesPage_Container.IsVisible = true;
            ObjectValuesPage_Edit_Container.IsVisible = true;

            await Task.Delay(1);
            overlay.IsVisible = false;
        }

        private async void OpenCamObjectValuesView()
        {
            var sent = await ObjectValuesBildModalPage.ShowAsync(this);
            if (sent)
            {
               //CheckAllSyncFromUpload(); 
            }
        }

        private async void SwitchObjectValueFlashlight()
        {
            AppModel.Instance.Btn_FlashlightAloneTapped(null, null);
        }

        public async void SaveObjektValue(ObjektDataWSO newod)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            if (AppModel.Instance.isFlashLigthAloneON)
            {
                AppModel.Instance.Btn_FlashlightAloneTapped(null, null);
            }
            await Task.Delay(1);

            long datum = JavaScriptDateConverter.Convert(DateTime.Now, -2);
            newod.standGeaendertAm = "" + datum;
            newod.standdatum = "" + datum;
            newod.lastchange = "" + datum;
            AppModel.Instance.selectedObjectValue = newod;

            AppModel.Instance.LastBuilding.ArrayOfObjektdata.ForEach(od =>
            {
                if (od.id == newod.id)
                {
                    od.lastStand = Utils.formatDEStr3(decimal.Parse(od.stand, CultureInfo.GetCultureInfo("de-DE")));
                    od.stand = Utils.formatDEStr3(decimal.Parse(newod.firstStand, CultureInfo.GetCultureInfo("de-DE")));
                    od.standdatum = "" + datum;
                    od.standGeaendertAm = "" + datum;
                    od.lastchange = "" + datum;
                    od.ablesegrund = "" + newod.ablesegrund;
                }
            });
            BuildingWSO.Save(AppModel.Instance, AppModel.Instance.LastBuilding);

            newod.guid = Guid.NewGuid().ToString();
            newod.ticks = DateTime.Now.Ticks;
            newod.lastStand = Utils.formatDEStr3(decimal.Parse(newod.stand, CultureInfo.GetCultureInfo("de-DE")));
            newod.stand = Utils.formatDEStr3(decimal.Parse(newod.firstStand, CultureInfo.GetCultureInfo("de-DE")));
            ObjektDataWSO.ToUploadStack(AppModel.Instance, newod);
            //await Task.Delay(1);
            //CheckAllSyncFromUpload(); //SyncObjectValues();

            await Task.Delay(1);
            ShowObjectValuesView();
        }

        public void ClearPageViews()
        {
            NotScanPage_Container.IsVisible = false;
            _personTimesPageView?.SetVisible(false);
            NachbuchenPage_Container.IsVisible = false;
            StartPage_Container.IsVisible = false;
            //PN_Page_Container.IsVisible = false;
            _workerPageContainerView?.ContainerGrid.IsVisible = false;
            //BuildingScanPage_Container.IsVisible = false;
            //BuildingOutScanPage_Container.IsVisible = false;
            BuildingOrderPage_Container.IsVisible = false;
            RunningWorksPage_Container.IsVisible = false;
            btn_RunningWorksOverP_Name.IsVisible = false;
            ObjectValuesPage_Container.IsVisible = false;
            ObjectValuesPage_position_Container.IsVisible = false;
            ObjectValuesPage_Edit_Container.IsVisible = false;
            //MapPage_Container.IsVisible = false;
        }


        public void btn_SettingsBackTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }
        public async void btn_SettingsTapped(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            MainMenuTapped_Done(false);
            await SettingsPageView.ShowAsync(this);
            overlay.IsVisible = false;
        }


        public void btn_MapBackTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }



        /*********************/
        /* HAPUTMENU BUTTONS */
        /*********************/

        private double tabContentWidth = 0;

        private async void daypicker_SelectedIndexChanged(object o, int day)
        {
            //await tourScroller.ScrollToAsync(0, 0, false);
            frame_planConA_offenGrid.IsVisible = true;
            frame_planConA_erlGrid.IsVisible = false;
            frame_planConA_veroffenGrid.IsVisible = false;

            popupContainer_quest_daypicker.IsVisible = false;
            var xday = int.Parse(((Label)o).ClassId);
            Update_PlanTabs(xday);
        }

        async Task FadeIn(View v)
        {//frame_planConA_offenhead
            v.Opacity = 0;
            v.IsVisible = true;
            await v.FadeToAsync(1, 800, Easing.CubicOut);
        }

        async Task FadeOut(View v)
        {
            await v.FadeToAsync(0, 200, Easing.CubicIn);
            v.IsVisible = false;
        }

        private void Fill_DayPicker()
        {
            double w = screenWidthDp - 13;
            tabContentWidth = w; //28 ;

            var today = ((int)DateTime.Now.DayOfWeek);
            daypicker_items.Children.Clear();
            for (int i = 1; i <= 7; i++)
            {
                if (i == 7) { i = 0; }
                var lb_day = new Label
                {
                    Text = Utils.DaysInUtils[i] + (i == today ? " (Heute)" : ""),
                    Margin = new Thickness(0),
                    Padding = new Thickness(0, 7, 0, 7),
                    FontSize = 18,
                    TextColor = Color.FromArgb("#cccccc"),
                    HorizontalOptions = LayoutOptions.Fill,
                    ClassId = "" + i,
                };
                lb_day.GestureRecognizers.Clear();
                var t_lb = new TapGestureRecognizer();
                t_lb.Tapped -= (object o, TappedEventArgs ev) => { daypicker_SelectedIndexChanged(o, i); };
                t_lb.Tapped += (object o, TappedEventArgs ev) => { daypicker_SelectedIndexChanged(o, i); };
                lb_day.GestureRecognizers.Add(t_lb);
                daypicker_items.Children.Add(lb_day);
                var bv = new Border
                {
                    BackgroundColor = Colors.Gray,
                    HeightRequest = 2,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.Fill,
                    Margin = new Thickness(0)
                };
                if (i != 0)
                {
                    daypicker_items.Children.Add(bv);
                }
                if (i == 0) { i = 8; }
            }


            frame_planConA_offenbtn.GestureRecognizers.Clear();
            var t_frame_planConA_offentxt = new TapGestureRecognizer();
            t_frame_planConA_offentxt.Tapped += async (object o, TappedEventArgs ev) =>
            {
                frame_planConA_offenGrid.IsVisible = true;
                frame_planConA_erlGrid.IsVisible = false;
                frame_planConA_veroffenGrid.IsVisible = false;
                frame_planConA_erlhead.IsVisible = false;
                frame_planConA_veroffenhead.IsVisible = false;
                frame_planConA_offenhead.IsVisible = true;
            };
            frame_planConA_offenbtn.GestureRecognizers.Add(t_frame_planConA_offentxt);

            frame_planConA_erlbtn.GestureRecognizers.Clear();
            var t_frame_planConA_erltxt = new TapGestureRecognizer();
            t_frame_planConA_erltxt.Tapped += async (object o, TappedEventArgs ev) =>
            {
                frame_planConA_offenGrid.IsVisible = false;
                frame_planConA_erlGrid.IsVisible = true;
                frame_planConA_offenhead.IsVisible = false;
                frame_planConA_veroffenhead.IsVisible = false;
                frame_planConA_erlhead.IsVisible = true;
                frame_planConA_veroffenGrid.IsVisible = false;
            };
            frame_planConA_erlbtn.GestureRecognizers.Add(t_frame_planConA_erltxt);
            frame_planConA_veroffenbtn.GestureRecognizers.Clear();
            var t_frame_planConA_veroffentxt = new TapGestureRecognizer();
            t_frame_planConA_veroffentxt.Tapped += async (object o, TappedEventArgs ev) =>
            {
                frame_planConA_offenGrid.IsVisible = false;
                frame_planConA_erlGrid.IsVisible = false;
                frame_planConA_veroffenGrid.IsVisible = true;
                frame_planConA_offenhead.IsVisible = false;
                frame_planConA_erlhead.IsVisible = false;
                frame_planConA_veroffenhead.IsVisible = true;
            };
            frame_planConA_veroffenbtn.GestureRecognizers.Add(t_frame_planConA_veroffentxt);

            frame_planConB_offenbtn.GestureRecognizers.Clear();
            var t_frame_planConB_offentxt = new TapGestureRecognizer();
            t_frame_planConB_offentxt.Tapped += async (object o, TappedEventArgs ev) =>
            {
                tourScrollerB_containerA.IsVisible = true;
                tourScrollerB_containerB.IsVisible = false;
                frame_planConB_erlhead.IsVisible = false;
                frame_planConB_offenhead.IsVisible = true;
            };
            frame_planConB_offenbtn.GestureRecognizers.Add(t_frame_planConB_offentxt);
            frame_planConB_erlbtn.GestureRecognizers.Clear();
            var t_frame_planConB_erltxt = new TapGestureRecognizer();
            t_frame_planConB_erltxt.Tapped += async (object o, TappedEventArgs ev) =>
            {
                tourScrollerB_containerA.IsVisible = false;
                tourScrollerB_containerB.IsVisible = true;
                frame_planConB_offenhead.IsVisible = false;
                frame_planConB_erlhead.IsVisible = true;
            };
            frame_planConB_erlbtn.GestureRecognizers.Add(t_frame_planConB_erltxt);

            frame_planConC_offenbtn.GestureRecognizers.Clear();
            var t_frame_planConC_offentxt = new TapGestureRecognizer();
            t_frame_planConC_offentxt.Tapped -= async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = true; tourScrollerCbb.IsVisible = false; tourScrollerCbb2.IsVisible = false; };// tourScrollerCcc.IsVisible = false; };
            t_frame_planConC_offentxt.Tapped += async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = true; tourScrollerCbb.IsVisible = false; tourScrollerCbb2.IsVisible = false; };// tourScrollerCcc.IsVisible = false; };
            frame_planConC_offenbtn.GestureRecognizers.Add(t_frame_planConC_offentxt);
            frame_planConC_workbtn.GestureRecognizers.Clear();
            var t_frame_planConC_worktxt = new TapGestureRecognizer();
            t_frame_planConC_worktxt.Tapped -= async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = false; tourScrollerCbb.IsVisible = true; tourScrollerCbb2.IsVisible = false; };// tourScrollerCcc.IsVisible = false; };
            t_frame_planConC_worktxt.Tapped += async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = false; tourScrollerCbb.IsVisible = true; tourScrollerCbb2.IsVisible = false; };// tourScrollerCcc.IsVisible = false; };
            frame_planConC_workbtn.GestureRecognizers.Add(t_frame_planConC_worktxt);
            frame_planConC_workbtn2.GestureRecognizers.Clear();
            var t_frame_planConC_worktxt2 = new TapGestureRecognizer();
            t_frame_planConC_worktxt2.Tapped -= async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = false; tourScrollerCbb.IsVisible = false; tourScrollerCbb2.IsVisible = true; };// tourScrollerCcc.IsVisible = false; };
            t_frame_planConC_worktxt2.Tapped += async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = false; tourScrollerCbb.IsVisible = false; tourScrollerCbb2.IsVisible = true; };// tourScrollerCcc.IsVisible = false; };
            frame_planConC_workbtn2.GestureRecognizers.Add(t_frame_planConC_worktxt2);
            //frame_planConC_erlbtn.GestureRecognizers.Clear();
            //var t_frame_planConC_erltxt = new TapGestureRecognizer();
            //t_frame_planConC_erltxt.Tapped -= async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = false; tourScrollerCbb.IsVisible = false; tourScrollerCbb2.IsVisible = false; tourScrollerCcc.IsVisible = true; };
            //t_frame_planConC_erltxt.Tapped += async (object o, TappedEventArgs ev) => { tourScrollerCaa.IsVisible = false; tourScrollerCbb.IsVisible = false; tourScrollerCbb2.IsVisible = false; tourScrollerCcc.IsVisible = true; };
            //frame_planConC_erlbtn.GestureRecognizers.Add(t_frame_planConC_erltxt);

            Init_PlanTabs();
            //Update_PlanTabs(today);

        }

        public async void SetChecksCount()
        {
            if (AppModel.Instance.AppControll.showChecks)
            {
                if (AppModel.Instance.ChecksInfoResponse.checks != null && AppModel.Instance.ChecksInfoResponse.checks.Count > 0)
                {
                    var checks = AppModel.Instance.ChecksInfoResponse.checks.OrderBy(_ => _.naeststeFaelligkeitDate);

                    int offen = checks.Where(_ => _.lastStateOfCheck_a == "Offen").Count();
                    int faellig = checks.Where(_ => _.lastStateOfCheck_a != "Offen" && _.naeststeFaelligkeitDate < 8 && _.berechnunginterval > 0).Count();
                    int inRed = offen + faellig;
                    int inGreen = 0;

                    if (checkInfoLastView == 99)
                    {
                        inGreen = checks.Where(_ => (_.lastStateOfCheck_a != "Offen" && _.naeststeFaelligkeitDate >= 8) || (_.lastStateOfCheck_a != "Offen" && _.berechnunginterval == 0)).Count();
                    }

                    if (inRed > 0)
                    {
                        frame_plantabCe_badge_count.Text = "" + inRed;
                        frame_plantabCe_badge.IsVisible = true;
                    }
                    else
                    {
                        frame_plantabCe_badge.IsVisible = false;
                    }
                    if (inGreen > 0)
                    {
                        frame_plantabCe_badge_count_g.Text = "" + inGreen;
                        frame_plantabCe_badge_g.IsVisible = true;
                    }
                    else
                    {
                        frame_plantabCe_badge_g.IsVisible = false;
                    }
                }
                else
                {
                    frame_plantabCe_badge.IsVisible = false;
                    frame_plantabCe_badge_g.IsVisible = false;
                }
            }
            await Task.Delay(1);
        }


        public void OpenOtherPerson()
        {
            double w = screenWidthDp;
            double h = screenHeightDp;

            empListView.SelectedItem = null;
            popupContainer_quest_personpicker_inner.HeightRequest = h - 100;
            popupContainer_quest_personpicker_inner.WidthRequest = w - 40;
            popupContainer_quest_personpicker.IsVisible = true;

            var empList = AppModel.Instance.PlanResponse.persons;

            var groupedData =
                empList.OrderBy(e => e.name)
                    .GroupBy(e => e.name[0].ToString())
                    .Select(e => new ObservablePersonSmallWSOCollection<string, PersonSmallWSO>(e))
                    .ToList();

            empListView.ItemsSource = new ObservableCollection<ObservablePersonSmallWSOCollection<string, PersonSmallWSO>>(groupedData);

        }

        private void empListViewItem_Tapped(object sender, TappedEventArgs e)
        {
            if (sender is Grid grid && grid.BindingContext is PersonSmallWSO person)
            {
                AppModel.Instance.PlanResponse.selectedPerson = person;
                CloseOtherPerson();
                LoadOtherPersonPlanData(person);
            }
        }

        private void empListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection != null && e.CurrentSelection.Count > 0)
            {
                var p = (PersonSmallWSO)e.CurrentSelection[0];
                AppModel.Instance.PlanResponse.selectedPerson = p;
                CloseOtherPerson();
                LoadOtherPersonPlanData(p);
            }
        }
        public void CloseOtherPerson()
        {
            popupContainer_quest_personpicker.IsVisible = false;
        }


        public void OpenLeistungInfoDialog(LeistungWSO o)
        {
            popupContainer_infodialog_text.Text = o.notiz;
            popupContainer_infodialog.IsVisible = true;
        }
        public void OpenKategorieInfoDialog(KategorieWSO o)
        {
            popupContainer_infodialog_text.Text = o.notiz;
            popupContainer_infodialog.IsVisible = true;
        }

        public void OpenObjektInfoDialog()
        {
            popupContainer_infodialog_text.Text = AppModel.Instance.LastBuilding.notiz;
            popupContainer_infodialog.IsVisible = true;
        }
        public void OpenObjektInfoDialogB(string n)
        {
            popupContainer_infodialog_text.Text = n;
            popupContainer_infodialog.IsVisible = true;
        }
        public void OpenBuildingInfoDialog(BuildingWSO b)
        {
            popupContainer_infodialog_text.Text = b.notiz;
            popupContainer_infodialog.IsVisible = true;
        }
        public void CloseInfoDialog()
        {
            popupContainer_infodialog.IsVisible = false;
        }

        public async void LoadOtherPersonPlanData(PersonSmallWSO p)
        {
            SetAppControll();
            if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
            overlay.IsVisible = true;
            await Task.Delay(1);

            AppModel.Instance.PlanResponse.selectedPerson = p;
            if (p != null)
            {

                var result = await Task.Run(() => { return AppModel.Instance.Connections.GetPlanPersons(p.id, true); });
                if (result)
                {
                    frame_plantabA.Margin = new Thickness(0, -3, 2, 0);
                    frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
                    frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
                    frame_plantabC.Margin = new Thickness(0, 0, 2, 0);


                    //ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);
                    frame_planConA_img_reloadx.Source = GetMuellInOutXImageName(AppModel.Instance.AppSetModel.ViewOnlyMuell);
                    //frame_planConA_img_reload.Source = AppModel.Instance.imagesBase.DropLeftImage;
                    //frame_planConA_img_reload2.Source = AppModel.Instance.imagesBase.DropLeftImage;

                    frame_planConA_reload_text.Text = Services.LocalizationResourceManager.Instance["MainPage_MyPlan"];
                    frame_planConA_reload2_text.Text = Services.LocalizationResourceManager.Instance["MainPage_MyPlan"];
                    frame_planConA_reload_text.TextColor = Colors.Yellow;
                    frame_planConA_reload2_text.TextColor = Colors.Yellow;
                    frame_planConA_otherperson_name2.TextColor = Colors.Yellow;
                    frame_planConA_otherperson_name.TextColor = Colors.Yellow;
                    frame_planConA_otherperson_name.Text = p.name.Length > 9 ? p.name.Substring(0, 10) + "..." : p.name;
                    frame_planConA_otherperson_name2.Text = p.name.Length > 12 ? p.name.Substring(0, 13) + "..." : p.name;
                }
                else
                {
                    // Alert nicht Online oder es konnten keine Daten geladen werden
                }

                if (AppModel.Instance.PlanOthePersonResponse != null && AppModel.Instance.PlanOthePersonResponse.lastCall != null)
                {
                    ObjektPlanWeekMobil_Stack_ABC_text.TextColor = Color.FromArgb("#aaaaaa");
                    ObjektPlanWeekMobil_Stack_ABC_text.Text =
                        string.Format(Services.LocalizationResourceManager.Instance["MainPage_OtherPlanList_Format"], AppModel.Instance.PlanOthePersonResponse.lastCall.Value.ToString("dd.MM.yyyy - HH:mm"));
                }
                else
                {
                    ObjektPlanWeekMobil_Stack_ABC_text.TextColor = Colors.Yellow;
                    ObjektPlanWeekMobil_Stack_ABC_text.Text = Services.LocalizationResourceManager.Instance["MainPage_OtherPlanListNotLoaded_Message"];
                }
            }
            Update_PlanTabs((int)DateTime.Now.DayOfWeek);
        }
        public async void PlanTypeChange()
        {
            if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
            var PlanResp = AppModel.Instance.PlanResponse;
            if (AppModel.Instance.PlanResponse != null && AppModel.Instance.PlanResponse.selectedPerson != null)
            {
                PlanResp = AppModel.Instance.PlanOthePersonResponse;
            }
            if (AppModel.Instance.AppSetModel.ViewOnlyMuell == 2)
            {
                AppModel.Instance.AppSetModel.ViewOnlyMuell = 0;
            }
            else
            {
                AppModel.Instance.AppSetModel.ViewOnlyMuell++;
            }
            frame_planConA_img_reloadx.Source = GetMuellInOutXImageName(AppModel.Instance.AppSetModel.ViewOnlyMuell);

            //foreach (var o in frame_planListA.Children)
            //{
            //    var isMuell = !String.IsNullOrWhiteSpace(o.ClassId);
            //    o.IsVisible = AppModel.Instance.AppSetModel.ViewOnlyMuell == 0 
            //        || AppModel.Instance.AppSetModel.ViewOnlyMuell == 1 && !isMuell 
            //        || AppModel.Instance.AppSetModel.ViewOnlyMuell == 2 && isMuell;
            //} 

            // Children durchgehen und Sichtbarkeit setzen
            foreach (var child in frame_planListA.Children)
            {
                // Cast zu VisualElement (hat IsVisible und ClassId)
                if (child is VisualElement element)
                {
                    var isMuell = !string.IsNullOrWhiteSpace(element.ClassId);

                    // Sichtbarkeit basierend auf ViewOnlyMuell setzen
                    element.IsVisible = AppModel.Instance.AppSetModel.ViewOnlyMuell switch
                    {
                        0 => true,                    // Beides anzeigen
                        1 => !isMuell,                // Nur Plan (nicht Müll)
                        2 => isMuell,                 // Nur Müll
                        _ => true
                    };
                }
            }

            ////Update_PlanTabs((int)DateTime.Now.DayOfWeek);
            ////PlanResp.planweek.ForEach(p =>
            ////{
            ////    if (p.day > 0 && p.view != null)
            ////    {
            ////        p.view.IsVisible = AppModel.Instance.AppSetModel.ViewOnlyMuell == 0 || AppModel.Instance.AppSetModel.ViewOnlyMuell == 1 && p.muelltoid == 0 || AppModel.Instance.AppSetModel.ViewOnlyMuell == 2 && p.muelltoid > 0;
            ////    }
            ////});
        }

        public async void ReloadPlanData(int tab)
        {
            ClearPlanDataView();

            bool reloadOr = frame_planConA_reload_text.Text == Services.LocalizationResourceManager.Instance["MainPage_MyPlan"];
            if (reloadOr)
            {
                Update_PlanTabs((int)DateTime.Now.DayOfWeek);
            }
            else
            {
                Load_PlanTabs((int)DateTime.Now.DayOfWeek);
            }
        }
        public async void ClearPlanDataView()
        {
            if (AppModel.Instance.allPositionInWork == null)
            {
                btn_PlanTabATapped(null, null);
            }
            //if (tab == 0) { btn_PlanTabATapped(null, null); }
            //if (tab == 1) { btn_PlanTabBTapped(null, null); }

            if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
            frame_planConA_img_reloadx.Source = GetMuellInOutXImageName(AppModel.Instance.AppSetModel.ViewOnlyMuell);
            frame_planConA_reload_text.Text = Services.LocalizationResourceManager.Instance["MainPage_Reload"];
            frame_planConA_reload2_text.Text = Services.LocalizationResourceManager.Instance["MainPage_Reload"];
            frame_planConA_otherperson_name.Text = Services.LocalizationResourceManager.Instance["MainPage_Worker"];
            frame_planConA_otherperson_name2.Text = Services.LocalizationResourceManager.Instance["MainPage_Worker"];
            frame_planConA_reload_text.TextColor = Colors.White;
            frame_planConA_reload2_text.TextColor = Colors.White;
            frame_planConA_otherperson_name2.TextColor = Colors.White;
            frame_planConA_otherperson_name.TextColor = Colors.White;
            AppModel.Instance.PlanResponse.selectedPerson = null;

            frame_planListA.Children.Clear();
            frame_planListAb.Children.Clear();
            frame_planListAc.Children.Clear();
            frame_planListBoffen.Children.Clear();
            frame_planListBerl.Children.Clear();
            frame_planListCoffen.Children.Clear();
            frame_planListCwork.Children.Clear();
            //frame_planListCerl.Children.Clear();

            await Task.Delay(10);

        }
        /// <summary>
        /// Async Task version of Load_PlanTabs to properly handle async/await chain
        /// </summary>
        public async Task Load_PlanTabsAsync(int today)
        {
            try
            {
                SetAppControll();
                if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
                overlay.IsVisible = true;
                await Task.Delay(1);

                var result = await Task.Run(() => { return AppModel.Instance.Connections.GetPlanPersons(AppModel.Instance.Person.id); });
                if (result)
                {
                    if (AppModel.Instance.PlanResponse.lastCall != null)
                    {
                        ObjektPlanWeekMobil_Stack_ABC_text.TextColor = Color.FromArgb("#aaaaaa");
                        ObjektPlanWeekMobil_Stack_ABC_text.Text =
                            string.Format(Services.LocalizationResourceManager.Instance["MainPage_MyPlanList_Format"], AppModel.Instance.PlanResponse.lastCall.Value.ToString("dd.MM.yyyy - HH:mm"));
                    }
                    else
                    {
                        ObjektPlanWeekMobil_Stack_ABC_text.TextColor = Colors.Yellow;
                        ObjektPlanWeekMobil_Stack_ABC_text.Text = Services.LocalizationResourceManager.Instance["MainPage_MyPlanListNotLoadedYet_Message"];
                    }
                    //ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);
                    buildFilterFromPlanKategories();
                }
                else
                {
                    var resp = ObjektPlanWeekMobile.Load(AppModel.Instance);
                    if (resp == null)
                    {
                        AppModel.Instance.PlanResponse = new PlanResponse();
                    }
                    else
                    {
                        AppModel.Instance.PlanResponse = resp;
                    }
                    ObjektPlanWeekMobil_Stack_ABC_text.TextColor = Colors.Yellow;
                    if (AppModel.Instance.PlanResponse.lastCall != null)
                    {
                        ObjektPlanWeekMobil_Stack_ABC_text.Text = string.Format(Services.LocalizationResourceManager.Instance["MainPage_MyPlanListFromCache_Format"], AppModel.Instance.PlanResponse.lastCall.Value.ToString("dd.MM. - HH:mm"));
                    }
                    else
                    {
                        ObjektPlanWeekMobil_Stack_ABC_text.Text = Services.LocalizationResourceManager.Instance["MainPage_MyPlanListNoData_Message"];
                    }
                    buildFilterFromPlanKategories();
                }
                Update_PlanTabs(today);
                var dt = String.IsNullOrEmpty(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) ?
                    DateTime.Now.AddDays(-2) : new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
                box_buildingInformation.Children.Clear();
                box_buildingInformation.Children.Add(BuildingWSO.GetBuildingInformation(AppModel.Instance, dt));
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"Method => MainPage-Load_PlanTabsAsync(catch): {ex.Message} | StackTrace: {ex.StackTrace}");
                throw; // Re-throw to be caught by caller
            }
        }

        public async void Load_PlanTabs(int today)
        {
            // Keep the old async void method for backward compatibility, but call the async Task version
            try
            {
                await Load_PlanTabsAsync(today);
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"Method => MainPage-Load_PlanTabs wrapper(catch): {ex.Message}");
            }
        }

        private void buildFilterFromPlanKategories()
        {
            AppModel.Instance.Plan_ObjekteThisWeek = new List<Int32>();
            AppModel.Instance.Plan_KatThisWeek = new List<Int32>();
            if (AppModel.Instance.AppControll.filterKategories && !AppModel.Instance.AppControll.ignoreKategorieFilterByPerson
                && AppModel.Instance.PlanResponse.planweek != null && AppModel.Instance.PlanResponse.planweek.days != null)
            {
                AppModel.Instance.PlanResponse.planweek.days.ForEach(day =>
                {
                    day.ForEach(item =>
                    {
                        item.more.ForEach(itemM =>
                        {
                            AppModel.Instance.Plan_KatThisWeek.Add(itemM.katid);
                            AppModel.Instance.Plan_ObjekteThisWeek.Add(itemM.objektid);
                        });
                    });
                });
                AppModel.Instance.Plan_KatThisWeek = AppModel.Instance.Plan_KatThisWeek.Distinct().ToList();
                AppModel.Instance.Plan_ObjekteThisWeek = AppModel.Instance.Plan_ObjekteThisWeek.Distinct().ToList();
            }
        }

        public void Init_PlanTabs()
        {
            //var w = screenWidthDp;
            frame_planConA_veroffen.Text = "";//Badge Counter
            frame_planConA_veroffentxt.Text = Services.LocalizationResourceManager.Instance["MainPage_PastOpen_Text"];
            frame_planConA_veroffen_count_con.IsVisible = false;
            frame_planConA_erl.Text = "";//Badge Counter
            frame_planConA_erltxt.Text = Services.LocalizationResourceManager.Instance["MainPage_TodayDone_Text"];
            frame_planConA_erl_count_con.IsVisible = false;
            frame_planConA_offen.Text = ""; //Badge Counter
            frame_planConA_typeoffen.Text = "";
            frame_planConA_offentxt.Text = Services.LocalizationResourceManager.Instance["MainPage_Open_Text"];
            frame_planConA_offen_count_con.IsVisible = false;
            frame_planConA_offen_typecount_con.IsVisible = false;

            frame_planConB_offen.Text = "";//Badge Counter
            frame_planConB_offentxt.Text = Services.LocalizationResourceManager.Instance["MainPage_OnDemand_Text"];
            frame_planConB_offen_count_con.IsVisible = false;
            frame_planConB_erl.Text = "";//Badge Counter
            frame_planConB_erltxt.Text = Services.LocalizationResourceManager.Instance["MainPage_TodayDone2_Text"];
            frame_planConB_erl_count_con.IsVisible = false;


            frame_planConC_offen.Text = "";//Badge Counter
            frame_planConC_offentxt.Text = Services.LocalizationResourceManager.Instance["MainPage_Open2_Text"];
            frame_planConC_offen_count_con.IsVisible = false;
            //frame_planConC_erl.Text = "";//Badge Counter
            //frame_planConC_erltxt.Text = "Erledigte";
            //frame_planConC_erl_count_con.IsVisible = false;
            frame_planConC_work.Text = "";//Badge Counter
            frame_planConC_worktxt.Text = Services.LocalizationResourceManager.Instance["MainPage_InProgress_Text"];
            frame_planConC_work_count_con.IsVisible = false;
            frame_planConC_work2.Text = "";//Badge Counter
            frame_planConC_worktxt2.Text = Services.LocalizationResourceManager.Instance["MainPage_Paused_Text"];
            frame_planConC_work_count_con2.IsVisible = false;


            //await Task.Delay(1);
            //frame_planListAb.WidthRequest = w;
            //frame_planListAc.WidthRequest = w;
            //frame_planListA.WidthRequest = w;

            //frame_planListBoffen.WidthRequest = w;
            //frame_planListBerl.WidthRequest = w;
            frame_planListBoffen.IsVisible = false;
            frame_planListBerl.IsVisible = false;

            //frame_planListCeoffen.WidthRequest = w;
            //frame_planListCefaellig.WidthRequest = w;
            //frame_planListCeerl.WidthRequest = w;

            //frame_planListCoffen.WidthRequest = w;
            //frame_planListCwork.WidthRequest = w;
            ////frame_planListCerl.WidthRequest = w;
        }

        public async void Update_PlanTabs(int xday)
        {
            try
            {
                overlay.IsVisible = true;
                await Task.Delay(1);
                var today = (int)DateTime.Now.DayOfWeek;
                var isToday = xday == today;
                frame_planConA_daytext.Text = Utils.DaysInUtils[xday];// + (isToday ? " (Heute)":"");

                var PlanResp = AppModel.Instance.PlanResponse;
                if (AppModel.Instance.PlanResponse.selectedPerson != null)
                {
                    PlanResp = AppModel.Instance.PlanOthePersonResponse;
                }

                //Init_PlanTabs();

                frame_planListA.Children.Clear();
                frame_planListAb.Children.Clear();
                frame_planListAc.Children.Clear();
                frame_planListBoffen.Children.Clear();
                frame_planListBerl.Children.Clear();
                frame_planListCoffen.Children.Clear();
                frame_planListCwork.Children.Clear();
                //frame_planListCerl.Children.Clear();

                await Task.Delay(1);

                if (PlanResp.success)
                {

                    if (PlanResp.planweek != null)
                    {
                        // gib alle Plans die von Heute oder vorher die nch nicht bearbeitet wurden von diesem Objekt zurück incl. Kategorie(NachBedarf)
                        List<PlanPersonMobile> plansReady = PlanResp.planweek.days[xday].FindAll(p => p.haswork == 1 && p.day > -1).OrderBy(o => o.sort).ToList();
                        List<PlanPersonMobile> plansToday = PlanResp.planweek.days[xday].FindAll(p => p.haswork == 0 && p.day > -1).OrderBy(o => o.sort).ToList();
                        List<PlanPersonMobile> plansLast = new List<PlanPersonMobile>();
                        PlanResp.planweek.days.ForEach(d =>
                        {
                            d.ForEach(item =>
                            {

                                if (item.haswork == 0 && item.day < today && today > 0 && item.day > 0)
                                {
                                    plansLast.Add(item);
                                }
                                //if (item.haswork == 0 && today == 0 && item.day >= 0)
                                //{
                                //    plansLast.Add(item);
                                //}
                            });
                        });


                        frame_planConA_veroffen.Text = plansLast.Count + "";
                        frame_planConA_veroffentxt.Text = Services.LocalizationResourceManager.Instance["MainPage_PastOpen_Text"];

                        frame_planConA_erl.Text = plansReady.Count + "";
                        frame_planConA_erltxt.Text = Services.LocalizationResourceManager.Instance["MainPage_TodayDone_Text"];

                        frame_planConA_offen.Text = plansToday.Count + "";
                        frame_planConA_typeoffen.Text = plansToday.Count + "";


                        if (isToday)
                        {
                            frame_planConA_offentxt.Text = Services.LocalizationResourceManager.Instance["MainPage_TodayOpen_Text"];
                        }
                        else
                        {
                            frame_planConA_offentxt.Text = Utils.DaysInUtils[xday] + "\r\nOffen";
                        }

                        frame_planConA_offen_count_con.IsVisible = plansToday.Count > 0;
                        frame_planConA_offen_typecount_con.IsVisible = plansToday.Count > 0;

                        frame_planListA.IsVisible = false;
                        frame_planListA.Children.Clear();
                        plansToday = [.. plansToday.Distinct()];
                        plansToday.ForEach(p =>
                        {
                            var objekt = AppModel.Instance.AllBuildings.Find(ob => ob.id == p.objektid);
                            var stack = ObjektPlanWeekMobile.GetPlanedTodayList(p, new Command<IntBoolParam>(SelectedObjektAufterNotScan));
                            var containerA = new VerticalStackLayout
                            {
                                Padding = new Thickness(0),
                                Margin = new Thickness(0),
                                Spacing = 0,
                                HorizontalOptions = LayoutOptions.Fill,
                                Children = { stack },
                                ClassId = p.muelltoid > 0 ? "Muell" : "",
                                IsVisible = AppModel.Instance.AppSetModel.ViewOnlyMuell == 0 || AppModel.Instance.AppSetModel.ViewOnlyMuell == 1 && p.muelltoid == 0 || AppModel.Instance.AppSetModel.ViewOnlyMuell == 2 && p.muelltoid > 0
                            };
                            var containerB = new VerticalStackLayout
                            {
                                Padding = new Thickness(0),
                                Margin = new Thickness(0),
                                Spacing = 0,
                                HorizontalOptions = LayoutOptions.Fill,
                                IsVisible = false
                            };
                            containerA.Children.Add(containerB);
                            var o = new List<Object>(){
                                    containerB,
                                    AppModel.Instance,
                                    objekt,
                                    overlay,
                                    p
                                    };
                            stack.GestureRecognizers.Clear();
                            // p.view = containerA;
                            if (p.muelltoid > 0 && objekt != null)
                            {
                                stack.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<Object>(OpenDirektbuchenAusPlanliste), CommandParameter = o });
                            }
                            else
                            {
                                stack.GestureRecognizers.Add(new TapGestureRecognizer()
                                {
                                    Command = new Command<Object>(BuildingWSO.ShowOrderContainer),
                                    CommandParameter = o
                                });
                            }

                            frame_planListA.Children.Add(containerA);

                            //frame_planListA.Children.Add(ObjektPlanWeekMobile.GetPlanedTodayList(p));
                        });
                        frame_planListA.IsVisible = true;

                        frame_planConA_erl_count_con.IsVisible = plansReady.Count > 0;
                        plansReady.ForEach(p =>
                        {
                            VerticalStackLayout containerReady = new VerticalStackLayout();
                            try
                            {
                                containerReady = ObjektPlanWeekMobile.GetPlanedReadyTodayList(p);
                            }
                            catch (Exception ex)
                            {
                                containerReady.Children.Add(new Label() { Text = Services.LocalizationResourceManager.Instance["MainPage_LoadCompletedServiceError_Message"], TextColor = Colors.Red });
                                AppModel.Logger.Warn("ERROR: Fehler beim Laden der erledigten Leistung: " + (p == null ? "(p = null) :: " : " ")
                                        + ex.Message + "-- - " + ex.StackTrace != null ? ex.StackTrace : "");
                            }
                            //containerReady.IsVisible = true;
                            //p.view = containerReady;
                            frame_planListAb.Children.Add(containerReady);
                        });


                        frame_planConA_veroffen_count_con.IsVisible = plansLast.Count > 0;

                        frame_plantabA_badge_count.Text = (plansLast.Count + plansToday.Count) + "";
                        frame_plantabA_badge.IsVisible = plansLast.Count + plansToday.Count > 0;

                        int ii = 1;
                        for (int i = 1; i <= 7; i++)
                        {
                            if (ii == 7) { ii = 0; }
                            var pl = plansLast.Where(p => p.day == ii).OrderBy(p => p.sort).ToList();
                            if (pl.Count > 0 && xday != ii)
                            {
                                var stdayI = new StackLayout()
                                {
                                    Padding = new Thickness(5),
                                    Margin = new Thickness(0),
                                    Spacing = 0,
                                    Orientation = StackOrientation.Horizontal,
                                    HorizontalOptions = LayoutOptions.Fill,
                                    BackgroundColor = Colors.Transparent,
                                    Children = {
                                    new Label() {
                                        Text = Utils.DaysInUtils[ii] + (ii == today ? " (Heute)" : ""),
                                        TextColor = Color.FromArgb("#ffcc00"),
                                        Margin = new Thickness(3, 0, 5, 1),
                                        FontSize = 18,
                                        HorizontalOptions = LayoutOptions.Start,
                                        LineBreakMode = LineBreakMode.WordWrap,
                                    }
                                }
                                };
                                frame_planListAc.Children.Add(stdayI);
                                pl.ForEach(p =>
                                {
                                    var build = AppModel.Instance.AllBuildings.Find(ob => ob.id == p.objektid);
                                    var stack = ObjektPlanWeekMobile.GetPlanedTodayList(p, new Command<IntBoolParam>(SelectedObjektAufterNotScan));
                                    var containerA = new VerticalStackLayout
                                    {
                                        Padding = new Thickness(0),
                                        Margin = new Thickness(0),
                                        Spacing = 0,
                                        HorizontalOptions = LayoutOptions.Fill,
                                        Children = { stack },
                                        IsVisible = true
                                    };
                                    var containerB = new VerticalStackLayout
                                    {
                                        Padding = new Thickness(0),
                                        Margin = new Thickness(0),
                                        Spacing = 0,
                                        HorizontalOptions = LayoutOptions.Fill,
                                        IsVisible = false
                                    };
                                    containerA.Children.Add(containerB);
                                    var o = new List<Object>(){
                                    containerB,
                                    AppModel.Instance,
                                    build,
                                    overlay,
                                    p
                                    };
                                    stack.GestureRecognizers.Clear();

                                    if (p.muelltoid > 0 && build != null)
                                    {
                                        stack.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<Object>(OpenDirektbuchenAusPlanliste), CommandParameter = o });
                                    }
                                    else
                                    {
                                        stack.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<Object>(BuildingWSO.ShowOrderContainer), CommandParameter = o });
                                    }
                                    frame_planListAc.Children.Add(containerA);
                                });
                            }
                            ii++;
                        }

                        // Kategorien (Nach Bedarf)

                        List<List<PlanPersonMobile>> lk = new List<List<PlanPersonMobile>>();
                        List<List<PlanPersonMobile>> lkWinter = new List<List<PlanPersonMobile>>();
                        List<PlanPersonMobile> lkall = PlanResp.planweek.days[7].Where(lkw => lkw.winterservice == 0).ToList();
                        List<PlanPersonMobile> lkallWinter = PlanResp.planweek.days[7].Where(lkw => lkw.winterservice == 1).ToList();
                        Dictionary<string, string> kats = new Dictionary<string, string>();
                        Dictionary<string, string> katsWinter = new Dictionary<string, string>();
                        lkall.ForEach(k =>
                        {
                            if (!kats.ContainsKey(k.katname)) kats.Add(k.katname, k.katname);
                        });
                        lkallWinter.ForEach(k =>
                        {
                            if (!katsWinter.ContainsKey(k.katname)) katsWinter.Add(k.katname, k.katname);
                        });
                        kats.OrderBy(kn => kn.Value).ToList().ForEach(ka =>
                        {
                            List<PlanPersonMobile> lka = new List<PlanPersonMobile>();
                            lkall.ForEach(k =>
                            {
                                if (ka.Value == k.katname) { lka.Add(k); }
                            });
                            lk.Add(lka);
                        });
                        katsWinter.OrderBy(kn => kn.Value).ToList().ForEach(ka =>
                        {
                            List<PlanPersonMobile> lka = new List<PlanPersonMobile>();
                            lkallWinter.ForEach(k =>
                            {
                                if (ka.Value == k.katname) { lka.Add(k); }
                            });
                            lkWinter.Add(lka);
                        });


                        int kza = 0;
                        lkWinter.ForEach(li =>
                        {
                            int zx = 0;
                            li.ForEach(p =>
                            {
                                zx++;
                                bool heute = false;
                                if (!String.IsNullOrWhiteSpace(p.lastwork))
                                {
                                    heute = Utils.StringDateToDateTime(p.lastwork).ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd");
                                }
                                if (!heute)
                                {
                                    zx++;
                                }
                            });
                            bool showKat = zx != li.Count;
                            var stdayB = new StackLayout()
                            {
                                Padding = new Thickness(5),
                                Margin = new Thickness(0),
                                Spacing = 0,
                                Orientation = StackOrientation.Horizontal,
                                HorizontalOptions = LayoutOptions.Fill,
                                BackgroundColor = Colors.Transparent,
                                Children = {
                                new Image
                                {
                                    Margin = new Thickness(0,0,0,0),
                                    HeightRequest = 22,
                                    WidthRequest = 22,
                                    Source = "win_26_img.png",
                                    HorizontalOptions = LayoutOptions.Start,
                                    VerticalOptions = LayoutOptions.End,
                                },
                                new Label()
                                {
                                    Text = lkWinter[kza][0].katname,
                                    TextColor = Color.FromArgb("#ffcc00"),
                                    Margin = new Thickness(4, 10, 5, 1),
                                    FontSize = 18,
                                    HorizontalOptions = LayoutOptions.Start,
                                    VerticalOptions = LayoutOptions.Center,
                                    LineBreakMode = LineBreakMode.WordWrap,
                                }
                                }
                            };
                            if (showKat)
                            {
                                frame_planListBoffen.Children.Add(stdayB);
                            }
                            int z = 0;
                            li.ForEach(p =>
                            {
                                z++;
                                bool heute = false;
                                if (!String.IsNullOrWhiteSpace(p.lastwork))
                                {
                                    var last = Utils.StringDateToDateTime(p.lastwork);
                                    heute = last.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd");
                                }
                                var build = AppModel.Instance.AllBuildings.Find(ob => ob.id == p.objektid);
                                var o = new List<Object>(){
                                    AppModel.Instance,
                                    build,
                                    overlay,
                                    p
                                    };
                                var stack = ObjektPlanWeekMobile.GetPlanedOptListWinter(p, o, heute);
                                stack.GestureRecognizers.Clear();
                                stack.GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command<Object>(OpenDirektbuchenWinterAusPlanliste), CommandParameter = o });
                                if (!heute)
                                {
                                    frame_planListBoffen.Children.Add(stack);
                                }
                                else
                                {
                                    frame_planListBerl.Children.Add(stack);
                                }
                            });
                            kza++;
                        });



                        int kz = 0;
                        lk.ForEach(li =>
                        {
                            var stdayB = new StackLayout()
                            {
                                Padding = new Thickness(5),
                                Margin = new Thickness(0),
                                Spacing = 0,
                                Orientation = StackOrientation.Horizontal,
                                HorizontalOptions = LayoutOptions.Fill,
                                BackgroundColor = Colors.Transparent,
                                Children = {
                                new Label()
                                {
                                    Text = lk[kz][0].katname,
                                    TextColor = Color.FromArgb("#ffcc00"),
                                    Margin = new Thickness(5, 10, 5, 1),
                                    FontSize = 18,
                                    HorizontalOptions = LayoutOptions.Start,
                                    LineBreakMode = LineBreakMode.WordWrap,
                                }
                                }
                            };

                            frame_planListBoffen.Children.Add(stdayB);

                            int z = 0;
                            li.ForEach(p =>
                            {
                                z++;
                                if (String.IsNullOrWhiteSpace(p.lastwork))
                                {
                                    //var build = AppModel.Instance.AllBuildings.Find(ob => ob.id == p.objektid);
                                    var stack = ObjektPlanWeekMobile.GetPlanedOptList(p, false);
                                    var containerA = new StackLayout
                                    {
                                        Padding = new Thickness(0),
                                        Margin = new Thickness(0),
                                        Spacing = 0,
                                        Orientation = StackOrientation.Vertical,
                                        HorizontalOptions = LayoutOptions.Fill,
                                        Children = { stack },
                                        IsVisible = true
                                    };
                                    var containerB = new StackLayout
                                    {
                                        Padding = new Thickness(0),
                                        Margin = new Thickness(0),
                                        Spacing = 0,
                                        Orientation = StackOrientation.Vertical,
                                        HorizontalOptions = LayoutOptions.Fill,
                                        IsVisible = false
                                    };
                                    containerA.Children.Add(containerB);
                                    frame_planListBoffen.Children.Add(containerA);
                                }
                                else
                                {
                                    var last = Utils.StringDateToDateTime(p.lastwork);
                                    var heute = last.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd");
                                    if (!heute) { frame_planListBoffen.Children.Add(ObjektPlanWeekMobile.GetPlanedOptList(p, false)); }
                                }
                            });
                            li.ForEach(p =>
                            {
                                if (!String.IsNullOrWhiteSpace(p.lastwork))
                                {
                                    var last = Utils.StringDateToDateTime(p.lastwork);
                                    var heute = last.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd");
                                    if (heute) { frame_planListBoffen.Children.Add(ObjektPlanWeekMobile.GetPlanedOptList(p, true)); }
                                }
                            });
                            kz++;
                        });


                        frame_planListBoffen.IsVisible = true;
                        frame_planListBerl.IsVisible = true;
                        frame_planConB_offen.Text = frame_planListBoffen.Children.Count.ToString();
                        frame_planConB_offen_count_con.IsVisible = frame_planListBoffen.Children.Count > 0;
                        frame_planConB_erl.Text = frame_planListBerl.Children.Count.ToString();
                        frame_planConB_erl_count_con.IsVisible = frame_planListBerl.Children.Count > 0;

                    }


                }

                overlay.IsVisible = false;

            }
            catch (Exception ex)
            {
                overlay.IsVisible = false;
                AppModel.Logger.Warn("ERROR: (MainPage.cs(Update_PlanTabs)) - " + ex.Message + " --- " + ex.StackTrace != null ? ex.StackTrace : "");
            }
        }



        private PlanPersonMobile selectedDirektbuchenWinterObj = null;
        private List<AuftragWSO> selectedDirektbuchenWinterObjAuftraege = null;

        //Winterdienste OpenDialog
        public List<BemerkungWSO> winterBemerkungen = new List<BemerkungWSO>();
        public List<IntBemerkungWSOPair> _SelectedBemerkungForNoticeList_DirektPos = new List<IntBemerkungWSOPair>();
        public async void OpenDirektbuchenWinterAusPlanliste(Object value)
        {
            _SelectedBemerkungForNoticeList_DirektPos = new List<IntBemerkungWSOPair>();
            winterBemerkungen = new List<BemerkungWSO>();
            btn_quest_direktbuchen_cancel.IsVisible = false;
            btn_quest_direktbuchenwinter_cancel.IsVisible = true;
            //var AppModel.Instance = ((value as List<Object>)[0] as AppModel);
            //var list = ((value as List<Object>)[1] as BuildingWSO).ArrayOfAuftrag;
            var p = ((value as List<Object>)[3] as PlanPersonMobile);
            var obj = ((value as List<Object>)[1] as BuildingWSO);
            List<AuftragWSO> list = new List<AuftragWSO>();
            if (obj != null && obj.ArrayOfAuftrag != null && p != null)
            {
                list = obj.ArrayOfAuftrag.FindAll(_ => _.id == p.auftragid);
                //list = obj.ArrayOfAuftrag != null ? obj.ArrayOfAuftrag : new List<AuftragWSO>();
            }
            selectedDirektbuchenWinterObj = p;
            selectedDirektbuchenWinterObjAuftraege = list;
            //try
            //{
            //    var overlay = ((value as List<Object>)[2] as AbsoluteLayout);
            //    if (overlay != null)
            //    {
            //        overlay.IsVisible = true;
            //        await Task.Delay(1);
            //    }
            //}
            //catch (Exception){}

            double w = screenWidthDp;
            double h = screenHeightDp;
            popupContainer_quest_direktbuchen.IsVisible = true;
            popupContainer_quest_direktbuchen_st.WidthRequest = w - 20;
            popupContainer_quest_direktbuchen_st.HeightRequest = h - 120;

            btn_quest_direktbuchen_pos.Children.Clear();

            bool buildListToShow = false;

            list.ForEach(order =>
            {
                order.kategorien.ForEach(k =>
                {
                    k.leistungen.ForEach(l =>
                    {
                        if (k.winterservice > 0)
                        {
                            _SelectedBemerkungForNoticeList_DirektPos.Add(new IntBemerkungWSOPair { id = l.id, lei = l, count = 0 });
                        }
                    });
                });
                bool isWinterKat = false;
                order.kategorien.ForEach(k =>
                {
                    if (k.winterservice > 0 && !isWinterKat)
                    {
                        isWinterKat = true;
                    }
                });
                if (isWinterKat)
                {
                    btn_quest_direktbuchen_pos.Children.Add(
                        ObjektPlanWeekMobile.GetOptWinterCheckItemHeadItem(
                            value, order, btn_quest_direktbuchenwinter, btn_quest_direktbuchen_i,
                            new Command<LeistungWSO>(TapNoticeFromPosInWorkDirektPos),
                            _SelectedBemerkungForNoticeList_DirektPos
                            )
                        );
                    buildListToShow = true;
                }
            });
            if (!buildListToShow)
            {
                btn_quest_direktbuchenwinter.IsVisible = false;
                btn_quest_direktbuchen_i.IsVisible = false;
            }
            
            await Task.Delay(1);
            overlay.IsVisible = false;
            
        }
        public void CloseDirektbuchenWinterAusPlanliste()
        {
            if (selectedDirektbuchenWinterObjAuftraege != null && selectedDirektbuchenWinterObjAuftraege.Count > 0)
            {
                selectedDirektbuchenWinterObjAuftraege.ForEach(order =>
                {
                    order.kategorien.ForEach(k =>
                    {
                        k.leistungen.ForEach(l => { l.selected = false; });
                    });
                });
            }
            _SelectedBemerkungForNoticeList_DirektPos = null;
            selectedDirektbuchenWinterObj = null;
            selectedDirektbuchenWinterObjAuftraege = null;
            popupContainer_quest_direktbuchen.IsVisible = false;
            btn_quest_direktbuchen.IsVisible = false;
            btn_quest_direktbuchen_cancel.IsVisible = false;
            btn_quest_direktbuchenwinter.IsVisible = false;
            btn_quest_direktbuchenwinter_cancel.IsVisible = false;
        }
        public async void SaveDirektbuchenWinterAusPlanliste()
        {
            if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
            overlay.IsVisible = true;
            await Task.Delay(1);
            //bool ok = true;

            List<LeistungWSO> leisAtWork = new List<LeistungWSO>();
            if (selectedDirektbuchenWinterObjAuftraege != null && selectedDirektbuchenWinterObjAuftraege.Count > 0)
            {
                selectedDirektbuchenWinterObjAuftraege.ForEach(order =>
                {
                    order.kategorien.ForEach(k =>
                    {
                        k.leistungen.ForEach(l =>
                        {
                            if (l.selected)
                            {
                                leisAtWork.Add(l);
                            }
                            l.selected = false;
                        });
                    });
                });
            }

            SaveDirektbuchenWinterAusPlanlisteNow(leisAtWork);

            var lastworker = AppModel.Instance.Person.name + " " + (AppModel.Instance.Person.vorname.Length > 1 ? (AppModel.Instance.Person.vorname.Substring(0, 1) + ".") : AppModel.Instance.Person.vorname);
            selectedDirektbuchenWinterObj.haswork = 1;
            selectedDirektbuchenWinterObj.lastwork = DateTime.Now.ToString("dd.MM.yyyy - HH:mm");
            selectedDirektbuchenWinterObj.lastworker = lastworker;
            AppModel.Instance.PlanResponse.planweek.days = CleanPlanweekList(AppModel.Instance.PlanResponse.planweek.days);
            ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);

            if (AppModel.Instance.PlanResponse.selectedPerson != null)
            {
                ReloadPlanData(0);
            }
            else
            {
                var today = (int)DateTime.Now.DayOfWeek;
                Update_PlanTabs(today);
            }

            await Task.Delay(1);
            overlay.IsVisible = false;

            CloseDirektbuchenWinterAusPlanliste();
            await Task.Delay(1);
            CheckAllSyncFromUpload(); //SyncPosition();
        }
        private long addTicksWinter = 0;
        public async void SaveDirektbuchenWinterAusPlanlisteNow(List<LeistungWSO> leis)
        {
            if (leis == null || leis.Count == 0) { return; }
            var geo = AppModel.Instance.LocationStr;
            string geoMessage = "";
            if (geo != null && geo.Length > 0)
            {
                geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                geo = geoMessage == "GPS OK" ? geo : null;
            }
            else
            {
                geo = null;
                geoMessage = "geo = null";
            }
            //AppModel.Logger.Info("Info: --------------- STARTE ARBEITEN => DirektbuchenAusPlanlisteNow");
            //AppModel.Logger.Info("Info: Verwendete GPS (" + geoMessage + " - " + AppModel.Instance.LocationStr + ")");

            var latin = geo != null ? geo.Split(';')[0] : "";
            var lonin = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";


            long maxEndMin = 0;
            List<LeistungInWorkWSO> leisInWork = new List<LeistungInWorkWSO>();
            leis.ForEach(liw =>
            {
                maxEndMin = Math.Max(maxEndMin, ((liw.dstd * 60) + liw.dmin));
                liw.leiInWork.ppm = selectedDirektbuchenWinterObj;//PPM
                liw.leiInWork.winterservice = 1;
                if (_SelectedBemerkungForNoticeList_DirektPos != null)
                {
                    foreach (var item in _SelectedBemerkungForNoticeList_DirektPos)
                    {
                        if (item.id == liw.id && item.bem != null)
                        {
                            if (liw.leiInWork.bemerkungen == null) { liw.leiInWork.bemerkungen = new List<BemerkungWSO>(); }
                            liw.leiInWork.bemerkungen.Add(item.bem);
                        }
                    }
                }
                leisInWork.Add(liw.leiInWork);
            });
            var start = DateTime.Now.AddTicks(addTicksWinter);
            var end = start.AddMinutes(maxEndMin);

            AppModel.Instance.allPositionDirectWork = new LeistungPackWSO
            {
                latin = latin,
                lonin = lonin,
                messagein = geoMessage,
                latout = "",
                lonout = "",
                messageout = "",
                preview = false,
                status = 2,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                startticks = start.Ticks,
                endticks = end.Ticks,
                personid = AppModel.Instance.Person.id,
                diffObjekt = 2,// Direktbuchung
                leistungen = leisInWork,
                winterservice = 1,
            };
            AppModel.Instance.allPositionDirectWork.endticks = AppModel.Instance.allPositionDirectWork.startticks;
            addTicksWinter++;

            var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(AppModel.Instance.allPositionDirectWork.startticks), -2);
            var building = BuildingWSO.LoadBuilding(AppModel.Instance, leis[0].objektid);
            building.ArrayOfAuftrag.ForEach(o =>
            {
                o.kategorien.ForEach(c =>
                {
                    c.leistungen.ForEach(le =>
                    {
                        var foundPos = AppModel.Instance.allPositionDirectWork.leistungen.Find(lei => lei.id == le.id);
                        if (foundPos != null)
                        {
                            foundPos.lastwork = lastWorkTicks;
                            foundPos.workat = "";
                            le.lastwork = lastWorkTicks;
                            le.workat = "";
                            le.selected = false;
                            if (le.muell == 1 && le.inout != null)
                            {
                                le.inout.inout = le.inout.inout == 1 ? 0 : 1;   // 1 = rausgestellt / 0 = drinne
                            }
                        }
                    });
                });
            });
            BuildingWSO.Save(AppModel.Instance, building);

            LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionDirectWork);
            await Task.Delay(1);
            AppModel.Instance.allPositionDirectWork = null;
            //...Wird danach aufgerufen - nicht hier !!! CheckAllSyncFromUpload(); //await SyncPosition();
            
        }





        private PlanPersonMobile selectedDirektbuchenObj = null;
        public async void OpenDirektbuchenAusPlanliste(Object value)
        {
            _SelectedBemerkungForNoticeList_DirektPos = new List<IntBemerkungWSOPair>();
            btn_quest_direktbuchen_cancel.IsVisible = true;
            btn_quest_direktbuchenwinter_cancel.IsVisible = false;
            var stack = ((value as List<Object>)[0] as VerticalStackLayout);
            //var AppModel.Instance = ((value as List<Object>)[1] as AppModel);
            var obj = ((value as List<Object>)[2] as BuildingWSO);
            List<AuftragWSO> alist = null;
            if (obj != null && obj.ArrayOfAuftrag != null && obj.ArrayOfAuftrag.Count > 0)
            {
                alist = obj.ArrayOfAuftrag;
            }
            //var overlay = ((value as List<Object>)[3] as AbsoluteLayout);
            var p = ((value as List<Object>)[4] as PlanPersonMobile);
            selectedDirektbuchenObj = p;

            overlay.IsVisible = true;
            await Task.Delay(1);

            double w = screenWidthDp;
            double h = screenHeightDp;
            popupContainer_quest_direktbuchen.IsVisible = true;
            popupContainer_quest_direktbuchen_st.WidthRequest = w - 20;
            popupContainer_quest_direktbuchen_st.HeightRequest = h - 120;

            btn_quest_direktbuchen_pos.Children.Clear();

            int mobileCount = 0;
            if (p.more != null && p.more.Count > 0)
            {
                p.more.ForEach(pp =>
                {
                    if (pp.mobil == 1)
                    {
                        mobileCount++;
                    }
                });
                bool sel = mobileCount == 1;
                btn_quest_direktbuchen.IsVisible = sel;
                btn_quest_direktbuchen_i.IsVisible = !sel;
                p.more.ForEach(pp =>
                {
                    if (pp.mobil == 1)
                    {
                        LeistungWSO lei = null;
                        var ibwp = new IntBemerkungWSOPair();
                        try
                        {
                            Int32 leiId = Int32.Parse(pp.info.Split('#')[3]);
                            alist.ForEach(_a =>
                            {
                                _a.kategorien.ForEach(_k =>
                                {
                                    _k.leistungen.ForEach(_l =>
                                    {
                                        if (_l.id == leiId && lei == null)
                                        {
                                            lei = _l;
                                        }
                                    });
                                });
                            });
                            ibwp.lei = lei;
                            ibwp.id = leiId;
                            ibwp.count = 0;
                            _SelectedBemerkungForNoticeList_DirektPos.Add(ibwp);
                        }
                        catch (Exception)
                        {
                            ibwp = null;
                        }
                        pp.isSelected = sel;
                        btn_quest_direktbuchen_pos.Children.Add(
                            ObjektPlanWeekMobile.GetPlanedTodayCheckItem(sel, pp, btn_quest_direktbuchen, btn_quest_direktbuchen_i, selectedDirektbuchenObj,
                                new Command<LeistungWSO>(TapNoticeFromPosInWorkDirektPosMuell),
                                ibwp));
                    }
                    else
                    {
                        btn_quest_direktbuchen_pos.Children.Add(ObjektPlanWeekMobile.GetPlanedTodayNotMobileItem(pp));
                    }
                });
            }
            if (mobileCount == 0)
            {
                btn_quest_direktbuchen.IsVisible = false;
                btn_quest_direktbuchen_i.IsVisible = false;
            }

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public void CloseDirektbuchenAusPlanliste()
        {
            if (selectedDirektbuchenObj != null && selectedDirektbuchenObj.more != null && selectedDirektbuchenObj.more.Count > 0)
            {
                selectedDirektbuchenObj.more.ForEach(o => { o.isSelected = false; });
            }
            selectedDirektbuchenObj = null;
            popupContainer_quest_direktbuchen.IsVisible = false;
            btn_quest_direktbuchen.IsVisible = false;
            btn_quest_direktbuchen_cancel.IsVisible = false;
            btn_quest_direktbuchenwinter.IsVisible = false;
            btn_quest_direktbuchenwinter_cancel.IsVisible = false;
        }
        public async void SaveDirektbuchenAusPlanliste()
        {
            if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
            overlay.IsVisible = true;
            await Task.Delay(1);
            bool ok = true;

            List<PlanPersonMobile> ppms = new List<PlanPersonMobile>();
            List<LeistungInWorkWSO> leisIW = new List<LeistungInWorkWSO>();
            List<LeistungWSO> leiss = new List<LeistungWSO>();
            bool hasSaved = false; 

            if (selectedDirektbuchenObj != null && selectedDirektbuchenObj.more != null && selectedDirektbuchenObj.more.Count > 0)
            {
                try
                {
                    selectedDirektbuchenObj.more.ForEach(pp =>
                    {
                        if (pp.isSelected)
                        {
                            if (!String.IsNullOrWhiteSpace(pp.info))
                            {
                                string[] all = pp.info.Split('#');
                                var lei = BuildingWSO.FindLeistung(Int32.Parse(all[3]));
                                var leiIW = LeistungInWorkWSO.ConvertLeistungTo(lei);
                                leiIW.ppm = pp;
                                leiIW.ppm.leiid = lei.id;
                                leisIW.Add(leiIW);
                                leiss.Add(lei);
                            }
                            ppms.Add(pp);
                        }
                    });
                    hasSaved = await SaveDirektbuchenAusPlanlisteNow(leiss, leisIW);
                }
                catch (Exception ex) 
                {
                    ok = false;
                    AppModel.Logger.Error("ERROR: (SaveDirektbuchenAusPlanliste) : ",ex);
                }
                
                CheckAllSyncFromUpload(); //SyncPosition();
                await Task.Delay(1);

                if (ok || hasSaved)
                {
                    AppModel.Instance.PlanResponse.planweek.days = CleanPlanweekList(AppModel.Instance.PlanResponse.planweek.days);
                    ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);
                    if (AppModel.Instance.PlanResponse.selectedPerson != null)
                    {
                        ReloadPlanData(0);
                    }
                    else
                    {
                        var today = (int)DateTime.Now.DayOfWeek;
                        Update_PlanTabs(today);
                    }
                }
            }

            await Task.Delay(1);
            overlay.IsVisible = false;
            CloseDirektbuchenAusPlanliste();
        }


        private long addTicks = 0;

        //public async void SaveDirektbuchenAusPlanlisteNow(List<LeistungInWorkWSO> leis)
        public async Task<bool> SaveDirektbuchenAusPlanlisteNow(List<LeistungWSO> leiss, List<LeistungInWorkWSO> leisIW)
        {
            try
            {
                // Validate inputs
                if (leiss == null || leiss.Count == 0)
                {
                    AppModel.Logger?.Warn("SaveDirektbuchenAusPlanlisteNow: leiss is null or empty");
                    return false;
                }

                if (leisIW == null || leisIW.Count == 0)
                {
                    AppModel.Logger?.Warn("SaveDirektbuchenAusPlanlisteNow: leisIW is null or empty");
                    return false;
                }

                if (AppModel.Instance == null)
                {
                    AppModel.Logger?.Error("SaveDirektbuchenAusPlanlisteNow: AppModel.Instance is null");
                    return false;
                }

                var geo = AppModel.Instance.LocationStr;
                string geoMessage = "";
                if (geo != null && geo.Length > 0)
                {
                    geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                    geo = geoMessage == "GPS OK" ? geo : null;
                }
                else
                {
                    geo = null;
                    geoMessage = "geo = null";
                }
                //AppModel.Logger.Info("Info: --------------- STARTE ARBEITEN => DirektbuchenAusPlanlisteNow");
                //AppModel.Logger.Info("Info: Verwendete GPS (" + geoMessage + " - " + AppModel.Instance.LocationStr + ")");

                var latin = geo != null ? geo.Split(';')[0] : "";
                var lonin = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";



                long maxEndMin = 0;
                List<LeistungInWorkWSO> leisInWork = new List<LeistungInWorkWSO>();
                foreach (var lei in leiss)
                {
                    if (lei == null)
                    {
                        AppModel.Logger?.Warn("SaveDirektbuchenAusPlanlisteNow: Skipping null lei in leiss");
                        continue;
                    }

                    var leiIW = leisIW.FindAll(_ => _ != null && _.ppm != null && _.ppm.leiid == lei.id).FirstOrDefault();

                    if (leiIW == null)
                    {
                        AppModel.Logger?.Warn($"SaveDirektbuchenAusPlanlisteNow: No matching leisIW found for lei.id={lei.id}");
                        continue;
                    }

                    lei.leiInWork = leiIW;
                    //lei.leiInWork.ppm = selectedDirektbuchenObj;//PPM

                    maxEndMin = Math.Max(maxEndMin, ((lei.dstd * 60) + lei.dmin));

                    if (_SelectedBemerkungForNoticeList_DirektPos != null)
                    {
                        foreach (var item in _SelectedBemerkungForNoticeList_DirektPos)
                        {
                            if (item != null && item.id == lei.id && item.bem != null)
                            {
                                if (lei.leiInWork.bemerkungen == null)
                                {
                                    lei.leiInWork.bemerkungen = new List<BemerkungWSO>();
                                }
                                lei.leiInWork.bemerkungen.Add(item.bem);
                            }
                        }
                    }
                    leisInWork.Add(lei.leiInWork);
                }
                ;

                if (leisInWork.Count == 0)
                {
                    AppModel.Logger?.Warn("SaveDirektbuchenAusPlanlisteNow: No valid leisInWork items created");
                    return false;
                }

                var start = DateTime.Now.AddTicks(addTicksWinter);
                var end = start.AddMinutes(maxEndMin);

                try
                {
                    if (_SelectedBemerkungForNoticeList_DirektPos != null && selectedDirektbuchenObj?.more != null)
                    {
                        foreach (var item in _SelectedBemerkungForNoticeList_DirektPos)
                        {
                            if (item == null || item.bem == null)
                                continue;

                            var found = leiss.Find(_ => _ != null && _.id == item.id);
                            var ppm = selectedDirektbuchenObj.more.FindAll(pp => pp != null && pp.info != null && item.id.ToString() == pp.info.Split('#')[3]).FirstOrDefault();

                            if (ppm != null && item.bem != null && found == null && item.lei != null)
                            {
                                // Bemrkung zur Müllpos - JEDOCh nicht selektiert !!!!
                                /* Nur Bemerkung zum Objekt erstellen*/
                                item.bem.auftragid = 0;
                                item.bem.leistungid = 0;
                                item.bem.text = string.Format(Services.LocalizationResourceManager.Instance["MainPage_ServiceCommentCombined_Format"], item.lei.beschreibung, item.bem.text);
                                BemerkungWSO.ToUploadStack(AppModel.Instance, item.bem);
                                //await SyncSingleNotice();
                                //btn_NoticeSaveForOnlyObjektOnlyMuellPosThatNotSelected(ppm, item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppModel.Logger?.Warn($"ERROR: SaveDirektbuchenAusPlanlisteNow: Error processing bemerkungen: {ex.Message}");
                }


                AppModel.Instance.allPositionDirectWork = new LeistungPackWSO
                {
                    latin = latin,
                    lonin = lonin,
                    messagein = geoMessage,
                    latout = "",
                    lonout = "",
                    messageout = "",
                    preview = false,
                    status = 2,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                    startticks = DateTime.Now.Ticks + addTicks,
                    endticks = DateTime.Now.Ticks + addTicks,
                    personid = AppModel.Instance.Person.id,
                    diffObjekt = 2,// Direktbuchung
                    leistungen = leisInWork // leisIW
                };
                AppModel.Instance.allPositionDirectWork.endticks = AppModel.Instance.allPositionDirectWork.startticks;
                addTicks++;

                var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(AppModel.Instance.allPositionDirectWork.startticks), -2);
                var building = BuildingWSO.LoadBuilding(AppModel.Instance, leisIW[0].objektid);

                if (building == null)
                {
                    AppModel.Logger?.Error($"SaveDirektbuchenAusPlanlisteNow: Failed to load building for objektid={leisIW[0].objektid}");
                    // Still upload the work package even if building load failed
                    LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionDirectWork);

                    //CheckAllSyncFromUpload(); //await SyncPosition();
                }
                else
                {
                    building.ArrayOfAuftrag?.ForEach(o =>
                    {
                        o?.kategorien?.ForEach(c =>
                        {
                            c?.leistungen?.ForEach(le =>
                            {
                                if (le == null) return;

                                var foundPos = AppModel.Instance.allPositionDirectWork.leistungen.Find(lei => lei != null && lei.id == le.id);
                                if (foundPos != null)
                                {
                                    foundPos.lastwork = lastWorkTicks;
                                    foundPos.workat = "";
                                    le.lastwork = lastWorkTicks;
                                    le.workat = "";
                                    le.selected = false;
                                    if (le.muell == 1 && le.inout != null)
                                    {
                                        le.inout.inout = le.inout.inout == 1 ? 0 : 1;   // 1 = rausgestellt / 0 = drinne
                                    }
                                }
                            });
                        });
                    });
                    BuildingWSO.Save(AppModel.Instance, building);
                    //AppModel.Instance.allPositionDirectWork.leistungen = null;
                    LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionDirectWork);

                    //CheckAllSyncFromUpload(); //await SyncPosition();
                }

                foreach (var l in leisIW)
                {
                    if (l == null) continue;

                    int haswork = 1;
                    if (l.ppm != null && !String.IsNullOrWhiteSpace(l.ppm.info))
                    {
                        string[] all = l.ppm.info.Split('#');
                        if (all.Length >= 4)
                        {
                            string name = all[0];
                            string col = all[1];
                            string statem = all[2];
                            string leiid = all[3];
                            if (statem == "3")
                            {
                                statem = "2";
                                haswork = 0;
                                l.ppm.info = name + "#" + col + "#2#" + leiid;
                            }
                        }
                    }

                    if (AppModel.Instance?.Person != null)
                    {
                        var lastworker = AppModel.Instance.Person.name + " " + (AppModel.Instance.Person.vorname.Length > 1 ? (AppModel.Instance.Person.vorname.Substring(0, 1) + ".") : AppModel.Instance.Person.vorname);
                        if (l.ppm != null)
                        {
                            l.ppm.haswork = haswork;
                            l.ppm.lastwork = new DateTime(AppModel.Instance.allPositionDirectWork.endticks).ToString("dd.MM.yyyy - HH:mm");
                            l.ppm.lastworker = lastworker;
                        }
                    }
                }
                AppModel.Instance.allPositionDirectWork = null;
                await Task.Delay(1);
                return true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: SaveDirektbuchenAusPlanlisteNow - Unexpected error");

                // Clean up in case of error
                if (AppModel.Instance != null)
                {
                    AppModel.Instance.allPositionDirectWork = null;
                }
                return false;
            }
        }

        public async void btn_NoticeSaveForOnlyObjektOnlyMuellPosThatNotSelected(PlanPersonMobile ppm, IntBemerkungWSOPair ibwp)
        {
            //this.Focus();
            //if (!String.IsNullOrWhiteSpace(_SelectedBemerkungForNotice.text.Trim()) || (_SelectedBemerkungForNotice.photos != null && _SelectedBemerkungForNotice.photos.Count > 0))
            //{
            //    overlay.IsVisible = true;
            //    await Task.Delay(1);

            //    int am = sw_alertmessage.IsToggled ? 2 : 0;
            //    int im = sw_internmessage.IsToggled ? 1 : 0;
            //    _SelectedBemerkungForNotice.prio = (am + im);
            //    _SelectedBemerkungForNotice.gruppeid = AppModel.Instance.LastBuilding.gruppeid;
            //    _SelectedBemerkungForNotice.personid = AppModel.Instance.Person.id;
            //    _SelectedBemerkungForNotice.objektid = AppModel.Instance.LastBuilding.id;
            //    _SelectedBemerkungForNotice.leistungid = 0;
            //    _SelectedBemerkungForNotice.datum = DateTime.Now.Ticks;

            //    if (_SelectedPosForNotice != null)
            //    {
            //        var posInWork = AppModel.Instance.allPositionInWork.leistungen.Find(pos => pos.id == _SelectedPosForNotice.id);
            //        if (posInWork.bemerkungen == null) { posInWork.bemerkungen = new List<BemerkungWSO>(); }
            //        _SelectedBemerkungForNotice.leistungid = _SelectedPosForNotice.id;
            //        posInWork.bemerkungen.Add(_SelectedBemerkungForNotice);
            //        LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
            //        //LeistungPackWSO.Load(AppModel.Instance);
            //    }
            //    else
            //    {
            //Task.Run(() => { 
            //SyncSingleNotice();
            //}).ConfigureAwait(false);   // Im Hintergrund ausführen
            //    }


            //    await Task.Delay(1);

            //    _SelectedPosForNotice = null;
            //    _SelectedBemerkungForNotice = null;
            //    _BackToFromNotice = null;
            //    entry_notice.Text = "";
            //    noticePhotoStack.Children.Clear();

            //    await Task.Delay(1);
            //    overlay.IsVisible = false;

            //    if (_BackToFromNotice != null && _BackToFromNotice == "inwork")
            //    {
            //        ShowRunningWorksView();
            //    }
            //    else
            //    {
            //        ShowMainPage();
            //    }
            //}
        }




        public List<List<PlanPersonMobile>> CleanPlanweekList(List<List<PlanPersonMobile>> weekDays)
        {
            var days = new List<List<PlanPersonMobile>> {
                        new List<PlanPersonMobile>(),//Sonntag
                        new List<PlanPersonMobile>(),//Montag
                        new List<PlanPersonMobile>(),//Dienstag
                        new List<PlanPersonMobile>(),//Mittwoch
                        new List<PlanPersonMobile>(),//Donnerstag
                        new List<PlanPersonMobile>(),//Freitag
                        new List<PlanPersonMobile>(),//Samstag
                        new List<PlanPersonMobile>(),////Bedarf
                    };
            int i = 0;
            weekDays.ForEach(day =>
            {
                var newday = new List<PlanPersonMobile>();
                day.ForEach(ppm =>
                {
                    if (ppm.winterservice == 1 || ppm.day == -1)
                    {
                        newday.Add(ppm);
                    }
                    else
                    {
                        if (ppm.more != null && ppm.more.Count > 0)
                        {
                            ppm.more.ForEach(item =>
                            {
                                var fItem = newday.Find(f => f.objektid == item.objektid && f.haswork == 0 && f.more.Count > 0);
                                if (fItem != null && item.haswork == 0)
                                {
                                    fItem.more.Add(PlanPersonMobile.ToNewPlanPersonMobile(item));
                                }
                                else
                                {
                                    if (item.haswork >= 0)
                                    {
                                        item.more.Add(PlanPersonMobile.ToNewPlanPersonMobile(item));
                                    }
                                    newday.Add(item);
                                }
                            });
                        }
                    }
                });
                days[i] = newday;
                i++;
            });
            return days;
        }


        public async void btn_PlanTabATapped(object sender, EventArgs e)
        {
            frame_plantabA.Margin = new Thickness(0, -8, 2, 0);
            frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabC.Margin = new Thickness(0, 0, 2, 0);
            frame_planConA.IsVisible = true;
            frame_planConB.IsVisible = false;
            frame_planConCe.IsVisible = false;
            frame_planConC.IsVisible = false;
            frame_planConCInWork.IsVisible = false;
            ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;
            box_buildingInformation2.IsVisible = true;
            if (sender != null)
            {
                //Load_PlanTabs((int)DateTime.Now.DayOfWeek);
            }
        }
        public void btn_PlanTabBTapped(object sender, EventArgs e)
        {
            frame_plantabB.Margin = new Thickness(0, -3, 2, 0);
            frame_plantabA.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabC.Margin = new Thickness(0, 0, 2, 0);
            frame_planConA.IsVisible = false;
            frame_planConB.IsVisible = true;
            frame_planConCe.IsVisible = false;
            frame_planConC.IsVisible = false;
            frame_planConCInWork.IsVisible = false;
            ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;
            box_buildingInformation2.IsVisible = true;
        }
        public async void btn_PlanTabCTapped(object sender, EventArgs e)
        {
            try
            {
                if (Handler == null) return;

                ObjektPlanWeekMobil_Stack_ABC.IsVisible = false;
                box_buildingInformation2.IsVisible = false;

                // wieder auf Offene anzeigen stellen
                tourScrollerCaa.IsVisible = true;
                tourScrollerCbb.IsVisible = false;
                tourScrollerCbb2.IsVisible = false;
                //tourScrollerCcc.IsVisible = false; 

                if (AppModel.Instance.allPositionInWork != null &&
                   AppModel.Instance.allPositionInWork.ticket != null)
                {
                    frame_plantabC.Margin = new Thickness(0, -3, 2, 0);
                    frame_plantabA.Margin = new Thickness(0, 0, 2, 0);
                    frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
                    frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
                    frame_planConA.IsVisible = false;
                    frame_planConB.IsVisible = false;
                    frame_planConCe.IsVisible = false;
                    frame_planConC.IsVisible = false;
                    frame_planConCInWork.IsVisible = true;


                    if (AppModel.Instance.allPositionInWork != null
                        && AppModel.Instance.allPositionInWork.ticket != null)
                    {
                        // Ticket laden und anzeigen
                        overlay.IsVisible = true;
                        await Task.Delay(1);

                        //if (Handler == null) return;

                        LoadTicketChat(AppModel.Instance.allPositionInWork.ticket, frame_planConInWork_TicketChat);

                        await Task.Delay(1);

                        //if (Handler == null) return;
                        overlay.IsVisible = false;
                    }

                    //await Ticket.LoadTicketsFromBackendAsync();
                    //await LoadAndDisplayTicketsAsync();

                    return;
                }
                frame_plantabC.Margin = new Thickness(0, -3, 2, 0);
                frame_plantabA.Margin = new Thickness(0, 0, 2, 0);
                frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
                frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
                frame_planConA.IsVisible = false;
                frame_planConB.IsVisible = false;
                frame_planConCe.IsVisible = false;
                frame_planConC.IsVisible = true;
                frame_planConCInWork.IsVisible = false;

                // Tickets laden und anzeigen
                overlay.IsVisible = true;
                await Task.Delay(100);

                //if (Handler == null) return;
                await Ticket.LoadTicketsFromBackendAsync();

                //if (Handler == null) return;
                await LoadAndDisplayTicketsAsync();

                await Task.Delay(1);

                //if (Handler == null) return;
                overlay.IsVisible = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: btn_PlanTabCTapped");
            }
        }

        public bool IsPlanTabTicketOpen()
        {
            if(frame_planConCInWork.IsVisible || frame_planConC.IsVisible) { return true; }
            return false;
        }
        public async void btn_PlanTabCTapped_OnlyView()
        {
            ObjektPlanWeekMobil_Stack_ABC.IsVisible = false;
            box_buildingInformation2.IsVisible = false;

            // wieder auf Offene anzeigen stellen
            tourScrollerCaa.IsVisible = true;
            tourScrollerCbb.IsVisible = false;
            tourScrollerCbb2.IsVisible = false;
            //tourScrollerCcc.IsVisible = false;

            if (AppModel.Instance.allPositionInWork != null &&
               AppModel.Instance.allPositionInWork.ticket != null)
            {
                frame_plantabC.Margin = new Thickness(0, -3, 2, 0);
                frame_plantabA.Margin = new Thickness(0, 0, 2, 0);
                frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
                frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
                frame_planConA.IsVisible = false;
                frame_planConB.IsVisible = false;
                frame_planConCe.IsVisible = false;
                frame_planConC.IsVisible = false;
                frame_planConCInWork.IsVisible = true;

                if (AppModel.Instance.allPositionInWork.ticket != null)
                {
                    LoadTicketChat(AppModel.Instance.allPositionInWork.ticket, frame_planConInWork_TicketChat);
                }
                return;
            }
            frame_plantabC.Margin = new Thickness(0, -3, 2, 0);
            frame_plantabA.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabCe.Margin = new Thickness(0, 0, 2, 0);
            frame_planConA.IsVisible = false;
            frame_planConB.IsVisible = false;
            frame_planConCe.IsVisible = false;
            frame_planConC.IsVisible = true;
            frame_planConCInWork.IsVisible = false;
        }




        public void btn_PlanTabCeTapped(object sender, EventArgs e)
        {
            frame_plantabCe.Margin = new Thickness(0, -3, 2, 0);
            frame_plantabA.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabB.Margin = new Thickness(0, 0, 2, 0);
            frame_plantabC.Margin = new Thickness(0, 0, 2, 0);
            frame_planConA.IsVisible = false;
            frame_planConB.IsVisible = false;
            frame_planConCe.IsVisible = true;
            frame_planConC.IsVisible = false;
            frame_planConCInWork.IsVisible = false;
            ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;
            box_buildingInformation2.IsVisible = true;

            GetChecksInfo(7);
        }

        public async void touch_ReloadTickets(object o, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            await Ticket.LoadTicketsFromBackendAsync();
            await LoadAndDisplayTicketsAsync();

            // wieder auf Offene anzeigen stellen
            tourScrollerCaa.IsVisible = true;
            tourScrollerCbb.IsVisible = false;
            tourScrollerCbb2.IsVisible = false;
            //tourScrollerCcc.IsVisible = false;

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void touch_TicketChats(object o, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            frame_planConInWork_TicketBeschreibung.IsVisible = false;
            frame_planConInWork_TicketChat.IsVisible = true;

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void touch_TicketDesc(object o, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            frame_planConInWork_TicketBeschreibung.IsVisible = true;
            frame_planConInWork_TicketChat.IsVisible = false;

            await Task.Delay(1);
            overlay.IsVisible = false;
        }

        /// <summary>
        /// Zeigt unter der Ticketliste an, ob die Daten LIVE vom Server geholt wurden
        /// oder aus dem Offline-Cache stammen (inkl. Zeitpunkt der letzten Live-Aktualisierung).
        /// </summary>
        private void UpdateTicketCacheStatusLabel(TicketResponse response)
        {
            if (ticketCacheStatusLabel == null || ticketCacheStatusLabelP == null)
            {
                return;
            }

            if (response?.lastUpdated == null)
            {
                ticketCacheStatusLabel.Text = "";
                ticketCacheStatusLabelP.Text = "";
                return;
            }

            string zeitpunkt = response.lastUpdated.Value.ToString("dd.MM.yyyy HH:mm");
            ticketCacheStatusLabel.Text = response.fromCache
                ? $"Offline (Stand: {zeitpunkt})"
                : $"Aktualisiert: {zeitpunkt}";

            ticketCacheStatusLabelP.Text = response.fromCache
                ? $"Offline (Stand: {zeitpunkt})"
                : $"Aktualisiert: {zeitpunkt}";
        }

        private async Task LoadAndDisplayTicketsAsync()
        {
            try
            {
                frame_planConC_offen_count_con.IsVisible = false;
                //frame_planConC_erl_count_con.IsVisible = false;
                frame_planConC_work_count_con.IsVisible = false;
                frame_planConC_work_count_con2.IsVisible = false;
                // Zeige Ladeindikator
                overlay.IsVisible = true;
                if (AppModel.Instance.TicketResponse != null)
                {
                    // Versuche Tickets zu laden (Implementierung kann später erfolgen)
                    //await Ticket.LoadTicketsFromBackendAsync();

                    UpdateTicketCacheStatusLabel(AppModel.Instance.TicketResponse);

                    // Falls keine Tickets vorhanden, zeige leere Listen und Badge = 0
                    if (AppModel.Instance.TicketResponse.tickets == null || AppModel.Instance.TicketResponse.tickets.Count == 0)
                    {
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            RenderTicketsInFrame(frame_planListCoffen, new List<Ticket>());
                            RenderTicketsInFrame(frame_planListCwork, new List<Ticket>());
                            RenderTicketsInFrame(frame_planListCbreak, new List<Ticket>());
                            //RenderTicketsInFrame(frame_planListCerl, new List<Ticket>());
                        });
                        return;
                    }

                    // Nach Status gruppieren
                    var offeneTickets = AppModel.Instance.TicketResponse.tickets.Where(t =>
                        t.status == (int)Ticket.TicketStatus.Offen 
                    ).ToList();
                    frame_planConC_offen_count_con.IsVisible = offeneTickets.Count > 0;
                    frame_planConC_offen.Text = offeneTickets.Count.ToString();

                    var inArbeitTickets = AppModel.Instance.TicketResponse.tickets.Where(t =>
                        t.status == (int)Ticket.TicketStatus.InArbeit &&
                        t.besitzerstatus == (int)Ticket.BesitzerStatus.Gestartet
                    ).ToList();
                    frame_planConC_work_count_con.IsVisible = inArbeitTickets.Count > 0;
                    frame_planConC_work.Text = inArbeitTickets.Count.ToString();

                    var pausierteTickets = AppModel.Instance.TicketResponse.tickets.Where(t =>
                        t.status == (int)Ticket.TicketStatus.InArbeit &&
                        t.besitzerstatus == (int)Ticket.BesitzerStatus.Pausiert
                    ).ToList();
                    frame_planConC_work_count_con2.IsVisible = pausierteTickets.Count > 0;
                    frame_planConC_work2.Text = pausierteTickets.Count.ToString();

                    // Erledigte der letzten Woche
                    //var oneWeekAgo = DateTime.Now.AddDays(-7);
                    //var erledigteTickets = AppModel.Instance.TicketResponse.tickets.Where(t =>
                    //{
                    //    if (t.status < (int)Ticket.TicketStatus.Abschliessen)
                    //        return false;

                    //    // updateat ist string im Format "yyyy-MM-dd HH:mm:ss"
                    //    if (DateTime.TryParse(t.updateat, out DateTime updateDate))
                    //    {
                    //        return updateDate >= oneWeekAgo;
                    //    }
                    //    return false;
                    //}).ToList();
                    //frame_planConC_erl_count_con.IsVisible = erledigteTickets.Count > 0;
                    //frame_planConC_erl.Text = erledigteTickets.Count.ToString();

                    // UI aktualisieren
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        RenderTicketsInFrame(frame_planListCoffen, offeneTickets);
                        RenderTicketsInFrame(frame_planListCwork, inArbeitTickets);
                        RenderTicketsInFrame(frame_planListCbreak, pausierteTickets);
                        //RenderTicketsInFrame(frame_planListCerl, erledigteTickets);

                        // Badge-Count als Fallback nur aktualisieren, wenn er noch nicht vom Backend gesetzt wurde
                        // (z.B. wenn response.counts null war)
                        // In der Regel wird der Badge-Count bereits in LoadTicketsFromBackendAsync gesetzt
                    });
                }
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    UpdateTicketBadgeCount();
                });
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"LoadAndDisplayTicketsAsync: {ex.Message}");                
            }
            finally
            {
                overlay.IsVisible = false;
            }
        }

        /// <summary>
        /// Aktualisiert die Badge-Anzahl für den Ticket-Tab
        /// </summary>
        public void UpdateTicketBadgeCount()
        {
            try
            {
                int count = AppModel.Instance.TicketResponse?.tickets?.Count() ?? 0;
                frame_plantabC_badge.IsVisible = count > 0;
                frame_plantabC_badge_count2.Text = count > 99 ? "99+" : count.ToString();
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"UpdateTicketBadgeCount: {ex.Message}");
            }
        }

        private void RenderTicketsInFrame(VerticalStackLayout container, List<Ticket> tickets)
        {
            container.Children.Clear();

            // Keine Tickets? Infomeldung hinzufügen
            if (tickets == null || tickets.Count == 0)
            {
                container.Children.Add(new Label
                {
                    Text = Services.LocalizationResourceManager.Instance["MainPage_NoTickets_Text"],
                    FontSize = 12,
                    TextColor = Color.FromArgb("#999999"),
                    Margin = new Thickness(3, 5, 0, 1),
                    HorizontalOptions = LayoutOptions.Start
                });
                return;
            }

            // Tickets sortieren (höchste Priorität zuerst, dann Fälligkeitsdatum)
            var sortedTickets = tickets
                .OrderByDescending(t => t.prio) // Höchste Priorität zuerst
                .ThenBy(t =>
                {
                    // Fälligkeitsdatum parsen (end) - JavaScript Timestamps sind in Millisekunden
                    if (long.TryParse(t.end, out long endTimestamp) && endTimestamp > 0)
                    {
                        return DateTimeOffset.FromUnixTimeMilliseconds(endTimestamp).DateTime;
                    }
                    return DateTime.MaxValue; // Tickets ohne Fälligkeitsdatum ans Ende
                })
                .ToList();

            // Ticket-Cards erstellen
            foreach (var ticket in sortedTickets)
            {
                var ticketCard = Ticket.CreateTicketCard(ticket, screenWidthDp);
                container.Children.Add(ticketCard);
            }
        }


        public Ticket SelectedTicket = null;


        public void ShowTicketBesitzerInfo(Ticket ticket)
        {
            if (ticket == null)
            {
                return;
            }

            popupContainer_infodialog_text.Text = ticket.besitzerinfo;
            popupContainer_infodialog.IsVisible = true;
        }


        public async void OnTicketCardTapped(Ticket ticket)
        {
            
            try
            {
                SelectedTicket = ticket;

                // Editticket_container öffnen und Ticket-Chat laden
                if (ticket != null)
                {
                    editticket_container.IsVisible = true;

                    // WICHTIG (Android): Der Container war bis eben unsichtbar/ungemessen.
                    // Dem nativen Layout-System kurz Zeit geben, bevor die WebView befüllt
                    // wird - sonst bleibt die WebView-Darstellung leer, bis man die Tabs wechselt.
                    await Task.Yield();
                    await Task.Delay(50);

                    LoadTicketChat(SelectedTicket);

                    // Beim aktiven Öffnen des Tickets den Besitzerstatus auf "Gesehen" setzen,
                    // sofern das Ticket noch nicht gesehen wurde
                    if (ticket.besitzerstatus == (int)Ticket.BesitzerStatus.NochNichtGesehen)
                    {
                        var bt = new TicketBesitzerStatusUpload(ticket.id, (int)Ticket.TicketStatus.Offen, (int)Ticket.BesitzerStatus.Gesehen);
                        var statusResponse = await AppModel.Instance.Connections.SetTicketBesitzerStatus(bt);
                        if (statusResponse != null && statusResponse.success)
                        {
                            SelectedTicket.status = (int)Ticket.TicketStatus.Offen;
                            SelectedTicket.besitzerstatus = (int)Ticket.BesitzerStatus.Gesehen;
                        }
                        else
                        {
                            // Kein Internet/Fehler: Statuswechsel für späteren Upload merken
                            AppModel.Logger.Warn($"OnTicketCardTapped: SetTicketBesitzerStatus failed for ticket {SelectedTicket.id} : {SelectedTicket.titel} --- {statusResponse?.message}");
                            TicketBesitzerStatusUpload.ToUploadStack(bt); 
                            SelectedTicket.status = (int)Ticket.TicketStatus.Offen;
                            SelectedTicket.besitzerstatus = (int)Ticket.BesitzerStatus.Gesehen;
                        }
                        Ticket.UpdateTicketInResponseAfterLocalChange(SelectedTicket);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler beim Öffnen des Tickets: {ex.Message}");
                AppModel.Logger?.Error(ex, "ERROR: OnTicketCardTapped");
            }
        }


        private void OnEditTicketCloseContainer_Tapped(object sender, EventArgs e)
        {
            try
            {
                SelectedTicket = null;
                // Editticket_container schließen
                editticket_container.IsVisible = false;
                ClearTicketDetailContent();
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: OnEditTicketCloseContainer_Tapped", ex);
            }
        }

        /// <summary>
        /// Leert alle dynamisch befüllten Inhalte der Ticket-Detailansicht,
        /// damit beim nächsten Öffnen eines (anderen) Tickets nicht kurzzeitig
        /// noch die Inhalte des zuvor angezeigten Tickets zu sehen sind.
        /// </summary>
        private void ClearTicketDetailContent()
        {
            try
            {
                currentTicket = null;

                editticket_title_label.Text = string.Empty;
                editticket_subtitle_label.Text = string.Empty;

                if (ticket_beschreibung_webview != null)
                    ticket_beschreibung_webview.Source = new HtmlWebViewSource { Html = string.Empty };

                objekt_auftrag_content.Children.Clear();

                if (editticket_vscroll != null)
                    editticket_vscroll.Children.Clear();

                if (ticket_wichtigeinfo_container != null)
                {
                    ticket_wichtigeinfo_container.Children.Clear();
                    ticket_wichtigeinfo_container.IsVisible = false;
                }
                wichtigeInfoScrollView = null;
                wichtigeInfoChevronLabel = null;

                beschreibung_tab_content.IsVisible = false;
                chat_tab_content.IsVisible = false;
                auftragsarbeiten_tab_content.IsVisible = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ClearTicketDetailContent");
            }
        }


        private async void OnStartTicket_Clicked(object sender, EventArgs e)
        {
            if (AppModel.Instance.allPositionInWork != null) {
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Hint_Title"], 
                    Services.LocalizationResourceManager.Instance["MainPage_OpenWorkTicketStart_Message"],Services.LocalizationResourceManager.Instance["Common_OK"]);
                return;
            }


            overlay.IsVisible = true;
            await Task.Delay(1);

            ticket_startnow_btn.IsVisible = false; 
            ticket_closenow_btn.IsVisible = true;
            if(SelectedTicket != null)
            {
                // letztes Objekt schliessen
                btn_ClearLastBuildingTapped(null, null);

                if(SelectedTicket.objektid > 0)
                {
                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = SelectedTicket.objektid;
                    // Zurücksetzten aller States für die Auswahl der Ausführungen
                    AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingIdScanned = SelectedTicket.objektid;
                    AppModel.Instance.LastBuilding = AppModel.Instance.AllBuildings.Find(bu => bu.id == SelectedTicket.objektid);
                    try
                    {
                        AppModel.Logger.Info("TICKET CHECK-IN (OHNE QR-SCAN): " + AppModel.Instance.LastBuilding.strasse + " " + AppModel.Instance.LastBuilding.hsnr + AppModel.Instance.LastBuilding.plz + " " + AppModel.Instance.LastBuilding.ort);
                    }
                    catch (Exception) { }
                    AppModel.Instance.SettingModel.SaveSettings();

                  
                }

                if (SelectedTicket.auftragid == 0)
                {
                    SetTicketStatusToStarted(SelectedTicket);
                    StartNonePosFrom_TicketTapped_Done();
                    overlay.IsVisible = false;
                    await Task.Delay(1);
                }
                else
                {
                    var auf = AppModel.Instance.LastBuilding.ArrayOfAuftrag.Find(_ => _.id == SelectedTicket.auftragid);
                    if (auf != null)
                    {
                        foreach (var kat in auf.kategorien)
                        {
                            foreach (var lei in kat.leistungen)
                            {
                                lei.selected = true;
                                AppModel.Instance.allSelectedPositionToWork.Add(lei);
                            }
                        }
                        overlay.IsVisible = false;
                        await Task.Delay(1);
                        btn_AuswahlAnzeigenTicket(null, null);
                        //StartSelectedPosFrom_TicketTapped_Done();
                    }
                    else
                    {
                        AppModel.Logger.Error("ERROR: Auftrag zum TICKET nicht gefunden! SYCHRONISIEREN - Ticket #" + SelectedTicket.id);
                    }
                }
            }

        }

        public async void SetTicketStatusToPausiert(Ticket ticket)
        {
            if (ticket == null) return;
            ticket.status = (int)Ticket.TicketStatus.InArbeit;
            ticket.besitzerstatus = (int)Ticket.BesitzerStatus.Pausiert;
            var bt = new TicketBesitzerStatusUpload(ticket.id, (int)Ticket.TicketStatus.InArbeit, (int)Ticket.BesitzerStatus.Pausiert);
            var statusResponse = await AppModel.Instance.Connections.SetTicketBesitzerStatus(bt);
            if (statusResponse != null && !statusResponse.success)
            {
                // Kein Internet/Fehler: Statuswechsel für späteren Upload merken
                AppModel.Logger.Warn($"SetTicketStatusToStarted: SetTicketBesitzerStatus failed for ticket {ticket.id} : {ticket.titel} --- {statusResponse?.message}");
                TicketBesitzerStatusUpload.ToUploadStack(bt);
            }
            Ticket.UpdateTicketInResponseAfterLocalChange(ticket);
        }

        public async void SetTicketStatusToStarted(Ticket ticket)
        {
            if (ticket == null) return;
            var bt = new TicketBesitzerStatusUpload(ticket.id, (int)Ticket.TicketStatus.InArbeit, (int)Ticket.BesitzerStatus.Gestartet);
            var statusResponse = await AppModel.Instance.Connections.SetTicketBesitzerStatus(bt);
            if (statusResponse != null && statusResponse.success)
            {
                ticket.status = (int)Ticket.TicketStatus.InArbeit;
                ticket.besitzerstatus = (int)Ticket.BesitzerStatus.Gestartet;
            }
            else
            {
                // Kein Internet/Fehler: Statuswechsel für späteren Upload merken
                AppModel.Logger.Warn($"SetTicketStatusToStarted: SetTicketBesitzerStatus failed for ticket {ticket.id} : {ticket.titel} --- {statusResponse?.message}");
                TicketBesitzerStatusUpload.ToUploadStack(bt);
                ticket.status = (int)Ticket.TicketStatus.InArbeit;
                ticket.besitzerstatus = (int)Ticket.BesitzerStatus.Gestartet;
            }
            Ticket.UpdateTicketInResponseAfterLocalChange(ticket);
        }

        // Ticket ohnen Auftrag starten
        public async void StartNonePosFrom_TicketTapped_Done()
        {
            if (SelectedTicket == null)
            {
                AppModel.Logger?.Warn("WARN: StartNonePosFrom_TicketTapped_Done aborted - SelectedTicket is null.");
                return;
            }

            if (AppModel.Instance?.Person == null)
            {
                AppModel.Logger?.Warn("WARN: StartNonePosFrom_TicketTapped_Done aborted - AppModel.Instance.Person is null.");
                return;
            }

            var geo = AppModel.Instance.LocationStr;
            string geoMessage = "";
            if (geo != null && geo.Length > 0)
            {
                geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                geo = geoMessage == "GPS OK" ? geo : null;
            }
            else
            {
                geo = null;
                geoMessage = "geo = null";
            }
            var latin = geo != null ? geo.Split(';')[0] : "";
            var lonin = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";

            AppModel.Instance.allPositionInWork = new LeistungPackWSO
            {
                latin = latin,
                lonin = lonin,
                messagein = geoMessage,
                preview = true,
                status = 0,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                startticks = DateTime.Now.Ticks,
                endticks = DateTime.Now.Ticks,
                personid = AppModel.Instance.Person.id,
                ticket = SelectedTicket.Clone() as Ticket, // Ticket-Informationen kopieren
            };
            AppModel.Instance.allPositionInWork.leistungen = null;
            AppModel.Instance.allPositionInWork.opwm = null;
            AppModel.Instance.allPositionInWork.ticketLeistung = new LeistungWSO
            {
                id = 0,
                beschreibung = SelectedTicket.GetMobileTitel(),
                anzahl = "1",
                //art = "Ticket",
                auftragid = 0,
                einheit = "pauschal",
                gruppeid = AppModel.Instance.Person.gruppeid,
                produktAnzahl = "1",
                nichtpauschal = 0,
                notiz = "",
                selected = true,
                timeval = "nach Bedarf",
                timevaldays = 1,
                winterservice = 0,
                type = "0",
                disabled = false                           
            };

            
            LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
            // Bisher ist hier nur das Preview was hochgeladen wird!
            await SyncTicketPosition(AppModel.Instance.allPositionInWork.preview);


            // Zurücksetzten aller States für die Auswahl der Ausführungen
            AppModel.Instance.LastSelectedOrder = null;
            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;
            AppModel.Instance.allPositionInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionToWork = new List<LeistungWSO>();
            // alle selektionen und disabled zurücksetzen 
            AppModel.Instance.LastBuilding?.ArrayOfAuftrag?.ForEach(o =>
            {
                o.kategorien?.ForEach(c =>
                {
                    c.leistungen?.ForEach(l =>
                    {
                        l.selected = false;
                        l.disabled = false;
                    });
                });
            });

            ShowMainPage();
        }
        
        
        // Ticket mit Auftrag starten
        public async void StartSelectedPosFrom_TicketTapped_Done()
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            var geo = AppModel.Instance.LocationStr;
            string geoMessage = "";
            if (geo != null && geo.Length > 0)
            {
                geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                geo = geoMessage == "GPS OK" ? geo : null;
            }
            else
            {
                geo = null;
                geoMessage = "geo = null";
            }
            //AppModel.Logger.Info("Info: --------------- STARTE ARBEITEN => StartSelectedPosTapped_Done");
            //AppModel.Logger.Info("Info: Verwendete GPS (" + geoMessage + " - " + AppModel.Instance.LocationStr + ")");

            var latin = geo != null ? geo.Split(';')[0] : "";
            var lonin = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";

            AppModel.Instance.allPositionInWork = new LeistungPackWSO
            {
                latin = latin,
                lonin = lonin,
                messagein = geoMessage,
                preview = true,
                status = 0,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                startticks = DateTime.Now.Ticks,
                endticks = DateTime.Now.Ticks,
                personid = AppModel.Instance.Person.id,
                ticket = SelectedTicket            
            };

            AppModel.Instance.allPositionDirectWork = new LeistungPackWSO
            {
                latin = latin,
                lonin = lonin,
                messagein = geoMessage,
                latout = "",
                lonout = "",
                messageout = "",
                preview = false,
                status = 2,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                startticks = DateTime.Now.Ticks,
                endticks = DateTime.Now.Ticks,
                personid = AppModel.Instance.Person.id,
                ticket = SelectedTicket
            };

            AppModel.Instance.allPositionDirectWork.endticks = AppModel.Instance.allPositionDirectWork.startticks;

            AppModel.Instance.allSelectedPositionToWork.ForEach(l =>
            {
                decimal anzahlValue = 1m;
                var rawProduktAnzahl = l.produktAnzahl?.Trim();

                if (!string.IsNullOrWhiteSpace(rawProduktAnzahl))
                {
                    if (decimal.TryParse(rawProduktAnzahl, NumberStyles.Number, CultureInfo.GetCultureInfo("de-DE"), out var deValue) && deValue > 0)
                    {
                        anzahlValue = deValue;
                    }
                    else if (decimal.TryParse(rawProduktAnzahl, NumberStyles.Number, CultureInfo.InvariantCulture, out var invariantValue) && invariantValue > 0)
                    {
                        anzahlValue = invariantValue;
                    }
                }

                var work = new LeistungInWorkWSO
                {
                    id = l.id,
                    gruppeid = l.gruppeid,
                    objektid = l.objektid,
                    auftragid = l.auftragid,
                    kategorieid = l.kategorieid,
                    anzahl = Utils.formatDEStr(anzahlValue),
                    bemerkungen = null,
                    inout = l.inout,
                };

                if (l.type == "1" && l.art == "Leistung")
                {
                    AppModel.Instance.allPositionDirectWork.leistungen.Add(work);
                }
                else
                {
                    AppModel.Instance.allPositionInWork.leistungen.Add(work);
                }
            });

            //var dummyLeistungInWork = new List<LeistungInWorkWSO>();
            if (AppModel.Instance.allPositionDirectWork.leistungen.Count > 0)
            {
                var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(AppModel.Instance.allPositionDirectWork.startticks), -2);
                AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                {
                    o.kategorien.ForEach(c =>
                    {
                        c.leistungen.ForEach(p =>
                        {
                            var foundPos = AppModel.Instance.allPositionDirectWork.leistungen.Find(lei => lei.id == p.id);
                            if (foundPos != null)
                            {
                                foundPos.lastwork = lastWorkTicks;
                                foundPos.workat = "";
                                p.lastwork = lastWorkTicks;
                                p.workat = "";
                                p.selected = false;
                                if (p.muell == 1 && p.inout != null)
                                {
                                    p.inout.inout = p.inout.inout == 1 ? 0 : 1;
                                    //dummyLeistungInWork.Add(foundPos);
                                }
                            }
                        });
                    });
                });

                List<LeistungInWorkWSO> newleis = new List<LeistungInWorkWSO>();
                AppModel.Instance.allPositionDirectWork.leistungen.ForEach(l =>
                {
                    newleis.Add(SetPlanPersonMobileToLeistungInWork(l));
                });
                AppModel.Instance.allPositionDirectWork.leistungen = newleis;

                BuildingWSO.Save(AppModel.Instance, AppModel.Instance.LastBuilding);
                LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionDirectWork);
                CheckAllSyncFromUpload(); //await SyncTicketPosition();
                //UpdateObjektPersonPlanMobileAfterUpload(AppModel.Instance.allPositionDirectWork);
            }

            AppModel.Instance.allPositionDirectWork = null;

            if (AppModel.Instance.allPositionInWork.leistungen.Count > 0)
            {
                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                // als preview hochladen, damit die Arbeiten im Backend sichtbar werden
                await SyncTicketPosition(AppModel.Instance.allPositionInWork.preview);
            }
            else
            {
                AppModel.Instance.allPositionInWork = null;
            }

            // Zurücksetzten aller States für die Auswahl der Ausführungen
            AppModel.Instance.LastSelectedOrder = null;
            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;
            AppModel.Instance.allPositionInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionToWork = new List<LeistungWSO>();
            // alle selektionen und disabled zurücksetzen 
            AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                o.kategorien.ForEach(c =>
                {
                    c.leistungen.ForEach(l =>
                    {
                        l.selected = false;
                        l.disabled = false;
                    });
                });
            });

            SetTicketStatusToStarted(SelectedTicket);
            AuswahlAnzeigenTicketTapped_Done(false);

            ShowMainPage();// hier wich das overlay wider abgeschaltet!
        }




        private async void OnRefreshTicket_Clicked(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            if (AppModel.Instance.allPositionInWork != null && AppModel.Instance.allPositionInWork.ticket != null)
            {
                // Ticket in Arbeit!
                var ti = await AppModel.Instance.Connections.GetTicket(AppModel.Instance.allPositionInWork.ticket.id);
                if (ti != null)
                {
                    // Update Ticket in Arbeit
                    AppModel.Instance.allPositionInWork.ticket = ti;
                    LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                    if (ti.auftrag != null)
                    {
                        AppModel.Instance.UpdateAddTicketAuftragToObjekt(ti.auftrag);

                        ticket_noorderinfo_container.Children.Clear();
                        ticket_noorderinfo_container.IsVisible = false;  // Sync-Button wieder ausblenden
                    }
                }
                else
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_TicketUpdateFailed_Title"],
                        Services.LocalizationResourceManager.Instance["MainPage_TicketUpdateFailed_Message"],
                        Services.LocalizationResourceManager.Instance["Common_OK"]);
                }
                SelectedTicket = AppModel.Instance.allPositionInWork.ticket;
                SetLastBuilding();
            }
            else {
                if (SelectedTicket != null)
                {
                    var ti = await AppModel.Instance.Connections.GetTicket(SelectedTicket.id);
                    if (ti != null)
                    {
                        // Update Ticket in Arbeit
                        SelectedTicket = ti;
                        if (ti.auftrag != null) { 
                            AppModel.Instance.UpdateAddTicketAuftragToObjekt(ti.auftrag);
                        }
                    }
                    else
                    {
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_TicketUpdateFailed_Title"],
                            Services.LocalizationResourceManager.Instance["MainPage_TicketUpdateFailed_Message"],
                            Services.LocalizationResourceManager.Instance["Common_OK"]);
                    }
                    //SelectedTicket = t.ticket;
                    OnTicketCardTapped(SelectedTicket);
                }
            }
            await Task.Delay(1);
            overlay.IsVisible = false;
        }

        private void OnBreakTicket_Clicked(object sender, EventArgs e)
        {
            ticket_startnow_btn.IsVisible = true;
            ticket_closenow_btn.IsVisible = true;
        }

        private async void OnEndTicket_Clicked(object sender, EventArgs e)
        {
            popupContainer_quest_ticketabschliessen.IsVisible = true;
        }
        private async void OnEndTicketCloseDialog_Clicked(object sender, EventArgs e)
        {
            popupContainer_quest_ticketabschliessen.IsVisible = false;
        }

        private async void OnEndTicketNow_Clicked(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            popupContainer_quest_ticketabschliessen.IsVisible = false;
            ticket_startnow_btn.IsVisible = true;
            ticket_closenow_btn.IsVisible = false;

            // von Ticketview wieder zurücksetzten
            editticket_container.IsVisible = false;
            editticket_container.Margin = new Thickness(0, 0, 0, 0);
            editticket_nav_container.IsVisible = true;
            // von Ticketview wieder zurücksetzten
            RunningWorksPage_Container.IsVisible = false;
            btn_RunningWorksOverP_Name.IsVisible = false;
            RunningWorksPage_head_Container.IsVisible = true;
            RunningWorksPage_Container.Margin = new Thickness(0, 0, 0, 0);

            SavesRunningWorksOverTicket(false);
        }

        public async void SavesRunningWorksOverTicket(bool isDiffObjekt)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            var geo = AppModel.Instance.LocationStr;
            string geoMessage = "";
            try
            {
                if (geo != null && geo.Length > 0)
                {
                    geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                    geo = geoMessage == "GPS OK" ? geo : null;
                }
                else
                {
                    geo = null;
                    geoMessage = "geo = null";
                }
            }
            catch (Exception) { }
            //AppModel.Logger.Info("Info: --------------- BEENDE ARBEITEN => SavesRunningWorksOver");
            //AppModel.Logger.Info("Info: Verwendete GPS (" + geoMessage + " - " + AppModel.Instance.LocationStr + ")");

            var latout = geo != null ? geo.Split(';')[0] : "";
            var lonout = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";

            //bool isTicket = AppModel.Instance.allPositionInWork.ticket != null;
            //bool isTicketWithLeistungen = AppModel.Instance.allPositionInWork.leistungen != null && AppModel.Instance.allPositionInWork.ticket != null;
            
            bool isTicketWithOUTAuftragInWork = AppModel.Instance.allPositionInWork != null 
                && AppModel.Instance.allPositionInWork.ticket != null 
                && AppModel.Instance.allPositionInWork.ticketLeistung != null;
            bool isTicketWithAuftragInWork = AppModel.Instance.allPositionInWork != null 
                && AppModel.Instance.allPositionInWork.ticket != null 
                && AppModel.Instance.allPositionInWork.ticket.auftragid > 0;


            if (AppModel.Instance.allPositionInWork == null)
            {
                popupContainer_quest_endwork.IsVisible = false;
                ShowMainPage();
            }
            else
            {
                
                AppModel.Instance.allPositionInWork.endticks = DateTime.Now.Ticks;
                AppModel.Instance.allPositionInWork.latout = latout;
                AppModel.Instance.allPositionInWork.lonout = lonout;
                AppModel.Instance.allPositionInWork.messageout = geoMessage;
                AppModel.Instance.allPositionInWork.preview = false;
                AppModel.Instance.allPositionInWork.status = 2;
                AppModel.Instance.allPositionInWork.personid = AppModel.Instance.Person.id;
                AppModel.Instance.allPositionInWork.diffObjekt = isDiffObjekt ? 1 : 0;

                var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(AppModel.Instance.allPositionInWork.endticks), -2);


                // vorgesehen für Positionen nach bedarf bei Anzahl 0,00 - Raus zu filtern!
                //List<LeistungInWorkWSO> leistungen = new List<LeistungInWorkWSO>();
                //foreach (var item in AppModel.Instance.allPositionInWork.leistungen)
                //{
                //    AppModel.Instance.allPositionInWork.leistungen = AppModel.Instance.allPositionInWork.leistungen
                //        .Where(_ => _.anzahl == "0,00").ToList();
                //}

                if (AppModel.Instance.allPositionInWork.leistungen != null)
                {
                    AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                    {
                        o.kategorien.ForEach(c =>
                        {
                            c.leistungen.ForEach(p =>
                            {
                                var foundPos = AppModel.Instance.allPositionInWork.leistungen.Find(lei => lei.id == p.id);
                                if (foundPos != null)
                                {
                                    foundPos.lastwork = lastWorkTicks;
                                    foundPos.workat = "";
                                    p.lastwork = lastWorkTicks;
                                    p.workat = "";
                                }
                            });
                        });
                    });

                    BuildingWSO.Save(AppModel.Instance, AppModel.Instance.LastBuilding);
                }

                LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionInWork); // Beendete Arbeiten in Stacklist für Upload
                // WICHTIG: Kein synchrones .Wait() mehr - blockiert den UI-Thread und kann dazu führen,
                // dass Android den nachfolgenden StartForeground()-Aufruf (Upload) nicht mehr rechtzeitig
                // registriert -> ForegroundServiceDidNotStartInTimeException.
                await Task.Delay(500);
                LeistungPackWSO.Delete(AppModel.Instance);// Aktive Arbeiten im customer aus Datenspeicher löschen
                

                if (AppModel.Instance.allPositionInWork != null
                && AppModel.Instance.allPositionInWork.ticket != null && !isBreakWorks)
                {
                    AppModel.Instance.allPositionInWork.ticket.status = 8;//In Arbeit
                    AppModel.Instance.allPositionInWork.ticket.besitzerstatus = 9;//pausiert
                    SetTicketStatusToReady(AppModel.Instance.allPositionInWork.ticket);
                }
                else if (AppModel.Instance.allPositionInWork != null
                && AppModel.Instance.allPositionInWork.ticket != null && isBreakWorks)
                {
                    AppModel.Instance.allPositionInWork.ticket.status = 4;//In Arbeit
                    AppModel.Instance.allPositionInWork.ticket.besitzerstatus = 2;//pausiert
                    SetTicketStatusToPausiert(AppModel.Instance.allPositionInWork.ticket);
                    isBreakWorks = false;
                }

                // touch_ReloadTickets(null, null);// Läd die Tickets neu, damit die Anzeige der Arbeiten aktualisiert wird

                AppModel.Instance.allPositionInWork = null;

                // Versuche direkt zu senden sonst von Stack!
                CheckAllSyncFromUpload(); //await SyncTicketPosition();

                // TicketInWork wieder zurück in TicketListview
                btn_PlanTabCTapped(null,null);

                // Dialog schliessen
                popupContainer_quest_endwork.IsVisible = false;

                ShowMainPage();
            }
        }




        public async void SetTicketStatusToReady(Ticket ticket)
        {
            if (ticket == null) return;
            var bt = new TicketBesitzerStatusUpload(ticket.id, (int)Ticket.TicketStatus.Abschliessen, (int)Ticket.BesitzerStatus.Erledigt);
            var statusResponse = await AppModel.Instance.Connections.SetTicketBesitzerStatus(bt);
            if (statusResponse != null && statusResponse.success)
            {
                ticket.status = (int)Ticket.TicketStatus.Abschliessen;
                ticket.besitzerstatus = (int)Ticket.BesitzerStatus.Erledigt;
            }
            else
            {
                // Kein Internet/Fehler: Statuswechsel für späteren Upload merken
                AppModel.Logger.Warn($"SetTicketStatusToReady: SetTicketBesitzerStatus failed for ticket {ticket.id} : {ticket.titel} --- {statusResponse?.message}");
                TicketBesitzerStatusUpload.ToUploadStack(bt);
                ticket.status = (int)Ticket.TicketStatus.Abschliessen;
                ticket.besitzerstatus = (int)Ticket.BesitzerStatus.Erledigt;
            }
            // Abgeschlossenes Ticket aus der bestehenden Ticketliste entfernen
            Ticket.UpdateTicketInResponseAfterLocalChange(ticket, removeFromList: true);
        }



        // Tab-Wechsel Event Handler
        private void OnTabBeschreibung_Clicked(object sender, EventArgs e)
        {
            ticket_footer_container.IsVisible = true;
            CollapseWichtigeInfo();
            SwitchToTab("beschreibung");
        }

        private void OnTabChat_Clicked(object sender, EventArgs e)
        {
            ticket_footer_container.IsVisible = false;
            CollapseWichtigeInfo();
            SwitchToTab("chat");
        }

        private void OnTabAuftragsArbeiten_Clicked(object sender, EventArgs e)
        {
            ticket_footer_container.IsVisible = true;
            CollapseWichtigeInfo();
            SwitchToTab("auftragsarbeiten");
        }

        private void SwitchToTab(string tabName)
        {
            try
            {
                // Alle Tabs ausblenden
                beschreibung_tab_content.IsVisible = false;
                chat_tab_content.IsVisible = false;
                auftragsarbeiten_tab_content.IsVisible = false;

                // Button-Styles zurücksetzen
                tab_beschreibung_btn.BackgroundColor = Color.FromArgb("#122446");
                tab_beschreibung_btn.TextColor = Color.FromArgb("#aaaaaa");
                tab_chat_btn.BackgroundColor = Color.FromArgb("#122446");
                tab_chat_btn.TextColor = Color.FromArgb("#aaaaaa");
                tab_auftragsarbeiten_btn.BackgroundColor = Color.FromArgb("#122446");
                tab_auftragsarbeiten_btn.TextColor = Color.FromArgb("#aaaaaa");

                // Gewählten Tab anzeigen und stylen
                switch (tabName.ToLower())
                {
                    case "beschreibung":
                        beschreibung_tab_content.IsVisible = true;
                        tab_beschreibung_btn.BackgroundColor = Color.FromArgb("#234567");
                        tab_beschreibung_btn.TextColor = Colors.White;
                        break;
                    case "chat":
                        chat_tab_content.IsVisible = true;
                        tab_chat_btn.BackgroundColor = Color.FromArgb("#234567");
                        tab_chat_btn.TextColor = Colors.White;
                        break;
                    case "auftragsarbeiten":
                        auftragsarbeiten_tab_content.IsVisible = true;
                        tab_auftragsarbeiten_btn.BackgroundColor = Color.FromArgb("#234567");
                        tab_auftragsarbeiten_btn.TextColor = Colors.White;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler beim Tab-Wechsel: {ex.Message}");
                AppModel.Logger?.Error(ex, "ERROR: SwitchToTab");
            }
        }


        private Ticket currentTicket = null;

        // Zur Laufzeit erzeugte Chat-Ansicht (wird je nach Kontext zwischen
        // chat_tab_content und frame_planConInWork_TicketChat umgehängt).
        private Grid ticketChatRootView;
        private ScrollView chatScrollView;
        private VerticalStackLayout editticket_vscroll;
        private Editor ticketMessageEditor;

        /// <summary>
        /// Erzeugt die Ticket-Chat-Ansicht (Verlauf + Eingabebereich) einmalig per Code
        /// und liefert die Wurzel-View. Bei mehrfachem Aufruf wird die bestehende Instanz
        /// zurückgegeben, damit sie zwischen Containern umgehängt werden kann.
        /// </summary>
        private Grid BuildTicketChatView()
        {
            if (ticketChatRootView != null)
            {
                return ticketChatRootView;
            }

            var root = new Grid
            {
                Margin = new Thickness(0),
                Padding = new Thickness(0),
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Star },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            // Chat-Verlauf
            editticket_vscroll = new VerticalStackLayout
            {
                Margin = new Thickness(0),
                Padding = new Thickness(0),
                HorizontalOptions = LayoutOptions.Fill,
                Spacing = 5,
                VerticalOptions = LayoutOptions.Start
            };

            chatScrollView = new ScrollView
            {
                Margin = new Thickness(0),
                Padding = new Thickness(8),
                BackgroundColor = Color.FromArgb("#333"),
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                Content = editticket_vscroll
            };
            Grid.SetRow(chatScrollView, 0);
            root.Children.Add(chatScrollView);

            // Eingabebereich
            var inputGrid = new Grid
            {
                Margin = new Thickness(0),
                Padding = new Thickness(0, 12, 0, 4),
                BackgroundColor = Color.FromArgb("#000000"),
                ColumnSpacing = 8,
                HorizontalOptions = LayoutOptions.Fill,
                RowSpacing = 0,
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };
            Grid.SetRow(inputGrid, 1);

            // Editor für neue Nachricht
            ticketMessageEditor = new Editor
            {
                Margin = new Thickness(5, 5),
                AutoSize = EditorAutoSizeOption.TextChanges,
                BackgroundColor = Colors.White,
                FontSize = 16,
                MaximumHeightRequest = 120,
                Placeholder = "Nachricht eingeben...",
                PlaceholderColor = Color.FromArgb("#999"),
                TextColor = Color.FromArgb("#000"),
                VerticalOptions = LayoutOptions.Center
            };
            var editorBorder = new Border
            {
                Padding = new Thickness(0),
                BackgroundColor = Colors.White,
                StrokeThickness = 0,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(20) },
                Content = ticketMessageEditor
            };
            Grid.SetRow(editorBorder, 0);
            Grid.SetColumn(editorBorder, 2);
            inputGrid.Children.Add(editorBorder);

            // Senden Button
            var sendButton = new ImageButton
            {
                BackgroundColor = Colors.Transparent,
                HeightRequest = 25,
                Source = "forward2_img.png",
                WidthRequest = 25
            };
            sendButton.Clicked += OnSendTicketMessage_Clicked;
            var sendBorder = new Border
            {
                Padding = new Thickness(0),
                BackgroundColor = Color.FromArgb("#159346"),
                HeightRequest = 40,
                StrokeThickness = 0,
                WidthRequest = 40,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(12.5) },
                Content = sendButton
            };
            Grid.SetRow(sendBorder, 0);
            Grid.SetColumn(sendBorder, 3);
            inputGrid.Children.Add(sendBorder);

            // Kamera Button
            var cameraButton = new ImageButton
            {
                Padding = new Thickness(8),
                BackgroundColor = Colors.Transparent,
                HeightRequest = 40,
                Source = "cam.png",
                WidthRequest = 40
            };
            cameraButton.Clicked += OnCameraButton_Tapped;
            var cameraBorder = new Border
            {
                Padding = new Thickness(0),
                BackgroundColor = Color.FromArgb("#357"),
                HeightRequest = 40,
                StrokeThickness = 0,
                WidthRequest = 40,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) },
                Content = cameraButton
            };

            // Galerie Button
            var galleryButton = new ImageButton
            {
                Padding = new Thickness(8),
                BackgroundColor = Colors.Transparent,
                HeightRequest = 40,
                Source = "attachment.png",
                WidthRequest = 40
            };
            galleryButton.Clicked += OnGalleryButton_Tapped;
            var galleryBorder = new Border
            {
                Padding = new Thickness(0),
                BackgroundColor = Color.FromArgb("#357"),
                HeightRequest = 40,
                StrokeThickness = 0,
                WidthRequest = 40,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) },
                Content = galleryButton
            };

            var imageButtonsStack = new HorizontalStackLayout
            {
                Margin = new Thickness(0, 0, 0, 0),
                Spacing = 5,
                Children = { cameraBorder, galleryBorder }
            };
            Grid.SetRow(imageButtonsStack, 0);
            Grid.SetColumn(imageButtonsStack, 0);
            inputGrid.Children.Add(imageButtonsStack);

            root.Children.Add(inputGrid);

            ticketChatRootView = root;
            return ticketChatRootView;
        }

        /// <summary>
        /// Hängt die (einmalig erzeugte) Ticket-Chat-Ansicht in den gewünschten Container ein
        /// und entfernt sie zuvor aus einem eventuellen anderen Container.
        /// </summary>
        private void AttachTicketChatView(Grid targetContainer)
        {
            var view = BuildTicketChatView();

            if (view.Parent is Grid currentParent && currentParent != targetContainer)
            {
                currentParent.Children.Remove(view);
            }

            if (!targetContainer.Children.Contains(view))
            {
                Grid.SetRow(view, 0);
                targetContainer.Children.Add(view);
            }
        }

        /// <summary>
        /// Lädt und zeigt den Ticket-Verlauf (Chat)
        /// </summary>
        /// <param name="ticket">Das anzuzeigende Ticket.</param>
        /// <param name="targetContainer">Container, in den die Chat-Ansicht eingehängt werden soll (Standard: chat_tab_content).</param>
        public async void LoadTicketChat(Ticket ticket, Grid targetContainer = null)
        {
            try
            {
                // Versuche den Ticket-Chat live vom Backend zu laden.
                // Ohne Netzverbindung (oder bei Fehler) wird einfach mit dem
                // übergebenen (lokal vorhandenen) Ticket weitergearbeitet.
                if (ticket != null)
                {
                    try
                    {
                        Ticket ti = await AppModel.Instance.Connections.GetTicket(ticket.id);
                        if (ti != null)
                        {
                            // Falls es sich um das aktuell in Arbeit befindliche Ticket handelt,
                            // AppModel.Instance.AllPositionInWork aktualisieren und speichern.
                            if (AppModel.Instance.allPositionInWork != null
                                && AppModel.Instance.allPositionInWork.ticket != null
                                && AppModel.Instance.allPositionInWork.ticket.id == ticket.id)
                            {
                                ticket.chats = ti.chats;
                                AppModel.Instance.allPositionInWork.ticket.chats = ti.chats;
                                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                            }
                        }
                    }
                    catch (Exception loadEx)
                    {
                        // KEIN NETZ oder Backend-Fehler: Mit vorhandenem Ticket weiterarbeiten.
                        AppModel.Logger?.Warn($"LoadTicketChat: Fehlgeschlagen, verwende vorhandenes Ticket. {loadEx.Message}");
                    }
                }

                currentTicket = ticket;

                AttachTicketChatView(targetContainer ?? chat_tab_content);
                editticket_vscroll.Children.Clear();

                if (ticket == null)
                {
                    return;
                }

                // Titel mit Ticket-ID setzen
                editticket_title_label.Text = $"TICKET #{ticket.id}";
                editticket_subtitle_label.Text = ticket.GetMobileTitel() ?? "";

                // Theme-abhängige Hintergrundfarben setzen
                SetThemeColors();

                // Tab 1: Beschreibung laden
                if (targetContainer != null)
                {
                    LoadTicketBeschreibungInWork(ticket);
                }
                else
                {
                    LoadTicketBeschreibung(ticket);
                }
                // Tab 2: Objekt/Auftrag laden
                LoadTicketObjektAuftrag(ticket);

                // Tab 4: Auftrags-Arbeiten (nur sichtbar, wenn ein Auftrag mit dem Ticket verkn\u00fcpft ist)
                tab_auftragsarbeiten_btn.IsVisible = true;// ticket.auftragid > 0;
                if (ticket.auftragid > 0)
                {
                    LoadTicketAuftragsArbeiten(ticket);
                }
                else
                {
                    LoadTicketOHNEAuftragsArbeiten(ticket);
                }

                // Tab 3: Chat-Verlauf laden
                if (ticket.chats != null)
                {
                    // Sortiere Nachrichten nach Datum
                    var sortedMessages = ticket.chats
                        .OrderBy(m => m.GetDateTime())
                        .ToList();

                    foreach (var message in sortedMessages)
                    {
                        AddChatMessageToUI(message);
                    }

                    // Scrolle zum Ende (neueste Nachricht)
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await Task.Delay(100);
                        if (chatScrollView != null)
                        {
                            await chatScrollView.ScrollToAsync(0, chatScrollView.ContentSize.Height, false);
                        }
                    });
                }

                // Standardmäßig Beschreibung-Tab anzeigen
                SwitchToTab("beschreibung");
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadTicketChat");
            }
        }

        /// <summary>
        /// Setzt Theme-abhängige Farben für UI-Elemente
        /// </summary>
        private void SetThemeColors()
        {
            try
            {
                bool isDarkMode = Application.Current?.RequestedTheme == AppTheme.Dark;
                Color backgroundColor = isDarkMode ? Color.FromArgb("#333333") : Color.FromArgb("#f5f5f5");

                // Setze Hintergrundfarben für Tabs
                if (beschreibung_tab_content != null)
                    beschreibung_tab_content.BackgroundColor = backgroundColor;

                if (ticket_beschreibung_webview != null)
                    ticket_beschreibung_webview.BackgroundColor = backgroundColor;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler beim Setzen der Theme-Farben: {ex.Message}");
            }
        }

        /// <summary>
        /// Lädt die Ticket-Beschreibung in den ersten Tab
        /// </summary>
        /// <summary>
        /// Baut den Objekt-/Auftrags-/Ticket-Details-Bereich als HTML, damit er direkt
        /// unterhalb der Ticketbeschreibung in derselben WebView dargestellt werden kann
        /// (statt als separate MAUI-Elemente, was zu viel ungenutztem Leerraum führte).
        /// </summary>
        private string BuildTicketDetailsHtml(Ticket ticket)
        {
            if (ticket == null)
                return string.Empty;

            var sb = new System.Text.StringBuilder();
            sb.Append("<hr style='border:none;border-top:1px solid #555;margin:16px 0;'/>");

            static string Esc(string s) => System.Net.WebUtility.HtmlEncode(s ?? string.Empty);

            void AppendSectionStart(string title, string titleColor)
            {
                sb.Append($"<div style='margin:0 0 14px 0;'>");
                sb.Append($"<div style='font-weight:bold;font-size:16px;color:{titleColor};margin-bottom:4px;'>{Esc(title)}</div>");
            }
            void AppendLine(string text, string color = "#ffffff", double size = 14)
            {
                sb.Append($"<div style='font-size:{size.ToString(System.Globalization.CultureInfo.InvariantCulture)}px;color:{color};margin:0 0 0 0;'>{Esc(text)}</div>");
            }
            void AppendSectionEnd() => sb.Append("</div>");

            // Objekt-Informationen
            if (ticket.objektid > 0)
            {
                AppendSectionStart("OBJEKT", "#2f94ed");
                //AppendLine($"Objekt-ID: {ticket.objektid}");

                if (ticket.objekt != null)
                {
                    //if (!string.IsNullOrWhiteSpace(ticket.objekt.objektnr))
                    //    AppendLine($"Objekt-Nr: {ticket.objekt.objektnr}");
                    if (!string.IsNullOrWhiteSpace(ticket.objekt.objektname))
                        AppendLine($"Objektname: {ticket.objekt.objektname}");
                    if (!string.IsNullOrWhiteSpace(ticket.objekt.adresse))
                        AppendLine(ticket.objekt.adresse);
                    if (!string.IsNullOrWhiteSpace(ticket.objekt.plz) || !string.IsNullOrWhiteSpace(ticket.objekt.ort))
                        AppendLine($"{ticket.objekt.plz} {ticket.objekt.ort}".Trim());
                }
                AppendSectionEnd();
            }

            // Auftrag-Informationen
            AppendSectionStart("AUFTRAG", "#2f94ed");
            if (ticket.auftragid > 0)
                AppendLine($"Auftrags-Nr.: {ticket.auftragid}");
            else
                AppendLine("Zu diesem Ticket gibt es keinen Auftrag.", "#aaaaaa");
            AppendSectionEnd();

            // Ticket-Details (Start, Ende, Priorität, Status, etc.)
            AppendSectionStart("TICKET-DETAILS", "#2f94ed");

            //if (long.TryParse(ticket.start, out long startTimestamp) && startTimestamp > 0)
            //{
            //    var startDate = DateTimeOffset.FromUnixTimeMilliseconds(startTimestamp).DateTime;
            //    AppendLine($"📅 Starten ab: {startDate:dd.MM.yyyy HH:mm}", "#ffffff", 14);
            //}
            //else
            //{
            //    AppendLine("📅 Starten ab: Ohne Zeitvorgabe", "#ff6b6b", 14);
            //}

            //if (long.TryParse(ticket.end, out long endTimestamp) && endTimestamp > 0)
            //{
            //    var endDate = DateTimeOffset.FromUnixTimeMilliseconds(endTimestamp).DateTime;
            //    AppendLine($"🏁 Fertig bis: {endDate:dd.MM.yyyy HH:mm}", "#ffffff", 14);
            //}
            //else
            //{
            //    AppendLine("🏁 Fertig bis: Ohne Zeitvorgabe", "#ff6b6b", 14);
            //}

            //string prioText = ticket.prio switch
            //{
            //    3 => "🔴 NOTFALL",
            //    2 => "🟠 HOCH",
            //    1 => "🟡 NORMAL",
            //    0 => "🟢 GERING",
            //    _ => "UNBEKANNT"
            //};
            //AppendLine($"Wichtigkeit: {prioText}");

            //string statusText = ticket.status switch
            //{
            //    1 => "Neu",
            //    2 => "Offen",
            //    4 => "In Arbeit",
            //    8 => "Abgeschlossen",
            //    9 => "Erledigt",
            //    _ => "Unbekannt"
            //};
            //AppendLine($"Status: {statusText}");

            //if (ticket.besitzer != null || !string.IsNullOrWhiteSpace(ticket.besitzername))
            //{
            //    string besitzerName = ticket.besitzername ?? ticket.besitzer?.name ?? "Nicht zugewiesen";
            //    AppendLine($"👤 Zugewiesener: {besitzerName}");

            //    if (ticket.besitzerstatus == -1)
            //        AppendLine("⚠️ Noch nicht geöffnet/gesehen", "#ff9800");
            //}
            //else
            //{
            //    AppendLine("Zugewiesener: Nicht zugewiesen");
            //}

            if (ticket.ersteller != null || !string.IsNullOrWhiteSpace(ticket.erstellername))
            {
                string erstellerName = ticket.erstellername ?? ticket.ersteller?.name ?? "Unbekannt";
                DateTime? createDate = null;
                if (long.TryParse(ticket.start, out long createTimestamp) && createTimestamp > 0)
                {
                    createDate = DateTimeOffset.FromUnixTimeMilliseconds(createTimestamp).DateTime;
                }
                string dateStr = createDate.HasValue ? $" ({createDate.Value:dd.MM.yyyy})" : "";
                AppendLine($"Ersteller: {erstellerName}{dateStr}");
            }

            AppendLine($"Typ: {(ticket.intern ? "Intern" : "Extern")}");

            AppendSectionEnd();

            return sb.ToString();
        }

        /// <summary>
        /// Workaround für ein Android-WebView-Rendering-Problem: Wenn eine WebView
        /// befüllt wird, während ihr Eltern-Container gerade erst sichtbar geworden
        /// (und daher noch nicht vollständig gemessen/layoutet) ist, bleibt die
        /// Darstellung leer, bis ein weiterer Layout-Durchlauf stattfindet (z.B. durch
        /// Tab-Wechsel ausgelöst). Diese Methode erzwingt mehrfach einen solchen
        /// Layout-/Sichtbarkeits-Durchlauf, sowohl auf der WebView selbst als auch auf
        /// dem umgebenden Tab-Container.
        /// </summary>
        private static async Task ForceWebViewRerenderAsync(WebView webView, VisualElement container)
        {
            if (webView == null)
                return;

            int[] delaysMs = { 30, 120, 300 };
            foreach (var delay in delaysMs)
            {
                await Task.Delay(delay);

                if (container != null && container.IsVisible)
                {
                    container.IsVisible = false;
                    container.IsVisible = true;
                }

                if (webView.IsVisible)
                {
                    webView.IsVisible = false;
                    webView.IsVisible = true;
                }
            }
        }

        private async void LoadTicketBeschreibung(Ticket ticket)
        {
            bool isDarkMode = Application.Current?.RequestedTheme == AppTheme.Dark;
            string backgroundColor = isDarkMode ? "#333333" : "#f5f5f5";
            try
            {
                if (ticket == null)
                {
                    AppModel.Logger?.Warn("LoadTicketBeschreibung: ticket is null");
                    return;
                }


                // WICHTIG: Prüfe ob WebView überhaupt existiert
                if (ticket_beschreibung_webview == null)
                {
                    AppModel.Logger?.Error("LoadTicketBeschreibung: ticket_beschreibung_webview is NULL!");
                    return;
                }


                // Lade Beschreibung (Base64 -> HTML/Text)
                string decodedText = Ticket.DecodeBase64RichText(ticket.GetMobileText());


                if (string.IsNullOrWhiteSpace(decodedText))
                {
                    decodedText = "<p>Keine Beschreibung vorhanden.</p>";
                }

                // Prüfe ob es vollständiges HTML ist
                bool isFullHtml = decodedText.TrimStart().StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase) ||
                                  decodedText.TrimStart().StartsWith("<html", StringComparison.OrdinalIgnoreCase);



                string finalHtml;
                if (isFullHtml)
                {
                    // Bereits vollständiges HTML - Details vor </body> einfügen (bzw. anhängen, falls kein </body> gefunden wird)
                    string detailsHtmlFull = BuildTicketDetailsHtml(ticket);
                    int bodyCloseIndex = decodedText.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
                    finalHtml = bodyCloseIndex >= 0
                        ? decodedText.Insert(bodyCloseIndex, detailsHtmlFull)
                        : decodedText + detailsHtmlFull;
                }
                else
                {
                    // Falls es HTML-Tags enthält, behalte sie; sonst wrap in <p>
                    string bodyContent = decodedText.Contains("<") ? decodedText : $"<p>{System.Net.WebUtility.HtmlEncode(decodedText)}</p>";
                    bodyContent += BuildTicketDetailsHtml(ticket);
                    finalHtml = $@"<!DOCTYPE html>
<html>
<head>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <meta charset='UTF-8'>
    <style>
        * {{
            -webkit-text-size-adjust: 100%;
        }}
        body {{ 
            background-color: {backgroundColor} !important; 
            color: #ffffff !important; 
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif; 
            padding: 15px;
            font-size: 15px;
            line-height: 1.6;
            margin: 0;
        }}
        p {{ 
            margin: 8px 0; 
        }}
        strong, b {{ 
            font-weight: bold; 
            color: #ffffff;
        }}
        em, i {{ 
            font-style: italic; 
        }}
        ul, ol {{ 
            margin: 10px 0; 
            padding-left: 25px; 
        }}
        li {{ 
            margin: 5px 0; 
        }}
        a {{ 
            color: #4da6ff; 
            pointer-events: none;
            text-decoration: none; 
        }}
        img {{ 
            max-width: 100%; 
            height: auto; 
        }}
    </style>
</head>
<body>
    {bodyContent}
</body>
</html>";
                }


                // Setze HTML direkt (OHNE BaseUrl - das war das iOS-Problem!)
                ticket_beschreibung_webview.Source = new HtmlWebViewSource { Html = finalHtml };

                // WORKAROUND: Beim allerersten Anzeigen rendert das WebView den Inhalt
                // manchmal nicht, solange noch kein Layout-Durchlauf mit sichtbarem Tab
                // stattgefunden hat (erst ein Tab-Wechsel löste bisher das Rendering aus).
                // Erzwinge daher mehrfach einen erneuten Layout-/Sichtbarkeits-Durchlauf,
                // sowohl auf der WebView selbst als auch auf dem umgebenden Tab-Container.
                await ForceWebViewRerenderAsync(ticket_beschreibung_webview, beschreibung_tab_content);

            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadTicketBeschreibung");
                Console.WriteLine($"Fehler: {ex.Message}");

                // Fallback bei Fehler
                if (ticket_beschreibung_webview != null)
                {
                    string errorHtml = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ background-color: {backgroundColor}; color: #ff6b6b; padding: 15px; font-family: sans-serif; }}
    </style>
</head>
<body>
    <p><strong>Fehler beim Laden:</strong></p>
    <p>{System.Net.WebUtility.HtmlEncode(ex.Message)}</p>
</body>
</html>";
                    ticket_beschreibung_webview.Source = new HtmlWebViewSource { Html = errorHtml };
                }
            }
        }

        private async void LoadTicketBeschreibungInWork(Ticket ticket)
        {
            bool isDarkMode = Application.Current?.RequestedTheme == AppTheme.Dark;
            string backgroundColor = isDarkMode ? "#333333" : "#f5f5f5";
            try
            {
                if (ticket == null)
                {
                    AppModel.Logger?.Warn("LoadTicketBeschreibung: ticket is null");
                    return;
                }


                // WICHTIG: Prüfe ob WebView überhaupt existiert
                if (ticket_beschreibung_webview == null)
                {
                    AppModel.Logger?.Error("LoadTicketBeschreibung: ticket_beschreibung_webview is NULL!");
                    return;
                }


                // Lade Beschreibung (Base64 -> HTML/Text)
                string decodedText = Ticket.DecodeBase64RichText(ticket.GetMobileText());


                if (string.IsNullOrWhiteSpace(decodedText))
                {
                    decodedText = "<p>Keine Beschreibung vorhanden.</p>";
                }

                // Prüfe ob es vollständiges HTML ist
                bool isFullHtml = decodedText.TrimStart().StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase) ||
                                  decodedText.TrimStart().StartsWith("<html", StringComparison.OrdinalIgnoreCase);



                string finalHtml;
                if (isFullHtml)
                {
                    // Bereits vollständiges HTML - Details vor </body> einfügen (bzw. anhängen, falls kein </body> gefunden wird)
                    string detailsHtmlFull = BuildTicketDetailsHtml(ticket);
                    int bodyCloseIndex = decodedText.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
                    finalHtml = bodyCloseIndex >= 0
                        ? decodedText.Insert(bodyCloseIndex, detailsHtmlFull)
                        : decodedText + detailsHtmlFull;
                }
                else
                {
                    // Falls es HTML-Tags enthält, behalte sie; sonst wrap in <p>
                    string bodyContent = decodedText.Contains("<") ? decodedText : $"<p>{System.Net.WebUtility.HtmlEncode(decodedText)}</p>";
                    bodyContent += BuildTicketDetailsHtml(ticket);
                    finalHtml = $@"<!DOCTYPE html>
<html>
<head>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <meta charset='UTF-8'>
    <style>
        * {{
            -webkit-text-size-adjust: 100%;
        }}
        body {{ 
            background-color: {backgroundColor} !important; 
            color: #ffffff !important; 
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif; 
            padding: 15px;
            font-size: 15px;
            line-height: 1.6;
            margin: 0;
        }}
        p {{ 
            margin: 8px 0; 
        }}
        strong, b {{ 
            font-weight: bold; 
            color: #ffffff;
        }}
        em, i {{ 
            font-style: italic; 
        }}
        ul, ol {{ 
            margin: 10px 0; 
            padding-left: 25px; 
        }}
        li {{ 
            margin: 5px 0; 
        }}
        a {{ 
            color: #4da6ff; 
            pointer-events: none;
            text-decoration: none; 
        }}
        img {{ 
            max-width: 100%; 
            height: auto; 
        }}
    </style>
</head>
<body>
    {bodyContent}
</body>
</html>";
                }


                // Setze HTML direkt (OHNE BaseUrl - das war das iOS-Problem!)
                ticket_beschreibung_webview_inwork.Source = new HtmlWebViewSource { Html = finalHtml };

                // Gleicher Rendering-Workaround wie bei ticket_beschreibung_webview.
                await ForceWebViewRerenderAsync(ticket_beschreibung_webview_inwork, null);

            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadTicketBeschreibung");
                Console.WriteLine($"Fehler: {ex.Message}");

                // Fallback bei Fehler
                if (ticket_beschreibung_webview_inwork != null)
                {
                    string errorHtml = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ background-color: {backgroundColor}; color: #ff6b6b; padding: 15px; font-family: sans-serif; }}
    </style>
</head>
<body>
    <p><strong>Fehler beim Laden:</strong></p>
    <p>{System.Net.WebUtility.HtmlEncode(ex.Message)}</p>
</body>
</html>";
                    ticket_beschreibung_webview_inwork.Source = new HtmlWebViewSource { Html = errorHtml };
                }
            }
        }

        private ScrollView wichtigeInfoScrollView = null;
        private Label wichtigeInfoChevronLabel = null;

        /// <summary>
        /// Klappt die "Wichtige Info"-Karte zu (z.B. beim Tab-Wechsel)
        /// </summary>
        private void CollapseWichtigeInfo()
        {
            if (wichtigeInfoScrollView != null && wichtigeInfoScrollView.IsVisible)
            {
                wichtigeInfoScrollView.IsVisible = false;
                if (wichtigeInfoChevronLabel != null)
                    wichtigeInfoChevronLabel.Text = "\u25BC"; // zu
            }
        }

        /// <summary>
        /// Erstellt/aktualisiert die Karte mit wichtigen Besitzer-Infos (max. 3 Zeilen, sonst scrollbar, auf-/zuklappbar)
        /// </summary>
        private void CreateTicketWichtigeInfoCard(Ticket ticket)
        {
            try
            {
                if (ticket_wichtigeinfo_container == null)
                    return;

                ticket_wichtigeinfo_container.Children.Clear();

                if (ticket == null || string.IsNullOrWhiteSpace(ticket.besitzerinfo))
                {
                    ticket_wichtigeinfo_container.IsVisible = false;
                    wichtigeInfoScrollView = null;
                    wichtigeInfoChevronLabel = null;
                    return;
                }

                var border = new Border
                {
                    BackgroundColor = Color.FromArgb("#ffeeaa"),
                    StrokeThickness = 0,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
                    Padding = new Thickness(12, 8)
                };

                var outerStack = new VerticalStackLayout { Spacing = 4 };

                // Kopfzeile mit Warn-Icon, Titel und Auf-/Zuklapp-Pfeil
                var headerGrid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    {
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        new ColumnDefinition { Width = GridLength.Auto }
                    }
                };

                var warnIcon = new Image
                {
                    Source = "warntriangleyellow.png",
                    HeightRequest = 20,
                    WidthRequest = 20,
                    Margin = new Thickness(0, 0, 6, 0),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Start,
                    Shadow = new Shadow
                    {
                        Brush = Colors.Black,
                        Opacity = 0.5f,
                        Radius = 4,
                        Offset = new Point(1, 1)
                    }
                };
                headerGrid.Add(warnIcon, 0, 0);

                var headerLabel = new Label
                {
                    Text = Services.LocalizationResourceManager.Instance["MainPage_ImportantInfo_Text"],
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#7a6400"),
                    VerticalOptions = LayoutOptions.Center
                };
                headerGrid.Add(headerLabel, 1, 0);

                var chevronLabel = new Label
                {
                    Text = "\u25B2", // ▲ (offen)
                    FontSize = 13,
                    TextColor = Color.FromArgb("#7a6400"),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.End
                };
                headerGrid.Add(chevronLabel, 2, 0);

                var infoLabel = new Label
                {
                    Text = ticket.besitzerinfo,
                    FontSize = 13,
                    TextColor = Color.FromArgb("#333333"),
                    LineBreakMode = LineBreakMode.WordWrap
                };

                // Max. 3 Zeilen sichtbar, danach scrollbar
                var scrollView = new ScrollView
                {
                    Orientation = ScrollOrientation.Vertical,
                    HeightRequest = infoLabel.FontSize * 1.3 * 4, // ~3 Zeilen
                    Content = infoLabel,
                    IsVisible = true
                };

                outerStack.Children.Add(headerGrid);
                outerStack.Children.Add(scrollView);
                border.Content = outerStack;

                wichtigeInfoScrollView = scrollView;
                wichtigeInfoChevronLabel = chevronLabel;

                // Standardmäßig geöffnet, per Tap auf die gesamte Karte zu-/aufklappbar
                EventHandler<TappedEventArgs> toggleHandler = (s, e) =>
                {
                    bool isOpen = scrollView.IsVisible;
                    scrollView.IsVisible = !isOpen;
                    chevronLabel.Text = isOpen ? "\u25BC" : "\u25B2"; // ▼ zu / ▲ offen
                };

                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += toggleHandler;
                border.GestureRecognizers.Add(tapGesture);

                // ScrollView/Label fangen Touches selbst ab, daher eigenen Recognizer hinzufügen
                var infoLabelTapGesture = new TapGestureRecognizer();
                infoLabelTapGesture.Tapped += toggleHandler;
                infoLabel.GestureRecognizers.Add(infoLabelTapGesture);

                ticket_wichtigeinfo_container.Children.Add(border);
                ticket_wichtigeinfo_container.IsVisible = true;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: CreateTicketWichtigeInfoCard");
            }
        }

        /// <summary>
        /// Erstellt die Ticket-Info-Karte (ähnlich wie TicketCard)
        /// </summary>
        private void CreateTicketInfoCard(Ticket ticket)
        {
            try
            {
                if (ticket_info_container == null || ticket == null)
                    return;

                ticket_info_container.Children.Clear();

                // Status-Farbe bestimmen
                string statusColor = Ticket.GetStatusColor(ticket);

                // Haupt-Border
                var border = new Border
                {
                    Margin = new Thickness(0),
                    Padding = new Thickness(0),
                    BackgroundColor = Color.FromArgb("#2a2a2a"),
                    StrokeThickness = 1,
                    Stroke = Color.FromArgb("#444444"),
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(5) }
                };

                var grid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    {
                        new ColumnDefinition { Width = GridLength.Auto }, // Status-Indikator (6px)
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, // Content
                        new ColumnDefinition { Width = GridLength.Auto } // Rechte Spalte (Prio/Zeit)
                    },
                    RowDefinitions = new RowDefinitionCollection
                    {
                        new RowDefinition { Height = GridLength.Auto }, // Titel
                        new RowDefinition { Height = GridLength.Auto }, // Info (Chat-Badge optional)
                        new RowDefinition { Height = GridLength.Auto }, // Start/End
                        new RowDefinition { Height = GridLength.Auto }  // Status
                    }
                };

                // Status-Indikator (genau am linken Rand, 6px breit, volle Höhe, abgerundete Ecken)
                var statusIndicator = new Border
                {
                    BackgroundColor = Color.FromArgb(statusColor),
                    WidthRequest = 6,
                    VerticalOptions = LayoutOptions.Fill,
                    HorizontalOptions = LayoutOptions.Start,
                    Margin = new Thickness(0),
                    StrokeThickness = 0,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle 
                    { 
                        CornerRadius = new CornerRadius(5, 0, 0, 5) // Nur linke Ecken abgerundet
                    }
                };
                grid.Add(statusIndicator, 0, 0);
                Grid.SetRowSpan(statusIndicator, 4);

                // Titel-Zeile mit ID vorne
                var titleStack = new HorizontalStackLayout
                {
                    Margin = new Thickness(12, 8, 8, 2),
                    Spacing = 8,
                    VerticalOptions = LayoutOptions.Center
                };

                // Ticket-ID Badge (blauer abgerundeter Hintergrund vor dem Titel)
                var idBadge = new Border
                {
                    BackgroundColor = Color.FromArgb("#0078d7"),
                    Padding = new Thickness(6, 3),
                    StrokeThickness = 0,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
                    VerticalOptions = LayoutOptions.Center,
                    Content = new Label
                    {
                        Text = $"#{ticket.id}",
                        FontSize = 11,
                        TextColor = Color.FromArgb("#ffffff"),
                        FontAttributes = FontAttributes.Bold
                    }
                };
                titleStack.Children.Add(idBadge);

                // Titel
                var titleLabel = new Label
                {
                    Text = ticket.GetMobileTitel() ?? Services.LocalizationResourceManager.Instance["MainPage_NoTitle_Text"],
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#ffffff"),
                    LineBreakMode = LineBreakMode.TailTruncation,
                    MaxLines = 2,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Fill
                };
                titleStack.HorizontalOptions = LayoutOptions.Fill;
                titleStack.Children.Add(titleLabel);

                grid.Add(titleStack, 1, 0);

                // Rechte Spalte: Prio oben, Zeit darunter
                var rightStack = new VerticalStackLayout
                {
                    Margin = new Thickness(0, 8, 8, 0),
                    Spacing = 5,
                    HorizontalOptions = LayoutOptions.End,
                    VerticalOptions = LayoutOptions.Start
                };

                // Priorität als Chip darstellen
                if (ticket.prio >= 0)
                {
                    string prioText;
                    string prioBackgroundColor;
                    string prioTextColor;

                    if (ticket.prio == 0)
                    {
                        prioText = "Gering";
                        prioBackgroundColor = "#4472C4";
                        prioTextColor = "#FFFFFF";
                    }
                    else if (ticket.prio == 1)
                    {
                        prioText = "Normal";
                        prioBackgroundColor = "#009900";
                        prioTextColor = "#ffffff";
                    }
                    else if (ticket.prio == 2)
                    {
                        prioText = "Hoch";
                        prioBackgroundColor = "#aa5500";
                        prioTextColor = "#FFFFFF";
                    }
                    else
                    {
                        prioText = "NOTFALL";
                        prioBackgroundColor = "#990000";
                        prioTextColor = "#FFFFFF";
                    }

                    var prioChip = new Border
                    {
                        BackgroundColor = Color.FromArgb(prioBackgroundColor),
                        Padding = new Thickness(8, 4),
                        StrokeThickness = 0,
                        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(4) },
                        HorizontalOptions = LayoutOptions.End,
                        Content = new Label
                        {
                            Text = prioText,
                            FontSize = 11,
                            TextColor = Color.FromArgb(prioTextColor),
                            FontAttributes = FontAttributes.Bold,
                            HorizontalOptions = LayoutOptions.Center,
                            VerticalOptions = LayoutOptions.Center
                        }
                    };
                    rightStack.Children.Add(prioChip);
                }

                // Zeitstempel unter der Prio
                DateTime.TryParse(ticket.updateat, out DateTime updateDate);
                var timeLabel = new Label
                {
                    Text = Ticket.FormatTicketTime(updateDate),
                    FontSize = 10,
                    TextColor = Color.FromArgb("#888888"),
                    HorizontalOptions = LayoutOptions.End
                };
                rightStack.Children.Add(timeLabel);

                grid.Add(rightStack, 2, 0);
                Grid.SetRowSpan(rightStack, 2);

                // Zeile 2: Status-Chip und Start/End-Zeiten
                var statusAndDatesStack = new HorizontalStackLayout
                {
                    Margin = new Thickness(12, 2, 8, 10),
                    Spacing = 12
                };

                // Status-Chip links
                var statusChip = new Border
                {
                    BackgroundColor = Color.FromArgb(statusColor),
                    Padding = new Thickness(8, 6,8,3),
                    HorizontalOptions = LayoutOptions.Start,
                    VerticalOptions = LayoutOptions.Start,
                    StrokeThickness = 0,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(4) },
                    Content = new Label
                    {
                        Text = Ticket.GetStatusText(ticket),
                        FontSize = 10,
                        TextColor = Color.FromArgb("#ffffff"),
                        FontAttributes = FontAttributes.Bold
                    }
                };
                statusAndDatesStack.Children.Add(statusChip);

                // Start/End-Zeiten vertikal
                var datesStack = new VerticalStackLayout
                {
                    Spacing = 6
                };

                // Start-Datum/Status (basierend auf ticket.startab)
                if (!string.IsNullOrEmpty(ticket.startab))
                {
                    string startValueText = "";
                    DateTime? startDateTime = null;

                    if (ticket.startab == "0")
                    {
                        startValueText = Services.LocalizationResourceManager.Instance["MainPage_NoInformation_Text"];
                    }
                    else if (ticket.startab == "-1")
                    {
                        startValueText = Services.LocalizationResourceManager.Instance["MainPage_Immediately_Text"];
                    }
                    else
                    {
                        // Datum aus ticket.startab verwenden (UTC -> Lokalzeit)
                        if (long.TryParse(ticket.startab, out long startValue) && startValue > 0)
                        {
                            startDateTime = DateTimeOffset.FromUnixTimeMilliseconds(startValue).ToLocalTime().DateTime;
                            startValueText = $"{startDateTime.Value:dd.MM.yyyy HH:mm}";
                        }
                    }

                    if (!string.IsNullOrEmpty(startValueText))
                    {
                        var startRowStack = new HorizontalStackLayout
                        {
                            Spacing = 8
                        };

                        var startLabel = new Label
                        {
                            FontSize = 14,
                            FormattedText = new FormattedString
                            {
                                Spans =
                                {
                                    new Span { Text = Services.LocalizationResourceManager.Instance["MainPage_Start_Label"], TextColor = Color.FromArgb("#ffffff"), FontAttributes = FontAttributes.Bold },
                                    new Span { Text = startValueText, TextColor = Color.FromArgb("#ffcc00"), FontAttributes = FontAttributes.Bold }
                                }
                            }
                        };
                        startRowStack.Children.Add(startLabel);

                        // Countdown bis zum Start (wenn in der Zukunft)
                        if (startDateTime.HasValue && startDateTime.Value > DateTime.Now)
                        {
                            var timeSpan = startDateTime.Value - DateTime.Now;
                            string countdownText = "";

                            if (timeSpan.TotalDays >= 1)
                            {
                                countdownText = string.Format(Services.LocalizationResourceManager.Instance["MainPage_CountdownDays_Format"], (int)timeSpan.TotalDays, timeSpan.TotalDays >= 2 ? Services.LocalizationResourceManager.Instance["MainPage_CountdownDaysPlural_Suffix"] : "");
                            }
                            else if (timeSpan.TotalHours >= 1)
                            {
                                countdownText = string.Format(Services.LocalizationResourceManager.Instance["MainPage_CountdownHours_Format"], (int)timeSpan.TotalHours);
                            }
                            else if (timeSpan.TotalMinutes >= 1)
                            {
                                countdownText = string.Format(Services.LocalizationResourceManager.Instance["MainPage_CountdownMinutes_Format"], (int)timeSpan.TotalMinutes);
                            }

                            if (!string.IsNullOrEmpty(countdownText))
                            {
                                var countdownLabel = new Label
                                {
                                    Text = countdownText,
                                    FontSize = 12,
                                    FontAttributes = FontAttributes.Bold,
                                    TextColor = Color.FromArgb("#88ff88"),
                                    VerticalOptions = LayoutOptions.Center
                                };
                                startRowStack.Children.Add(countdownLabel);
                            }
                        }

                        datesStack.Children.Add(startRowStack);
                    }
                }

                // End-Datum/Status (basierend auf ticket.endbis)
                if (!string.IsNullOrEmpty(ticket.endbis))
                {
                    string endValueText = "";

                    if (ticket.endbis == "0")
                    {
                        endValueText = Services.LocalizationResourceManager.Instance["MainPage_NoInformation_Text"];
                    }
                    else if (ticket.endbis == "-1")
                    {
                        endValueText = Services.LocalizationResourceManager.Instance["MainPage_Immediately_Text"];
                    }
                    else 
                    {
                        // Datum aus ticket.endbis verwenden (UTC -> Lokalzeit)
                        if (long.TryParse(ticket.endbis, out long endValue) && endValue > 0)
                        {
                            DateTime endDate = DateTimeOffset.FromUnixTimeMilliseconds(endValue).ToLocalTime().DateTime;
                            endValueText = $"{endDate:dd.MM.yyyy HH:mm}";
                        }
                    }

                    if (!string.IsNullOrEmpty(endValueText))
                    {
                        var endLabel = new Label
                        {
                            FontSize = 15,
                            FormattedText = new FormattedString
                            {
                                Spans =
                                {
                                    new Span { Text = Services.LocalizationResourceManager.Instance["MainPage_End_Label"], TextColor = Color.FromArgb("#ffffff"), FontAttributes = FontAttributes.Bold },
                                    new Span { Text = endValueText, TextColor = Color.FromArgb("#ffcc00"), FontAttributes = FontAttributes.Bold }
                                }
                            }
                        };
                        datesStack.Children.Add(endLabel);
                    }
                }

                // Nur hinzufügen, wenn mindestens ein Datum vorhanden ist
                if (datesStack.Children.Count > 0)
                {
                    statusAndDatesStack.Children.Add(datesStack);
                }

                // Nur hinzufügen, wenn Status oder Daten vorhanden sind
                if (statusAndDatesStack.Children.Count > 0)
                {
                    grid.Add(statusAndDatesStack, 1, 2);
                    Grid.SetColumnSpan(statusAndDatesStack, 2);
                }

                border.Content = grid;
                ticket_info_container.Children.Add(border);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: CreateTicketInfoCard");
            }
        }


        private void LoadTicketObjektAuftrag(Ticket ticket)
        {
            try
            {
                if (ticket == null)
                    return;

                // Erstelle Ticket-Info-Karte am Anfang des Details-Tabs
                CreateTicketInfoCard(ticket);

                // Zeige wichtige Besitzer-Info (max. 3 Zeilen, sonst scrollbar)
                CreateTicketWichtigeInfoCard(ticket);

                // HINWEIS: Objekt-/Auftrags-/Ticket-Details werden nicht mehr als separate
                // MAUI-Elemente dargestellt, sondern direkt als HTML unterhalb der
                // Ticketbeschreibung in der WebView eingebettet (siehe BuildTicketDetailsHtml).
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler beim Laden von Ticket-Details: {ex.Message}");
                AppModel.Logger?.Error(ex, "ERROR: LoadTicketObjektAuftrag");
            }
        }


        /// <summary>
        /// L\u00e4dt und zeigt die Kategorien/Leistungen (Arbeiten) des zum Ticket geh\u00f6renden Auftrags
        /// </summary>
        private void LoadTicketAuftragsArbeiten(Ticket ticket)
        {
            try
            {
                auftragsarbeiten_content.Children.Clear();

                if (ticket == null || ticket.auftragid <= 0)
                {
                    return;
                }

                AuftragWSO auftrag = null;
                foreach (var building in AppModel.Instance.AllBuildings)
                {
                    auftrag = building?.ArrayOfAuftrag?.Find(a => a.id == ticket.auftragid);
                    if (auftrag != null)
                        break;
                }
                
                if (auftrag == null)
                {
                    var noDataSection = CreateDetailSection(Services.LocalizationResourceManager.Instance["MainPage_NoData_Text"], "#999999");
                    noDataSection.Children.Add(CreateDetailLabel(string.Format(Services.LocalizationResourceManager.Instance["MainPage_OrderNotFound_Format"], ticket.auftragid)));
                    auftragsarbeiten_content.Children.Add(noDataSection);
                    ticket_noorderinfo_container.Children.Clear();
                    //Button btnRefreshTicket = new Button
                    //{
                    //    Margin = new Thickness(10, 10, 10, 10),
                    //    BackgroundColor = Color.FromArgb("#96242f"),
                    //    BorderWidth = 0,
                    //    CornerRadius = 0,
                    //    FontAttributes = FontAttributes.Bold,
                    //    HeightRequest = 40,
                    //    HorizontalOptions = LayoutOptions.Center,
                    //    ImageSource = "refresh.png",
                    //    Text = "Jetzt Auftrag Synchronisieren",
                    //    TextColor = Color.FromArgb("#fff")
                    //};
                    //btnRefreshTicket.Clicked += OnRefreshTicket_Clicked;
                    //ticket_noorderinfo_container.Children.Add(btnRefreshTicket);
                    //ticket_noorderinfo_container.IsVisible = true;
                    return;
                }
                else
                {
                    ticket_noorderinfo_container.Children.Clear();
                    ticket_noorderinfo_container.IsVisible = false;  // Sync-Button wieder ausblenden
                }

                var auftragSection = CreateDetailSection("AUFTRAG", "#2f94ed");
                auftragSection.Children.Add(CreateDetailLabel(auftrag.GetMobileText()));
                auftragsarbeiten_content.Children.Add(auftragSection);

                if (auftrag.kategorien == null || auftrag.kategorien.Count == 0)
                {
                    var noDataSection = CreateDetailSection(Services.LocalizationResourceManager.Instance["MainPage_NoWork_Text"], "#999999");
                    noDataSection.Children.Add(CreateDetailLabel(Services.LocalizationResourceManager.Instance["MainPage_NoCategoriesForOrder_Message"]));
                    auftragsarbeiten_content.Children.Add(noDataSection);
                    return;
                }

                foreach (var kategorie in auftrag.kategorien)
                {
                    var kategorieSection = CreateDetailSection(kategorie.GetMobileText() ?? "KATEGORIE", "#2f94ed");
                    var katCon = KategorieWSO.GetCategoryTodoCardViewTicket(kategorie, AppModel.Instance);

                    if (kategorie.leistungen != null && kategorie.leistungen.Count > 0)
                    {
                        foreach (var leistung in kategorie.leistungen)
                        {
                            bool inWork = false;
                            inWork = AppModel.Instance.allPositionInWork != null 
                                && AppModel.Instance.allPositionInWork.leistungen != null 
                                && AppModel.Instance.allPositionInWork.leistungen.Find(_ => _.id == leistung.id) != null;                                
                            katCon.Children.Add(LeistungWSO.GetPositionTodoCardViewTicket(leistung, AppModel.Instance, inWork));
                        }
                    }
                    else
                    {
                        katCon.Children.Add(CreateDetailLabel("Keine Arbeiten in dieser Kategorie."));
                    }

                    auftragsarbeiten_content.Children.Add(katCon);
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadTicketAuftragsArbeiten");
            }
        }

        private void LoadTicketOHNEAuftragsArbeiten(Ticket ticket)
        {
            try
            {
                auftragsarbeiten_content.Children.Clear();


                var auftragSection = CreateDetailSection("AUFTRAG", "#2f94ed");
                auftragSection.Children.Add(CreateDetailLabel("Zu diesem Ticket gibt es keinen Auftrag.", "#aaaaaa"));
                auftragsarbeiten_content.Children.Add(auftragSection);

                if (ticket == null || AppModel.Instance.allPositionInWork == null)
                    return;

                var section = CreateDetailSection("AUFGABE", "#2f94ed");
                auftragsarbeiten_content.Children.Add(section);

                auftragsarbeiten_content.Children.Add(
                    LeistungWSO.GetPositionTodoCardViewTicket(AppModel.Instance.allPositionInWork.ticketLeistung, AppModel.Instance, true)
                );
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: LoadTicketOHNEAuftragsArbeiten");
            }
        }


        private StackLayout CreateDetailSection(string title, string titleColor)
        {
            var section = new StackLayout
            {
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(15),
                //BackgroundColor = Color.FromArgb("#2a2a3a"),
                Spacing = 2
            };

            section.Children.Add(new Label
            {
                Text = title,
                FontAttributes = FontAttributes.Bold,
                FontSize = 16,
                TextColor = Color.FromArgb(titleColor)
            });

            return section;
        }

        private Label CreateDetailLabel(string text, string color = "#ffffff", double size = 14)
        {
            return new Label
            {
                Text = text.Replace("###"," : "),
                FontSize = size,
                TextColor = Color.FromArgb(color),
                Margin = new Thickness(0, 2, 0, 2)
            };
        }

        /// <summary>
        /// Entfernt HTML-Tags aus einem Richtext-String für die reine Textanzeige im Chat
        /// (z.B. "&lt;p&gt;hallo&lt;/p&gt;" -> "hallo")
        /// </summary>
        private static string StripHtmlTags(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return string.Empty;
            }

            try
            {
                string text = html;

                // Zeilenumbrüche für Block-/Break-Elemente erhalten
                text = System.Text.RegularExpressions.Regex.Replace(text, "<\\s*br\\s*/?\\s*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                text = System.Text.RegularExpressions.Regex.Replace(text, "<\\s*/\\s*p\\s*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                text = System.Text.RegularExpressions.Regex.Replace(text, "<\\s*/\\s*div\\s*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // Alle übrigen Tags entfernen
                text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", string.Empty);

                // Häufige HTML-Entities dekodieren
                text = System.Net.WebUtility.HtmlDecode(text);

                return text.Trim('\n', '\r', ' ');
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: StripHtmlTags");
                return html;
            }
        }

        /// <summary>
        /// Fügt eine Chat-Nachricht zur UI hinzu
        /// </summary>
        private void AddChatMessageToUI(TicketChat message)
        {
            try
            {
                // Bestimme ob die Nachricht vom aktuellen Benutzer ist
                int currentUserId = AppModel.Instance?.Person?.id ?? 0;
                bool isOwnMessage = message.personid == currentUserId;
                int c = 0;

                // Dekodiere Base64-kodierten Nachrichtentext
                string decodedText = Ticket.DecodeBase64RichText(message.t);
                c++;
                if (string.IsNullOrWhiteSpace(decodedText))
                {
                    return;
                }

                // Falls der Text HTML-kodiert vorliegt (z.B. "&lt;div&gt;&lt;/div&gt;"),
                // zuerst dekodieren, damit leere Divs auch in dieser Form erkannt werden
                decodedText = System.Net.WebUtility.HtmlDecode(decodedText);

                c++;
                // Entferne leere <div></div> bzw. <div>   </div> Elemente (auch mit Attributen),
                // da diese keinen sichtbaren Inhalt liefern und das ChatItem unnoetig aufblaehen
                decodedText = Regex.Replace(decodedText, @"<div[^>]*>\s*</div>", string.Empty,
                    RegexOptions.IgnoreCase);
                decodedText = decodedText.Trim();

                c++;
                if (string.IsNullOrWhiteSpace(decodedText))
                {
                    return;
                }

                // Prüfe ob die Nachricht Bild/Media-HTML enthält (dann WebView), sonst Richtext als reiner Text
                // Hinweis: Reiner Text wird von WrapAsRichText/DecodeBase64RichText immer in <div>/<p> eingepackt.
                // Daher darf das blosse Vorhandensein von <div> hier NICHT als "enthaelt HTML/Bild" gewertet werden,
                // sonst wuerde jede Nachricht (auch reiner Text) als WebView gerendert. Das hat zwei Nebenwirkungen:
                // 1) Die WebView faengt Touch-/Pan-Gesten ab, wodurch der umgebende ScrollView nicht mehr scrollt,
                //    sobald man direkt auf den Nachrichtentext tippt/zieht.
                // 2) Rohe Zeilenumbrueche (\n) werden von HTML nicht als <br> interpretiert und somit nicht angezeigt.
                // Deshalb wird nur noch bei echtem Bild-/Media-Inhalt eine WebView verwendet.
                bool containsHtml = !string.IsNullOrEmpty(decodedText) &&
                    (decodedText.Contains("<img") || decodedText.Contains("data:image"));
                // (decodedText.Contains("<img") || decodedText.Contains("<html") || decodedText.Contains("<div") || decodedText.Contains("data:image"));
                // Reiner Richtext (z.B. "<p>hallo</p>") wird für die Anzeige von HTML-Tags befreit,
                // damit keine rohen Tags im Chat sichtbar sind
                string plainDisplayText = containsHtml ? decodedText : StripHtmlTags(decodedText);

                // Chat-Bubble Container
                var messageContainer = new Grid
                {
                    Margin = new Thickness(0, 0, 0, 8),
                    HorizontalOptions = isOwnMessage ? LayoutOptions.End : LayoutOptions.Start,
                    WidthRequest = screenWidthDp * 0.75
                };

                // Wenn es eine eigene Nachricht mit Bild ist, füge Spalte für Delete-Button hinzu
                if (isOwnMessage && containsHtml)
                {
                    messageContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
                    messageContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = 40 });
                }

                // Chat-Bubble
                var messageBubble = new Border
                {
                    Padding = containsHtml ? new Thickness(4) : new Thickness(12, 8),
                    BackgroundColor = isOwnMessage ? Color.FromArgb("#DCF8C6") : Color.FromArgb("#FFFFFF"),
                    StrokeThickness = 0,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                    {
                        CornerRadius = new CornerRadius(
                            isOwnMessage ? 15 : 2,
                            isOwnMessage ? 2 : 15,
                            isOwnMessage ? 2 : 15,
                            15
                        )
                    },
                    Shadow = new Shadow
                    {
                        Brush = Colors.Black,
                        Opacity = 0.5f,
                        Radius = 4,
                        Offset = new Point(1, 1)
                    }
                };

                var messageContent = new VerticalStackLayout
                {
                    Spacing = 4
                };

                // Absender Name (nur bei fremden Nachrichten)
                if (!isOwnMessage)
                {
                    messageContent.Children.Add(new Label
                    {
                        Text = message.personname,
                        FontSize = 12,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#075E54")
                    });
                }

                // Nachrichteninhalt - Image fuer Bilder (nativ, blockiert kein Scrollen), Label fuer Text
                if (containsHtml)
                {
                    // Versuche, das Bild als natives Image-Control darzustellen statt per WebView.
                    // WebView faengt Touch-/Pan-Gesten nativ ab (fuer Zoom/Scroll der Webseite), wodurch
                    // der umgebende ScrollView nicht mehr scrollt, sobald man den Finger auf dem Bild hat.
                    // Ein normales Image-Control leitet Pan-Gesten dagegen korrekt an den ScrollView weiter.
                    string base64ImageData = null;
                    var imageMatch = Regex.Match(decodedText, @"data:image/[^;]+;base64,([^""'\s]+)", RegexOptions.IgnoreCase);
                    if (imageMatch.Success)
                    {
                        base64ImageData = imageMatch.Groups[1].Value;
                    }

                    if (!string.IsNullOrEmpty(base64ImageData))
                    {
                        try
                        {
                            byte[] imageBytes = Convert.FromBase64String(base64ImageData);
                            var chatImage = new Image
                            {
                                Source = ImageSource.FromStream(() => new MemoryStream(imageBytes)),
                                Aspect = Aspect.AspectFit,
                                HorizontalOptions = LayoutOptions.Fill,
                                MaximumHeightRequest = 300
                            };

                            var tapGesture = new TapGestureRecognizer();
                            tapGesture.Tapped += (s, e) => OnChatImageTapped(message);
                            chatImage.GestureRecognizers.Add(tapGesture);

                            messageContent.Children.Add(chatImage);
                        }
                        catch (Exception ex)
                        {
                            AppModel.Logger?.Error(ex, "ERROR: Chat-Bild konnte nicht aus Base64 geladen werden, Fallback auf WebView");
                            base64ImageData = null;
                        }
                    }

                    if (string.IsNullOrEmpty(base64ImageData))
                    {
                        // Fallback: kein (dekodierbares) Bild gefunden, z.B. sonstiges HTML -> WebView verwenden
                        var bgColor = isOwnMessage ? "#DCF8C6" : "#FFFFFF";
                        var htmlContent = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta name='viewport' content='width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no'>
                            <meta charset='UTF-8'>
                            <style>
                                body {{
                                    margin: 0;
                                    padding: 4px 8px 0 8px;
                                    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                                    font-size: 15px;
                                    color: #000000;
                                    background-color: {bgColor};
                                    overflow-x: hidden;
                                }}
                                img {{
                                    max-width: 100%;
                                    height: auto;
                                    display: block;
                                    border-radius: 8px;
                                    margin: 4px 0;
                                    cursor: pointer;
                                }}
                                p {{
                                    margin: 0;
                                    padding: 0;
                                    word-wrap: break-word;
                                }}
                            </style>
                        </head>
                        <body>
                            {decodedText}
                        </body>
                        </html>";

                        var webView = new WebView
                        {
                            HorizontalOptions = LayoutOptions.Fill,
                            VerticalOptions = LayoutOptions.Start,
                            BackgroundColor = Colors.Transparent,
                            MinimumHeightRequest = 20
                        };

                        webView.Source = new HtmlWebViewSource { Html = htmlContent };

                        webView.Navigated += async (s, e) =>
                        {
                            try
                            {
                                var heightResult = await webView.EvaluateJavaScriptAsync("document.body.scrollHeight");
                                if (double.TryParse(heightResult, System.Globalization.NumberStyles.Any,
                                    System.Globalization.CultureInfo.InvariantCulture, out double contentHeight)
                                    && contentHeight > 0)
                                {
                                    webView.HeightRequest = contentHeight;
                                }
                            }
                            catch (Exception ex)
                            {
                                AppModel.Logger?.Error(ex, "ERROR: WebView HeightRequest anpassen");
                            }
                        };

                        // Tap-Handler fuer Bildvorschau
                        var fallbackTapGesture = new TapGestureRecognizer();
                        fallbackTapGesture.Tapped += (s, e) => OnChatImageTapped(message);
                        webView.GestureRecognizers.Add(fallbackTapGesture);

                        messageContent.Children.Add(webView);
                    }
                }
                else
                {
                    // Normaler Text als Label (dekodiert, ohne HTML-Tags)
                    // InputTransparent sorgt dafuer, dass Touch-/Pan-Gesten (Scrollen) nicht vom Label
                    // abgefangen werden, auch wenn man direkt auf den Text draggt.
                    messageContent.Children.Add(new Label
                    {
                        Text = plainDisplayText,
                        FontSize = 15,
                        TextColor = Color.FromArgb("#000000"),
                        LineBreakMode = LineBreakMode.WordWrap,
                        InputTransparent = true
                    });
                }

                // Zeit
                var timeLabel = new Label
                {
                    Text = message.GetFormattedTime(),
                    FontSize = 11,
                    TextColor = Color.FromArgb("#667781"),
                    HorizontalOptions = LayoutOptions.End,
                    Margin = new Thickness(0, 2, 0, 0)
                };

                messageContent.Children.Add(timeLabel);

                messageBubble.Content = messageContent;

                // Füge Bubble zum Container hinzu
                if (isOwnMessage && containsHtml)
                {
                    Grid.SetColumn(messageBubble, 0);
                    messageContainer.Children.Add(messageBubble);

                    // Delete-Button für eigene Bilder
                    var deleteButton = new Button
                    {
                        BackgroundColor = Color.FromArgb("#99FF3B30"),
                        Padding = new Thickness(5),
                        Margin = new Thickness(4, 0, 0, 0),
                        VerticalOptions = LayoutOptions.Center,
                        CornerRadius = 9,
                        ImageSource = "trash.png",
                        HeightRequest = 28,
                        WidthRequest = 28                       
                    };
                    deleteButton.Clicked += async (s, e) => await OnDeleteChatMessage(message);

                    Grid.SetColumn(deleteButton, 1);
                    messageContainer.Children.Add(deleteButton);
                }
                else
                {
                    messageContainer.Children.Add(messageBubble);
                }

                editticket_vscroll.Children.Add(messageContainer);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: AddChatMessageToUI");
            }
        }

        /// <summary>
        /// Event Handler für das Senden einer neuen Nachricht
        /// </summary>
        private async void OnSendTicketMessage_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (currentTicket == null)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoTicketSelected_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                string messageText = ticketMessageEditor?.Text?.Trim();

                if (string.IsNullOrWhiteSpace(messageText))
                {
                    return;
                }

                // Hole aktuelle Benutzer-ID und Name
                int currentUserId = AppModel.Instance?.Person?.id ?? 0;
                string currentUserName = !string.IsNullOrEmpty(AppModel.Instance?.Person?.name)
                    ? $"{AppModel.Instance.Person.vorname} {AppModel.Instance.Person.name}".Trim()
                    : AppModel.Instance?.SettingModel?.SettingDTO?.LoginName ?? "Unbekannt";

                // Füge Nachricht zum Ticket hinzu
                currentTicket.AddChatMessage(currentUserId, currentUserName, messageText, "info", true);

                // Speichere Ticket
                Ticket.Save(currentTicket);

                // Füge Nachricht zur UI hinzu
                var newMessage = currentTicket.chats.Last();
                AddChatMessageToUI(newMessage);

                // Versuche die Nachricht direkt hochzuladen, ansonsten in den Upload-Stack legen
                await UploadTicketChatOrQueueAsync(newMessage, currentTicket);

                // Leere Editor
                if (ticketMessageEditor != null)
                {
                    ticketMessageEditor.Text = string.Empty;
                }

                // Scrolle zum Ende
                await Task.Delay(100);
                if (chatScrollView != null)
                {
                    await chatScrollView.ScrollToAsync(0, chatScrollView.ContentSize.Height, false);
                }

                // Verstecke Tastatur
                if (ticketMessageEditor != null)
                {
                    await ticketMessageEditor.HideKeyboardAsync(CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: OnSendTicketMessage_Clicked");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_MessageNotSent_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }

        private async void OnCameraButton_Tapped(object sender, EventArgs e)
        {
            try
            {
                if (currentTicket == null)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoTicketSelected_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                // Prüfe Kamera-Berechtigung
                var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.Camera>();
                    if (status != PermissionStatus.Granted)
                    {
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_PermissionRequired_Title"], Services.LocalizationResourceManager.Instance["MainPage_CameraPermissionDeniedSettings_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                        return;
                    }
                }

                // Prüfe ob Kamera verfügbar ist
                if (!MediaPicker.IsCaptureSupported)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_NotAvailable_Title"], Services.LocalizationResourceManager.Instance["MainPage_CameraNotAvailableOnDevice_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }


                var options = new MediaPickerOptions
                {
                    CompressionQuality = 75,
                    MaximumHeight = 1024,
                    MaximumWidth = 1024,
                    SelectionLimit = 1,
                    PreserveMetaData = true,
                    RotateImage = true
                };
#if !IOS
                options.RotateImage = true;
#endif

                var photo = await MediaPicker.CapturePhotoAsync(options);

                if (photo != null)
                {
                    await ProcessAndAddImageToChat(photo);
                }
            }
            catch (FeatureNotSupportedException fnsEx)
            {
                AppModel.Logger?.Error(fnsEx, "ERROR: OnCameraButton_Tapped - Feature not supported");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_NotSupported_Title"], Services.LocalizationResourceManager.Instance["MainPage_CameraNotSupported_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            catch (PermissionException pEx)
            {
                AppModel.Logger?.Error(pEx, "ERROR: OnCameraButton_Tapped - Permission error");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_PermissionRequired_Title"], Services.LocalizationResourceManager.Instance["MainPage_CameraPermissionNeeded_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: OnCameraButton_Tapped");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_PhotoCaptureFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }

        private async void OnGalleryButton_Tapped(object sender, EventArgs e)
        {
            try
            {
                if (currentTicket == null)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoTicketSelected_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                // Prüfe Foto-Berechtigung
                var status = await Permissions.CheckStatusAsync<Permissions.Photos>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.Photos>();
                    if (status != PermissionStatus.Granted)
                    {
                        await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_PermissionRequired_Title"], Services.LocalizationResourceManager.Instance["MainPage_PhotoPermissionDeniedSettings_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                        return;
                    }
                }

                var options = new MediaPickerOptions
                {
                    CompressionQuality = 75,
                    MaximumHeight = 1024,
                    MaximumWidth = 1024,
                    SelectionLimit = 1,
                    PreserveMetaData = true,
                    RotateImage = true
                };
#if !IOS
                options.RotateImage = true;
#endif
                // Foto aus Galerie auswählen
                var photos = await MediaPicker.PickPhotosAsync(options);
                //var photos = await iPMCloud.Mobile.Services.MediaPickerCompat.PickPhotosAsync(options);

                if (photos != null && photos.Any())
                {
                    await ProcessAndAddImageToChat(photos.First());
                }
            }
            catch (FeatureNotSupportedException fnsEx)
            {
                AppModel.Logger?.Error(fnsEx, "ERROR: OnGalleryButton_Tapped - Feature not supported");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_NotSupported_Title"], Services.LocalizationResourceManager.Instance["MainPage_GalleryNotSupported_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            catch (PermissionException pEx)
            {
                AppModel.Logger?.Error(pEx, "ERROR: OnGalleryButton_Tapped - Permission error");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_PermissionRequired_Title"], Services.LocalizationResourceManager.Instance["MainPage_PhotoPermissionNeeded_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: OnGalleryButton_Tapped");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_PhotoPickFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }

        private async Task ProcessAndAddImageToChat(FileResult photo)
        {
            try
            {
                if (photo == null)
                {
                    AppModel.Logger?.Warn("ProcessAndAddImageToChat called with null photo");
                    return;
                }

                // Zeige Loader
                ShowChatLoader();

                //AppModel.Logger?.Info($"ProcessAndAddImageToChat - Processing file: {photo.FileName}");

                // Hole aktuelle Benutzer-ID und Name
                int currentUserId = AppModel.Instance?.Person?.id ?? 0;
                string currentUserName = !string.IsNullOrEmpty(AppModel.Instance?.Person?.name)
                    ? $"{AppModel.Instance.Person.vorname} {AppModel.Instance.Person.name}".Trim()
                    : AppModel.Instance?.SettingModel?.SettingDTO?.LoginName ?? "Unbekannt";

                // Lade Bild in Byte-Array
                using var stream = await photo.OpenReadAsync();
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();

                //AppModel.Logger?.Info($"ProcessAndAddImageToChat - Image loaded, size: {imageBytes.Length} bytes");

                // Konvertiere zu Base64
                string base64Image = Convert.ToBase64String(imageBytes);
                string imageDataUrl = $"data:image/jpeg;base64,{base64Image}";

                // Erstelle Chat-Nachricht mit Bild
                string messageText = $"<img src=\"{imageDataUrl}\" style=\"max-width: 100%; border-radius: 8px;\" />";

                // Füge Nachricht zum Ticket hinzu
                currentTicket.AddChatMessage(currentUserId, currentUserName, messageText, "info", true);

                // Speichere Ticket
                Ticket.Save(currentTicket);

                // Füge Nachricht zur UI hinzu
                var newMessage = currentTicket.chats.Last();
                AddChatMessageToUI(newMessage);

                // Versuche das Bild direkt hochzuladen, ansonsten in den Upload-Stack legen
                await UploadTicketChatOrQueueAsync(newMessage, currentTicket);

                // Scrolle zum Ende
                await Task.Delay(100);
                if (chatScrollView != null)
                {
                    await chatScrollView.ScrollToAsync(0, chatScrollView.ContentSize.Height, false);
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ProcessAndAddImageToChat");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_ImageProcessingFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            finally
            {
                // Verstecke Loader
                HideChatLoader();
            }
        }

        /// <summary>
        /// Versucht einen TicketChat-Eintrag direkt hochzuladen. Schlägt der Upload wegen fehlender
        /// Internetverbindung oder eines Verbindungsabbruchs fehl, wird der Eintrag für einen
        /// späteren, automatischen Wiederholungsversuch auf den Upload-Stack gelegt.
        /// </summary>
        private async Task UploadTicketChatOrQueueAsync(TicketChat chat, Ticket owningTicket = null)
        {
            try
            {
                if (chat == null)
                {
                    return;
                }

                var response = await AppModel.Instance.Connections.AddTicketChat(chat);

                if (response != null && response.success)
                {
                    if (response.ticketchatid > 0)
                    {
                        chat.id = response.ticketchatid;
                    }
                }
                else
                {
                    TicketChat.ToUploadStack(chat);
                }

                Ticket.UpdateTicketInResponseAfterLocalChange(owningTicket);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: UploadTicketChatOrQueueAsync");
                TicketChat.ToUploadStack(chat);
            }
        }

        /// <summary>
        /// Zeigt den Loader-Overlay an
        /// </summary>
        private void ShowChatLoader()
        {
            try
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (loader_overlay != null)
                    {
                        loader_overlay.IsVisible = true;
                    }
                });
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ShowChatLoader");
            }
        }

        /// <summary>
        /// Versteckt den Loader-Overlay
        /// </summary>
        private void HideChatLoader()
        {
            try
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (loader_overlay != null)
                    {
                        loader_overlay.IsVisible = false;
                    }
                });
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: HideChatLoader");
            }
        }

        /// <summary>
        /// Zeigt Bildvorschau in einem skalierbaren Overlay
        /// </summary>
        private async void OnChatImageTapped(TicketChat message)
        {
            try
            {
                // Extrahiere Base64-Bild aus der Nachricht
                if (string.IsNullOrEmpty(message.t) || !message.t.Contains("data:image"))
                {
                    return;
                }

                // Zeige Bildvorschau-Overlay
                await ShowImagePreview(message.t);
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: OnChatImageTapped");
            }
        }

        /// <summary>
        /// Löscht eine Chat-Nachricht (nur eigene)
        /// </summary>
        private async Task OnDeleteChatMessage(TicketChat message)
        {
            try
            {
                int currentUserId = AppModel.Instance?.Person?.id ?? 0;
                if (message.personid != currentUserId)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_NotAllowed_Title"], Services.LocalizationResourceManager.Instance["MainPage_OwnMessagesOnly_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                bool confirm = await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ConfirmDelete_Title"], Services.LocalizationResourceManager.Instance["MainPage_ConfirmDeleteMessage_Message"], Services.LocalizationResourceManager.Instance["MainPage_Yes"], Services.LocalizationResourceManager.Instance["MainPage_No"]);
                if (!confirm)
                {
                    return;
                }

                // Löschen erfolgt direkt beim Backend (kein Upload-Stack). Schlägt es fehl,
                // wird der Benutzer informiert und kann es später erneut versuchen.
                bool deletedOnServer = false;
                try
                {
                    var response = await AppModel.Instance.Connections.DelTicketChat(message, message.id);
                    deletedOnServer = response != null && response.success;
                }
                catch (Exception ex)
                {
                    AppModel.Logger?.Error(ex, "ERROR: OnDeleteChatMessage - DelTicketChat");
                }

                if (!deletedOnServer)
                {
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_MessageDeleteFailedRetry_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                // Entferne Nachricht aus dem Ticket
                if (currentTicket?.chats != null && currentTicket.chats.Contains(message))
                {
                    currentTicket.chats.Remove(message);
                    Ticket.Save(currentTicket);

                    // Aktualisiere Chat-UI
                    ReloadChatMessages();

                    AppModel.Logger?.Info($"Chat message deleted: {message.id}");
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: OnDeleteChatMessage");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_MessageDeleteFailed_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }

        /// <summary>
        /// Lädt Chat-Nachrichten neu
        /// </summary>
        private void ReloadChatMessages()
        {
            try
            {
                if (currentTicket == null || editticket_vscroll == null)
                {
                    return;
                }

                // Lösche alte Nachrichten
                editticket_vscroll.Children.Clear();

                // Lade Nachrichten neu
                if (currentTicket.chats != null)
                {
                    var sortedMessages = currentTicket.chats
                        .OrderBy(m => m.GetDateTime())
                        .ToList();

                    foreach (var message in sortedMessages)
                    {
                        AddChatMessageToUI(message);
                    }

                    // Scrolle zum Ende
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await Task.Delay(100);
                        if (chatScrollView != null)
                        {
                            await chatScrollView.ScrollToAsync(0, chatScrollView.ContentSize.Height, false);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ReloadChatMessages");
            }
        }

        /// <summary>
        /// Zeigt Bild in einem skalierbaren Overlay
        /// </summary>
        private async Task ShowImagePreview(string htmlContent)
        {
            try
            {
                // Erstelle Overlay
                var imagePreviewOverlay = new AbsoluteLayout
                {
                    BackgroundColor = Color.FromArgb("#E6000000") // 90% Transparenz
                };

                // Close Button
                var closeButton = new Border
                {
                    BackgroundColor = Color.FromArgb("#FFFFFF"),
                    StrokeThickness = 0,
                    Padding = new Thickness(12),
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                    {
                        CornerRadius = 25
                    },
                    Content = new Label
                    {
                        Text = "✕",
                        FontSize = 24,
                        TextColor = Color.FromArgb("#000000"),
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    }
                };

                AbsoluteLayout.SetLayoutBounds(closeButton, new Rect(0.9, 0.05, 50, 50));
                AbsoluteLayout.SetLayoutFlags(closeButton, AbsoluteLayoutFlags.PositionProportional);

                // Bild WebView mit Zoom-Support
                var imageWebView = new WebView
                {
                    BackgroundColor = Colors.Transparent
                };

                var zoomableHtml = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta name='viewport' content='width=device-width, initial-scale=1.0, maximum-scale=5.0, user-scalable=yes'>
                        <style>
                            body {{
                                margin: 0;
                                padding: 0;
                                display: flex;
                                justify-content: center;
                                align-items: center;
                                min-height: 100vh;
                                background: transparent;
                                overflow: auto;
                            }}
                            img {{
                                max-width: 100%;
                                height: auto;
                                display: block;
                                border-radius: 8px;
                                box-shadow: 0 4px 20px rgba(0,0,0,0.3);
                            }}
                        </style>
                    </head>
                    <body>
                        {htmlContent}
                    </body>
                    </html>";

                imageWebView.Source = new HtmlWebViewSource { Html = zoomableHtml };

                AbsoluteLayout.SetLayoutBounds(imageWebView, new Rect(0, 0, 1, 1));
                AbsoluteLayout.SetLayoutFlags(imageWebView, AbsoluteLayoutFlags.All);

                imagePreviewOverlay.Children.Add(imageWebView);
                imagePreviewOverlay.Children.Add(closeButton);

                // Tap zum Schließen
                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += (s, e) =>
                {
                    if (this.Content is AbsoluteLayout mainLayout && mainLayout.Children.Contains(imagePreviewOverlay))
                    {
                        mainLayout.Children.Remove(imagePreviewOverlay);
                    }
                };
                closeButton.GestureRecognizers.Add(tapGesture);

                // Füge Overlay zu MainLayout hinzu
                if (this.Content is AbsoluteLayout layout)
                {
                    AbsoluteLayout.SetLayoutBounds(imagePreviewOverlay, new Rect(0, 0, 1, 1));
                    AbsoluteLayout.SetLayoutFlags(imagePreviewOverlay, AbsoluteLayoutFlags.All);
                    layout.Children.Add(imagePreviewOverlay);
                }

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error(ex, "ERROR: ShowImagePreview");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_ImagePreviewFailed_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }













        public void btn_MainMenuTapped(object sender, EventArgs e)
        {
            MainMenuTapped_Done(!panelContainer.IsVisible);
        }
        public async void MainMenuTapped_Done(bool visible)
        {
            if (!visible)
            {
                panelContainer.IsVisible = visible;
            }
            else
            {
                panelContainer.IsVisible = visible;
                SetAllSyncInViewState();
            }
        }

        public int SetAllSyncInViewState()
        {
            ShowDisconnected();
            var countAll = AppModel.Instance.GetOpenUploadsCount();
            //btn_regist.IsVisible = !(countAll > 0);
            btn_regist_info.IsVisible = countAll > 0;
            btn_settings_frame_count.IsVisible = countAll > 0;
            btn_StartPage_frame_count.IsVisible = countAll > 0;
            btn_settings_count.Text = "" + countAll;
            btn_StartPage_count.Text = "" + countAll;
            return countAll;
        }
        public void btn_BuildingScanTapped(object sender, EventArgs e)
        {
            ShowBuildingScanPage(false);
        }
        public void btn_BuildingNotScanTapped(object sender, EventArgs e)
        {
            ShowBuildingNotScanPage();
        }
        public void btn_back_BuildingScanTapped(object sender, EventArgs e)
        {
            ShowMainPage();
        }
        public void btn_back_BuildingOutScanTapped(object sender, EventArgs e)
        {
            ShowMainPage();
        }
        public void btn_done_BuildingOutScanTapped(object sender, EventArgs e)
        {
            popupContainer_quest_overtootherBuilding.IsVisible = false;

            // Zurücksetzten aller States für die Auswahl der Ausführungen
            AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
            ShowMainPage();
        }
        public void btn_back_BuildingOrderTapped(object sender, EventArgs e)
        {
            AppModel.Instance.LastSelectedOrder = null;
            ShowMainPage();
        }
        public void btn_back_OrderCategoryTapped(object sender, EventArgs e)
        {
            btn_back_inBuildingOrder_category_showall_txt.Text = Services.LocalizationResourceManager.Instance["MainPage_ShowAll_Text"];
            AppModel.Instance._showall_OrderCategory = false;
            AppModel.Instance.LastSelectedCategory = null;
            ShowOrderPage();
        }
        public void btn_back_CategoryPositionTapped(object sender, EventArgs e)
        {
            AppModel.Instance.LastSelectedPosition = null;
            ShowOrderCategoryPage(AppModel.Instance.LastSelectedOrder);
        }


        public async void btn_AuswahlAnzeigenTicket(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);
            if (panelShowSelectedPosTicket_Container.IsVisible)
            {
                if(AppModel.Instance.allSelectedPositionToWork != null && AppModel.Instance.allSelectedPositionToWork.Count > 0){
                    AppModel.Instance.allSelectedPositionToWork = new List<LeistungWSO>();
                }
                btn_showselected_pos_container2.IsVisible = false;
            }
            AuswahlAnzeigenTicketTapped_Done(!panelShowSelectedPosTicket_Container.IsVisible);

        }
        public async void AuswahlAnzeigenTicketTapped_Done(bool visible)
        {
            if (visible)
            {
                panelShowSelectedPosTicket_Container.IsVisible = visible;
                selectedPosListTicket_container.Children.Add(LeistungWSO.GetSelectedPositionListViewTicket(
                    AppModel.Instance, new Command<LeistungWSO>(RemoveSelectPositionFromToWork)));
                overlay.IsVisible = false;
                await Task.Delay(1);
            }
            else
            {
                panelShowSelectedPosTicket_Container.IsVisible = visible;
                selectedPosListTicket_container.Children.Clear();
                overlay.IsVisible = false;
                await Task.Delay(1);
            }
        }



        public async void btn_AuswahlAnzeigen(object sender, EventArgs e)
        {
            AuswahlAnzeigenTapped_Done(!panelShowSelectedPos_Container.IsVisible);
        }
        public async void AuswahlAnzeigenTapped_Done(bool visible)
        {
            if (visible)
            {
                panelShowSelectedPos_Container.IsVisible = visible;
                selectedPosList_container.Children.Add(LeistungWSO.GetSelectedPositionListView(
                    AppModel.Instance, new Command<LeistungWSO>(RemoveSelectPositionFromToWork),
                    new Command<ChangeSelectedMuellPos>(ChangeSelectedMuellPos)));
            }
            else
            {
                panelShowSelectedPos_Container.IsVisible = visible;
                selectedPosList_container.Children.Clear();
            }
        }
       
        
        
        public async void ChangeSelectedMuellPos(ChangeSelectedMuellPos obj)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            popupContainer_quest_changemuellpos.IsVisible = true;

            btn_quest_changemuellPos.GestureRecognizers.Clear();
            var tgr_quest_changemuellPos = new TapGestureRecognizer();
            tgr_quest_changemuellPos.Tapped += (object o, TappedEventArgs ev) => { ChangeSelectedMuellPosNow(obj, 1); };
            btn_quest_changemuellPos.GestureRecognizers.Add(tgr_quest_changemuellPos);

            btn_quest_changemuellpos_raus.GestureRecognizers.Clear();
            var tgr_quest_changemuellpos_raus = new TapGestureRecognizer();
            tgr_quest_changemuellpos_raus.Tapped += (object o, TappedEventArgs ev) => { ChangeSelectedMuellPosNow(obj, 0); };
            btn_quest_changemuellpos_raus.GestureRecognizers.Add(tgr_quest_changemuellpos_raus);

            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void ChangeSelectedMuellPosNow(ChangeSelectedMuellPos obj, int status)
        {
            // !!! Hier ist der Status INVERS   - rausstellen heist hier status = 0!
            obj.pos.inout.inout = status; //obj.pos.inout.inout == 1 ? 0 : 1;
            obj.img.Source = obj.pos.inout.inout == 0 ? "muell_out_tonne.png" : "muell_in.png";
            obj.img2.Source = obj.pos.inout.inout == 0 ? "muell_out.png" : "muell_in_tonne.png";
            obj.lb.Text = obj.pos.inout.inout == 0 ? "Ich werde RAUSSTELLEN" : "Ich werde REINSTELLEN";
            obj.lb.TextColor = Color.FromArgb(obj.pos.inout.inout == 0 ? "#dd0000" : "#00aa00");

            popupContainer_quest_changemuellpos.IsVisible = false;
        }


        public async void btn_AuswahlAnzeigen_Again(object sender, EventArgs e)
        {
            AuswahlAnzeigenTapped_Again_Done(!panelShowSelectedPos_Container.IsVisible);
        }
        public async void AuswahlAnzeigenTapped_Again_Done(bool visible)
        {
            if (visible)
            {
                panelShowSelectedPos_Container.IsVisible = visible;
                selectedPosList_container.Children.Add(LeistungWSO.GetSelectedPositionAgainListView(
                    new Command<LeistungWSO>(RemoveSelectPositionAgainFromToWork),
                    new Command<ChangeSelectedMuellPos>(ChangeSelectedMuellPos)));
            }
            else
            {
                panelShowSelectedPos_Container.IsVisible = visible;
                selectedPosList_container.Children.Clear();
            }
        }

        public async void StartSelectedTicketPos(object sender, EventArgs e)
        {
            if (AppModel.Instance.allSelectedPositionToWork.Count > 0)
            {
                StartSelectedPosFrom_TicketTapped_Done();
            }
            else
            {
                if (AppModel.Instance.allSelectedPositionAgainToWork.Count > 0)
                {
                    btn_startselectedwork.GestureRecognizers.Clear();
                    var tgr_btn_startselectedwork = new TapGestureRecognizer();
                    tgr_btn_startselectedwork.Tapped += StartselectedworkAgainTapped;
                    btn_startselectedwork.GestureRecognizers.Add(tgr_btn_startselectedwork);
                    btn_startselectedcancel.GestureRecognizers.Clear();
                    var tgr_btn_startselectedcancel = new TapGestureRecognizer();
                    tgr_btn_startselectedcancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_startwork.IsVisible = false; };
                    btn_startselectedcancel.GestureRecognizers.Add(tgr_btn_startselectedcancel);
                    btn_startselectedwork_text.Text = Services.LocalizationResourceManager.Instance["MainPage_ConfirmRebookSelection_Message"];
                    popupContainer_quest_startwork.IsVisible = true;
                    //StartSelectedPosAgainTapped_Done();
                }
            }
        }

        public async void StartSelectedPos(object sender, EventArgs e)
        {
            if (AppModel.Instance.allSelectedPositionToWork.Count > 0)
            {
                StartSelectedPosTapped_Done();
            }
            else
            {
                if (AppModel.Instance.allSelectedPositionAgainToWork.Count > 0)
                {
                    btn_startselectedwork.GestureRecognizers.Clear();
                    var tgr_btn_startselectedwork = new TapGestureRecognizer();
                    tgr_btn_startselectedwork.Tapped += StartselectedworkAgainTapped;
                    btn_startselectedwork.GestureRecognizers.Add(tgr_btn_startselectedwork);
                    btn_startselectedcancel.GestureRecognizers.Clear();
                    var tgr_btn_startselectedcancel = new TapGestureRecognizer();
                    tgr_btn_startselectedcancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_startwork.IsVisible = false; };
                    btn_startselectedcancel.GestureRecognizers.Add(tgr_btn_startselectedcancel);
                    btn_startselectedwork_text.Text = Services.LocalizationResourceManager.Instance["MainPage_ConfirmRebookSelection_Message"];
                    popupContainer_quest_startwork.IsVisible = true;
                    //StartSelectedPosAgainTapped_Done();
                }
            }
        }

        public async void StartSelectedPosTapped_Done(object sender = null, EventArgs e = null)
        {
            AuswahlAnzeigenTapped_Done(false);

            var isOthersAsProdukte = AppModel.Instance.allSelectedPositionToWork.Find(l => l.art != "Produkt");
            var onlyProdukte = isOthersAsProdukte == null;

            var geo = AppModel.Instance.LocationStr;
            string geoMessage = "";
            if (geo != null && geo.Length > 0)
            {
                geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                geo = geoMessage == "GPS OK" ? geo : null;
            }
            else
            {
                geo = null;
                geoMessage = "geo = null";
            }
            //AppModel.Logger.Info("Info: --------------- STARTE ARBEITEN => StartSelectedPosTapped_Done");
            //AppModel.Logger.Info("Info: Verwendete GPS (" + geoMessage + " - " + AppModel.Instance.LocationStr + ")");

            var latin = geo != null ? geo.Split(';')[0] : "";
            var lonin = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";

            AppModel.Instance.allPositionInWork = new LeistungPackWSO
            {
                latin = latin,
                lonin = lonin,
                messagein = geoMessage,
                preview = true,
                status = 0,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                startticks = DateTime.Now.Ticks,
                endticks = DateTime.Now.Ticks,
                personid = AppModel.Instance.Person.id,
            };

            AppModel.Instance.allPositionDirectWork = new LeistungPackWSO
            {
                latin = latin,
                lonin = lonin,
                messagein = geoMessage,
                latout = "",
                lonout = "",
                messageout = "",
                preview = false,
                status = 2,   // 0 = in Arbeit , 1 = Ausgesetzt , 2 = Fertig
                startticks = DateTime.Now.Ticks,
                endticks = DateTime.Now.Ticks,
                personid = AppModel.Instance.Person.id,
            };

            AppModel.Instance.allPositionDirectWork.endticks = AppModel.Instance.allPositionDirectWork.startticks;

            AppModel.Instance.allSelectedPositionToWork.ForEach(l =>
            {
                decimal anzahlValue = 1m;
                var rawProduktAnzahl = l.produktAnzahl?.Trim();

                if (!string.IsNullOrWhiteSpace(rawProduktAnzahl))
                {
                    if (decimal.TryParse(rawProduktAnzahl, NumberStyles.Number, CultureInfo.GetCultureInfo("de-DE"), out var deValue) && deValue > 0)
                    {
                        anzahlValue = deValue;
                    }
                    else if (decimal.TryParse(rawProduktAnzahl, NumberStyles.Number, CultureInfo.InvariantCulture, out var invariantValue) && invariantValue > 0)
                    {
                        anzahlValue = invariantValue;
                    }
                }

                var work = new LeistungInWorkWSO
                {
                    id = l.id,
                    gruppeid = l.gruppeid,
                    objektid = l.objektid,
                    auftragid = l.auftragid,
                    kategorieid = l.kategorieid,
                    anzahl = Utils.formatDEStr(anzahlValue),
                    bemerkungen = null,
                    inout = l.inout,
                };

                if ((l.type == "1" && l.art == "Leistung") || onlyProdukte)
                {
                    AppModel.Instance.allPositionDirectWork.leistungen.Add(work);
                }
                else
                {
                    AppModel.Instance.allPositionInWork.leistungen.Add(work);
                }
            });

            //var dummyLeistungInWork = new List<LeistungInWorkWSO>();
            if (AppModel.Instance.allPositionDirectWork.leistungen.Count > 0)
            {
                var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(AppModel.Instance.allPositionDirectWork.startticks), -2);
                AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                {
                    o.kategorien.ForEach(c =>
                    {
                        c.leistungen.ForEach(p =>
                        {
                            var foundPos = AppModel.Instance.allPositionDirectWork.leistungen.Find(lei => lei.id == p.id);
                            if (foundPos != null)
                            {
                                foundPos.lastwork = lastWorkTicks;
                                foundPos.workat = "";
                                p.lastwork = lastWorkTicks;
                                p.workat = "";
                                p.selected = false;
                                if (p.muell == 1 && p.inout != null)
                                {
                                    p.inout.inout = p.inout.inout == 1 ? 0 : 1;
                                    //dummyLeistungInWork.Add(foundPos);
                                }
                            }
                        });
                    });
                });

                List<LeistungInWorkWSO> newleis = new List<LeistungInWorkWSO>();
                AppModel.Instance.allPositionDirectWork.leistungen.ForEach(l =>
                {
                    newleis.Add(SetPlanPersonMobileToLeistungInWork(l));
                });
                AppModel.Instance.allPositionDirectWork.leistungen = newleis;

                BuildingWSO.Save(AppModel.Instance, AppModel.Instance.LastBuilding);
                LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionDirectWork);

                CheckAllSyncFromUpload(); //await SyncPosition();
                UpdateObjektPersonPlanMobileAfterUpload(AppModel.Instance.allPositionDirectWork);
            }
            // An dieser Stelle soll gewartet werden, bis alle Prozesse abgeschlossen sind, bevor die Seite zurückgesetzt wird.
            
            AppModel.Instance.allPositionDirectWork = null;

            if (AppModel.Instance.allPositionInWork.leistungen.Count > 0)
            {
                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                // Bei Start nur Previews!
                await SyncPosition(AppModel.Instance.allPositionInWork.preview);
            }
            else
            {
                AppModel.Instance.allPositionInWork = null;
            }

            // Zurücksetzten aller States für die Auswahl der Ausführungen
            AppModel.Instance.LastSelectedOrder = null;
            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;
            AppModel.Instance.allPositionInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionToWork = new List<LeistungWSO>();
            // alle selektionen und disabled zurücksetzen 
            AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                o.kategorien.ForEach(c =>
                {
                    c.leistungen.ForEach(l =>
                    {
                        l.selected = false;
                        l.disabled = false;
                    });
                });
            });

            ShowMainPage();
        }







        public async void StartselectedworkAgainTapped(object sender, EventArgs e)
        {
            popupContainer_quest_startwork.IsVisible = false;
            StartSelectedPosAgainTapped_Done();
        }
       
        /*
        public async void StartSelectedPosAgainTapped_Done_old(object sender = null, EventArgs e = null)
        {
            AuswahlAnzeigenTapped_Done(false);


            AppModel.Instance.allSelectedPositionAgainToWork.ForEach(l =>
            {
                var work = new LeistungInWorkWSO
                {
                    id = l.id,
                    gruppeid = l.gruppeid,
                    objektid = l.objektid,
                    auftragid = l.auftragid,
                    kategorieid = l.kategorieid,
                    anzahl = Utils.formatDEStr(decimal.Parse(l.produktAnzahl, CultureInfo.GetCultureInfo("de-DE")) > 0 ? decimal.Parse(l.produktAnzahl, CultureInfo.GetCultureInfo("de-DE")) : 1),
                    bemerkungen = null,
                    inout = l.inout,
                    again = 1,
                };
                AppModel.Instance.allPositionInWork.leistungen.Add(work);
            });
            var dummyLeistungInWork = new List<LeistungInWorkWSO>();

            if (AppModel.Instance.allPositionInWork.leistungen.Count > 0)
            {
                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                //CheckAllSyncFromUpload(); //SyncPositionAgain();
            }
            else
            {
                AppModel.Instance.allPositionInWork = null;
            }

            // Zurücksetzten aller States für die Auswahl der Ausführungen
            AppModel.Instance.LastSelectedOrder = null;
            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;
            AppModel.Instance.LastSelectedOrderAgain = null;
            AppModel.Instance.LastSelectedCategoryAgain = null;
            AppModel.Instance.LastSelectedPositionAgain = null;
            AppModel.Instance.allPositionInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionToWork = new List<LeistungWSO>();

            AppModel.Instance.allPositionAgainInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionAgainInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionAgainToWork = new List<LeistungWSO>();

            // alle selektionen und disabled zurücksetzen 
            AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                o.kategorien.ForEach(c =>
                {
                    c.leistungen.ForEach(l =>
                    {
                        l.selected = false;
                        l.disabled = false;
                        l.objekt = null;
                    });
                });
            });

            ShowMainPage();
        }
        */

        public async void StartSelectedPosAgainTapped_Done(object sender = null, EventArgs e = null)
        {
            AuswahlAnzeigenTapped_Done(false);

            AppModel.Instance.allSelectedPositionAgainToWork.ForEach(l =>
            {
                decimal anzahlValue = 1m;
                var rawProduktAnzahl = l.produktAnzahl?.Trim();

                if (!string.IsNullOrWhiteSpace(rawProduktAnzahl))
                {
                    if (decimal.TryParse(rawProduktAnzahl, NumberStyles.Number, CultureInfo.GetCultureInfo("de-DE"), out var deValue) && deValue > 0)
                    {
                        anzahlValue = deValue;
                    }
                    else if (decimal.TryParse(rawProduktAnzahl, NumberStyles.Number, CultureInfo.InvariantCulture, out var invariantValue) && invariantValue > 0)
                    {
                        anzahlValue = invariantValue;
                    }
                }

                var work = new LeistungInWorkWSO
                {
                    id = l.id,
                    gruppeid = l.gruppeid,
                    objektid = l.objektid,
                    auftragid = l.auftragid,
                    kategorieid = l.kategorieid,
                    anzahl = Utils.formatDEStr(anzahlValue),
                    bemerkungen = null,
                    inout = l.inout,
                    again = 1,
                };

                AppModel.Instance.allPositionInWork.leistungen.Add(work);
            });

            var dummyLeistungInWork = new List<LeistungInWorkWSO>();

            if (AppModel.Instance.allPositionInWork.leistungen.Count > 0)
            {
                LeistungPackWSO.Save(AppModel.Instance, AppModel.Instance.allPositionInWork);
                //CheckAllSyncFromUpload(); //SyncPositionAgain();
            }
            else
            {
                AppModel.Instance.allPositionInWork = null;
            }

            // Zurücksetzten aller States für die Auswahl der Ausführungen
            AppModel.Instance.LastSelectedOrder = null;
            AppModel.Instance.LastSelectedCategory = null;
            AppModel.Instance.LastSelectedPosition = null;
            AppModel.Instance.LastSelectedOrderAgain = null;
            AppModel.Instance.LastSelectedCategoryAgain = null;
            AppModel.Instance.LastSelectedPositionAgain = null;
            AppModel.Instance.allPositionInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionToWork = new List<LeistungWSO>();

            AppModel.Instance.allPositionAgainInShowingListView = new Dictionary<int, Border>();
            AppModel.Instance.allPositionAgainInShowingSmallListView = new Dictionary<int, SwipeView>();
            AppModel.Instance.allSelectedPositionAgainToWork = new List<LeistungWSO>();

            // alle selektionen und disabled zurücksetzen 
            AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
            {
                o.kategorien.ForEach(c =>
                {
                    c.leistungen.ForEach(l =>
                    {
                        l.selected = false;
                        l.disabled = false;
                        l.objekt = null;
                    });
                });
            });

            ShowMainPage();
        }



        // ClearLastBuilding
        public void btn_ClearLastBuildingTapped(object sender, EventArgs e)
        {
            if (AppModel.Instance.allPositionInWork != null && AppModel.Instance.allPositionInWork.leistungen != null 
                && AppModel.Instance.allPositionInWork.leistungen.Count > 0)
            {
                btn_quest_removeLastBuildingSave.GestureRecognizers.Clear();
                var tgr_save = new TapGestureRecognizer();
                tgr_save.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_removeLastBuilding.IsVisible = false; ShowRunningWorksView(); };
                tgr_save.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_removeLastBuilding.IsVisible = false; ShowRunningWorksView(); };
                btn_quest_removeLastBuildingSave.GestureRecognizers.Add(tgr_save);
                btn_quest_removeLastBuildingCancel.GestureRecognizers.Clear();
                var tgr_cancel = new TapGestureRecognizer();
                tgr_cancel.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_removeLastBuilding.IsVisible = false; };
                tgr_cancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_removeLastBuilding.IsVisible = false; };
                btn_quest_removeLastBuildingCancel.GestureRecognizers.Add(tgr_cancel);

                popupContainer_quest_removeLastBuilding.IsVisible = true;
            }
            else
            {
                // Zurücksetzten aller States für die Auswahl der Ausführungen
                AppModel.Instance.SetAllObjectAndValuesToNoSelectedBuilding();
                ShowMainPage();
            }
        }
        // ShowBuildingOrder List    
        public void btn_AuftraegeAuswaehlen(object sender, EventArgs e)
        {
            AuftraegeAuswaehlenView();
        }

        // ShowBuildingOrder List    
        public void btn_ShowRunningWorks(object sender, EventArgs e)
        {
            ShowRunningWorksView();
        }
        public void btn_RunningWorksBackTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }
        public void btn_RunningWorksOverTapped(object sender, EventArgs e)
        {
            // Dialog öffnen
            popupContainer_quest_endwork_titel.Text = Services.LocalizationResourceManager.Instance["MainPage_EndWork_Title"];
            popupContainer_quest_endwork_quest.Text = Services.LocalizationResourceManager.Instance["MainPage_ConfirmEndWork_Message"];
            popupContainer_quest_endwork_btn_endselectedwork.Text = Services.LocalizationResourceManager.Instance["MainPage_EndNow_Upper"];
            popupContainer_quest_endwork.IsVisible = true;
        }
        public void btn_RunningWorksOverPTapped(object sender, EventArgs e)
        {
            // Dialog öffnen PAUSIEREN
            popupContainer_quest_endwork_titel.Text = Services.LocalizationResourceManager.Instance["MainPage_PauseWork_Title"];
            popupContainer_quest_endwork_quest.Text = Services.LocalizationResourceManager.Instance["MainPage_ConfirmPauseWork_Message"];
            popupContainer_quest_endwork_btn_endselectedwork.Text = Services.LocalizationResourceManager.Instance["MainPage_PauseNow_Upper"];
            popupContainer_quest_endwork.IsVisible = true;
        }

        public bool isBreakWorks = false;
        public async void ScanRunningWorksOver(object sender, EventArgs e)
        {
            isBreakWorks = popupContainer_quest_endwork_titel.Text == Services.LocalizationResourceManager.Instance["MainPage_PauseWork_Title"];
            
            if (AppModel.Instance.AppControll.direktBuchenPos)
            {
                popupContainer_quest_endwork.IsVisible = false;
                MethodAfterOutScan();
            }
            else
            {
                popupContainer_quest_endwork.IsVisible = false;
                ShowBuildingOutScanPage();
            }
        }
        public async void SavesRunningWorksOver(bool isDiffObjekt)
        {
            bool isTicket = AppModel.Instance.allPositionInWork != null
                && AppModel.Instance.allPositionInWork.leistungen == null
                && AppModel.Instance.allPositionInWork.ticket != null;
            bool isTicketWithLeistungen = AppModel.Instance.allPositionInWork != null
                && AppModel.Instance.allPositionInWork.leistungen != null
                && AppModel.Instance.allPositionInWork.ticket != null;

            overlay.IsVisible = true;
            await Task.Delay(1);

            var geo = AppModel.Instance.LocationStr;
            string geoMessage = "";
            try
            {
                if (geo != null && geo.Length > 0)
                {
                    geoMessage = geo.Substring(0, 1) == "#" ? geo.Substring(1) : "GPS OK";
                    geo = geoMessage == "GPS OK" ? geo : null;
                }
                else
                {
                    geo = null;
                    geoMessage = "geo = null";
                }
            }
            catch (Exception) { }
            //AppModel.Logger.Info("Info: --------------- BEENDE ARBEITEN => SavesRunningWorksOver");
            //AppModel.Logger.Info("Info: Verwendete GPS (" + geoMessage + " - " + AppModel.Instance.LocationStr + ")");

            var latout = geo != null ? geo.Split(';')[0] : "";
            var lonout = geo != null ? (geo.Split(';').Length > 0 ? geo.Split(';')[1] : "") : "";


            if (AppModel.Instance.allPositionInWork == null)
            {
                popupContainer_quest_endwork.IsVisible = false;
                //await Task.Delay(1);
                //overlay.IsVisible = false;
                ShowMainPage();
            }
            else
            {
                AppModel.Instance.allPositionInWork.endticks = DateTime.Now.Ticks;
                AppModel.Instance.allPositionInWork.latout = latout;
                AppModel.Instance.allPositionInWork.lonout = lonout;
                AppModel.Instance.allPositionInWork.messageout = geoMessage;
                AppModel.Instance.allPositionInWork.preview = false;
                AppModel.Instance.allPositionInWork.status = 2;
                AppModel.Instance.allPositionInWork.personid = AppModel.Instance.Person.id;
                AppModel.Instance.allPositionInWork.diffObjekt = isDiffObjekt ? 1 : 0;

                var dummyLeistungInWork = new List<LeistungInWorkWSO>();
                var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(AppModel.Instance.allPositionInWork.endticks), -2);

                if (AppModel.Instance.allPositionInWork.leistungen != null)
                {
                    AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                    {
                        o.kategorien.ForEach(c =>
                        {
                            c.leistungen.ForEach(p =>
                            {
                                var foundPos = AppModel.Instance.allPositionInWork.leistungen.Find(lei => lei.id == p.id);
                                if (foundPos != null)
                                {
                                    foundPos.lastwork = lastWorkTicks;
                                    foundPos.workat = "";
                                    p.lastwork = lastWorkTicks;
                                    p.workat = "";
                                    if (p.muell == 1 && p.inout != null)
                                    {
                                        dummyLeistungInWork.Add(foundPos);
                                    }
                                }
                            });
                        });
                    });


                    List<LeistungInWorkWSO> newleis = new List<LeistungInWorkWSO>();
                    AppModel.Instance.allPositionInWork.leistungen.ForEach(l =>
                    {
                        newleis.Add(SetPlanPersonMobileToLeistungInWork(l));
                    });
                    AppModel.Instance.allPositionInWork.leistungen = newleis;
                }

                BuildingWSO.Save(AppModel.Instance, AppModel.Instance.LastBuilding);
                LeistungPackWSO.ToUploadStack(AppModel.Instance, AppModel.Instance.allPositionInWork); // Beendete Arbeiten in Stacklist für Upload
                LeistungPackWSO.Delete(AppModel.Instance);// Aktive Arbeiten im Vustomer aus Datenspeicher löschen
                if (AppModel.Instance.allPositionInWork.leistungen != null)
                {
                    UpdatePersonPlanMobile(AppModel.Instance.allPositionInWork);
                }
                else
                {
                    touch_ReloadTickets(null, null);// Läd die Tickets neu, damit die Anzeige der Arbeiten aktualisiert wird
                }

                AppModel.Instance.allPositionInWork = null;

                if (dummyLeistungInWork.Count > 0)
                {
                    AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                    {
                        o.kategorien.ForEach(c =>
                        {
                            LeistungInWorkWSO foundPos = null;
                            c.leistungen.ForEach(p =>
                            {
                                foundPos = dummyLeistungInWork.Find(lei => lei.id == p.id);
                                if (foundPos != null)
                                {
                                    if (p.muell == 1 && p.inout != null)
                                    {
                                        p.inout.inout = p.inout.inout == 1 ? 0 : 1;
                                    }
                                }
                            });
                        });
                    });
                    BuildingWSO.Save(AppModel.Instance, AppModel.Instance.LastBuilding);
                }
                dummyLeistungInWork = null;

                // Versuche direkt zu senden sonst von Stack!
                CheckAllSyncFromUpload(); //SyncPosition();

                // Dialog schliessen
                popupContainer_quest_endwork.IsVisible = false;

                //await Task.Delay(1);
                //overlay.IsVisible = false;
                ShowMainPage();
            }
        }

        public LeistungInWorkWSO SetPlanPersonMobileToLeistungInWork(LeistungInWorkWSO lei)
        {
            if (!AppModel.Instance.AppControll.showObjektPlans) { return lei; }
            PlanPersonMobile ppm = null;
            List<PlanPersonMobile> ppms = new List<PlanPersonMobile>(); ;
            if (AppModel.Instance.PlanResponse != null && AppModel.Instance.PlanResponse.planweek != null && AppModel.Instance.PlanResponse.planweek.days != null)
            {
                AppModel.Instance.PlanResponse.planweek.days.ForEach(day =>
                {
                    day.ForEach(item =>
                    {
                        if (item.haswork == 0 && item.muelltoid > 0 && !String.IsNullOrWhiteSpace(item.info))
                        {
                            string[] all = item.info.Split('#');
                            var leiid = Int32.Parse(all[3]);
                            if (leiid == lei.id)
                            {
                                ppms.Add(item);
                            }
                        }
                    });
                });
            }
            if (ppms.Count > 0)
            {
                var daynow = (int)DateTime.Now.DayOfWeek;
                List<PlanPersonMobile> ppmsVorherHeute = new List<PlanPersonMobile>();
                List<PlanPersonMobile> ppmsZukunft = new List<PlanPersonMobile>();
                if (daynow == 0)
                {
                    ppmsVorherHeute = ppms.Where(i => i.day > -1 && i.day < 7).OrderByDescending(i => i.day).ToList();
                }
                else
                {
                    ppmsVorherHeute = ppms.Where(i => i.day > 0 && i.day <= daynow).OrderByDescending(i => i.day).ToList();
                    ppmsZukunft = ppms.Where(i => i.day == 0 || i.day > daynow).OrderBy(i => i.day).ToList();
                }
                if (ppmsVorherHeute != null && ppmsVorherHeute.Count > 0)
                {
                    ppm = ppmsVorherHeute[0];
                }
                else
                {
                    if (ppmsZukunft != null && ppmsZukunft.Count > 0)
                    {
                        ppm = ppmsZukunft[0];
                    }
                }
            }
            lei.ppm = ppm;
            return lei;
        }

        public void UpdateObjektPersonPlanMobileAfterUpload(LeistungPackWSO pack)
        {
            if (!AppModel.Instance.AppControll.showObjektPlans) { return; }
            if (AppModel.Instance.PlanResponse.selectedPerson != null)
            {
                ReloadPlanData(0);
            }
            else
            {
                Update_PlanTabs((int)DateTime.Now.DayOfWeek);
            }
            return;
        }




        public void UpdatePersonPlanMobile(LeistungPackWSO pack)
        {
            if (AppModel.Instance.PlanResponse.selectedPerson != null)
            {
                ReloadPlanData(0);
            }
            else
            {
                Update_PlanTabs((int)DateTime.Now.DayOfWeek);
            }
            return;

            /*
            if (pack.leistungen != null && pack.leistungen.Count > 0)
            {
                Int32 objektid = 0;
                List<string> katNames = new List<string>();
                BuildingWSO building = null;


                List<PlanPersonMobile> muellOPWM = new List<PlanPersonMobile>();
                List<PlanPersonMobile> foundMuellOPWM = new List<PlanPersonMobile>();
                //var muellObjbPlanWeekMobile = null;// AppModel.Instance.PlanResponse.week.Where(p => p.day > -1 && p.katname.Contains("#")).ToList();
                //muellObjbPlanWeekMobile.ForEach(p => {
                //    var a = p.katname.Split('#');
                //    if (a.Length > 2)
                //    {
                //        p.leiid = Int32.Parse(a[3]);
                //        muellOPWM.Add(p);

                //    }
                //});
                List<LeistungInWorkWSO> holdLeiIds = new List<LeistungInWorkWSO>();
                pack.leistungen.ForEach(l =>
                {
                    var muellLeiFound = muellOPWM.Find(o => o.leiid == l.id);
                    if (muellLeiFound == null)
                    {
                        holdLeiIds.Add(l);
                    }
                    else
                    {
                        foundMuellOPWM.Add(muellLeiFound);
                    }
                });

                var today = (int)DateTime.Now.DayOfWeek;

                if (foundMuellOPWM.Count > 0)
                {
                    foundMuellOPWM.ForEach(p =>{
                        int haswork = 1;
                        if (p.muelltoid > 0)
                        {
                            string[] all = p.info.Split('#');
                            string name = all[0];
                            string col = all[1];
                            string statem = all[2];
                            string leiid = all[3];
                            if (statem == "3")
                            {
                                statem = "2";
                                haswork = 0;
                                p.info = name + "#" + col + "#2#" + leiid; ;
                            }
                        }
                        p.haswork = haswork;
                        p.lastwork = new DateTime(pack.endticks).ToString("dd.MM.yyyy - HH:mm");
                        p.lastworker = AppModel.Instance.Person.vorname + " " + AppModel.Instance.Person.name;
                    });
                    ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);
                }

                pack.leistungen = holdLeiIds;

                if (pack.leistungen.Count > 0)
                { //Leistungen waren nur Müllpositionen 

                    pack.leistungen.ForEach(l =>
                    {
                        objektid = l.objektid;
                        if (building == null)
                        {
                            building = BuildingWSO.LoadBuilding(AppModel.Instance, objektid);
                        }
                        building.ArrayOfAuftrag.ForEach(b =>
                        {
                            b.kategorien.ForEach(k =>
                            {
                                if (k.id == l.kategorieid)
                                {
                                    katNames.Add(k.titel);
                                }
                            });
                        });
                    });

                    // Geleistete Arbeiten abhacken von PlanListe Today
                    // gib alle Plans die von Heute oder vorher die nch nicht bearbeitet wurden von diesem Objekt zurück incl. Kategorie(NachBedarf)
                    List<PlanPersonMobile> plans = new List<PlanPersonMobile>();
                    List<PlanPersonMobile> sendplans = new List<PlanPersonMobile>();
                    if (AppModel.Instance.PlanResponse.planweek != null)
                    {
                        //if (today == 0)// Sonntag 
                        //{
                        //    plans = AppModel.Instance.PlanResponse.week.FindAll(p => p.objektid == objektid && p.haswork == 0);
                        //}
                        //else
                        //{
                        //    plans = AppModel.Instance.PlanResponse.week.FindAll(p => p.objektid == objektid && p.day != 0 && p.day <= today && p.haswork == 0);
                        //}
                    }
                    else { plans = null; }

                    if (plans != null && plans.Count > 0)
                    {
                        plans.ForEach(p =>
                        {
                            int haswork = 1;
                            string newkatname = "";
                            if (p.muelltoid > 0)
                            {
                                var lei = BuildingWSO.FindLeistung(p.leiid);
                                var katTitel = BuildingWSO.FindKategorieName(lei.kategorieid);
                                if (katNames.Contains(katTitel))
                                {
                                    string[] all = p.info.Split('#');
                                    string name = all[0];
                                    string col = all[1];
                                    string statem = all[2];
                                    string leiid = all[3];
                                    if (statem == "3")
                                    {
                                        statem = "2";
                                        haswork = 0;
                                        newkatname = name + "#" + col + "#2#" + leiid;
                                        p.info = newkatname;
                                    }
                                    p.haswork = haswork;
                                    p.lastwork = DateTime.Now.ToString("dd.MM.yyyy - HH:mm");
                                    p.lastworker = AppModel.Instance.Person.vorname + " " + AppModel.Instance.Person.name;
                                }
                            }
                            else
                            {
                                if (p.day > -1)
                                {
                                    p.haswork = haswork;
                                    p.lastwork = new DateTime(AppModel.Instance.allPositionInWork.endticks).ToString("dd.MM.yyyy - HH:mm");
                                    p.lastworker = AppModel.Instance.Person.vorname + " " + AppModel.Instance.Person.name;
                                }
                                else
                                {
                                    // Kategorien nach Bedarf prüfen ob hier gearbeitet wurde
                                    if (katNames.IndexOf(p.katname) > -1)
                                    {
                                        p.haswork = haswork;
                                        p.lastwork = DateTime.Now.ToString("dd.MM.yyyy - HH:mm");
                                        p.lastworker = AppModel.Instance.Person.vorname + " " + AppModel.Instance.Person.name;
                                    }
                                }
                            }
                        });
                        ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);
                    }
                }

                if (AppModel.Instance.PlanResponse.selectedPerson != null)
                {
                    ReloadPlanData();
                }
                else
                {
                    Update_PlanTabs(today);
                }
            }
        */
        }



        public void ShowSendLog(object sender, EventArgs e)
        {
            double w = screenWidthDp;
            double h = screenHeightDp;
            popupContainer_container_sendlog.WidthRequest = w - 40;
            //popupContainer_container_sendlog.Margin = new Thickness(0,100,0,0);
            btn_sendlogtosupport.GestureRecognizers.Clear();
            var tgr_over = new TapGestureRecognizer();
            tgr_over.Tapped -= btn_nlogsendTapped;
            tgr_over.Tapped += btn_nlogsendTapped;
            btn_sendlogtosupport.GestureRecognizers.Add(tgr_over);

            btn_cancellogtosupport.GestureRecognizers.Clear();
            var tgr_cancel = new TapGestureRecognizer();
            tgr_cancel.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_sendlog.IsVisible = false; };
            tgr_cancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_sendlog.IsVisible = false; };
            btn_cancellogtosupport.GestureRecognizers.Add(tgr_cancel);

            // Dialog öffnen
            popupContainer_quest_sendlog.IsVisible = true;
        }
        public void ShowSendLog_fail()
        {
            double w = screenWidthDp;
            double h = screenHeightDp;
            popupContainer_container_sendlog_fail.WidthRequest = w - 40;
            //popupContainer_container_sendlog.Margin = new Thickness(0,100,0,0);
            btn_cancellogtosupport_fail.GestureRecognizers.Clear();
            var tgr_cancel = new TapGestureRecognizer();
            tgr_cancel.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_sendlog_fail.IsVisible = false; };
            tgr_cancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_sendlog_fail.IsVisible = false; };
            btn_cancellogtosupport_fail.GestureRecognizers.Add(tgr_cancel);

            // Dialog öffnen
            popupContainer_quest_sendlog_fail.IsVisible = true;
        }
        public async void btn_nlogsendTapped(object sender, EventArgs e)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            popupContainer_quest_sendlog.IsVisible = false;
            await Task.Delay(1);

            var ok = AppModel.Instance.SendLogZipFile();
            await Task.Delay(2000);
            if (ok)
            {
                overlay.IsVisible = false;
            }
            else
            {
                await Task.Delay(1);
                overlay.IsVisible = false;
                ShowSendLog_fail();
            }
        }



        public void btn_ShowObjectValuesTapped(object sender, EventArgs e)
        {
            ShowObjectValuesView();
        }
        public void btn_CloseObjectValuesTapped(object sender, EventArgs e)
        {
            ShowMainPage();
            CheckAllSyncFromUpload(); 
        }
        public void btn_CloseObjectValuesEditTapped(object sender, EventArgs e)
        {
            ObjectValuesPage_Edit_Container.IsVisible = false;
            //ShowObjectValuesView();
        }
        public async void btn_ShowNoticeTapped(object sender, EventArgs e)
        {
            await ShowNoticeView(false, null, null);
        }
        public async void btn_ShowNoticePrioTapped(object sender, EventArgs e)
        {
            await ShowNoticeView(true, null, null);
        }

        public void btn_DSGVOBackTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }




        //public void OpenLanguage(object sender, EventArgs e)
        //{
        //    double w = screenWidthDp;
        //    double h = screenHeightDp;
        //    langListView.SelectedItem = null;
        //    popupContainer_quest_langpicker_inner.HeightRequest = h - 100;
        //    popupContainer_quest_langpicker_inner.WidthRequest = w - 40;
        //    popupContainer_quest_langpicker.IsVisible = true;

        //    var empList = AppModel.Instance.Langs;
        //    var groupedData =
        //        empList.OrderBy(el => el.text)
        //            .GroupBy(el => el.text[0].ToString())
        //            .Select(el => new ObservableLangItemCollection<string, Lang>(el))
        //            .ToList();

        //    BindingContext = new ObservableCollection<ObservableLangItemCollection<string, Lang>>(groupedData);

        //}
        //private void langListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (e.CurrentSelection != null && e.CurrentSelection.Count > 0)
        //    {
        //        var l = (Lang)e.CurrentSelection[0];
        //        AppModel.Instance.Lang = l;
        //        CloseLanguage();
        //        ShowTranslate(null, null);
        //    }
        //}
        //public async void CloseLanguage()
        //{
        //    await Task.Delay(1);
        //    popupContainer_quest_langpicker.IsVisible = false;
        //}

        //public void ShowTranslate(object sender, EventArgs e)
        //{
        //    double w = screenWidthDp;
        //    double h = screenHeightDp;
        //    popupContainer_container_changelang.WidthRequest = w - 40;
        //    //popupContainer_container_changelang.Margin = new Thickness(0,100,0,0);
        //    btn_changelang.GestureRecognizers.Clear();
        //    //var tgr_over = new TapGestureRecognizer();
        //    //tgr_over.Tapped -= btn_translateTapped;
        //    //tgr_over.Tapped += btn_translateTapped;
        //    //btn_changelang.GestureRecognizers.Add(tgr_over);

        //    btn_cancellang.GestureRecognizers.Clear();
        //    var tgr_cancel = new TapGestureRecognizer();
        //    tgr_cancel.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_changelang.IsVisible = false; };
        //    tgr_cancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_changelang.IsVisible = false; };
        //    btn_cancellang.GestureRecognizers.Add(tgr_cancel);

        //    popupContainer_container_changelang_titel.Text = "Kategorien und Leistungen ändern in (" + AppModel.Instance.Lang.text.Replace("(Standard)", "") + ")";

        //    // Dialog öffnen
        //    popupContainer_quest_changelang.IsVisible = true;
        //}
        //public void ShowTranslate_fail()
        //{
        //    double w = screenWidthDp;
        //    double h = screenHeightDp;
        //    popupContainer_quest_changelang_fail.WidthRequest = w - 40;
        //    //popupContainer_container_sendlog.Margin = new Thickness(0,100,0,0);
        //    btn_cancellogtosupport_fail.GestureRecognizers.Clear();
        //    var tgr_cancel = new TapGestureRecognizer();
        //    tgr_cancel.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_changelang_fail.IsVisible = false; };
        //    tgr_cancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_changelang_fail.IsVisible = false; };
        //    btn_cancellogtosupport_fail.GestureRecognizers.Add(tgr_cancel);

        //    // Dialog öffnen
        //    popupContainer_quest_changelang_fail.IsVisible = true;
        //}

        //public async void btn_translateTapped(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        overlay.IsVisible = true;
        //        await Task.Delay(1);

        //        if (AppModel.Instance.Lang.lang.ToLower() == "de")
        //        {
        //            // fertig
        //            popupContainer_container_changelang_status.Text = "";
        //            popupContainer_quest_changelang.IsVisible = false;

        //            //Lang.Save(AppModel.Instance.Lang);
        //            //lb_settings_sel_trans.Text = AppModel.Instance.Lang.text.Replace("(Standard)", "");

        //            await Task.Delay(1000);
        //            overlay.IsVisible = false;
        //            return;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        popupContainer_quest_changelang.IsVisible = false;
        //        AppModel.Logger.Error("Error: Sprache zu DE (btn_translateTapped) - " + ex.Message + "");
        //        await Task.Delay(1);
        //        overlay.IsVisible = false;
        //        ShowTranslate_fail();
        //        return;
        //    }

        //    //translate/Buildings(AppModel.Instance.AllBuildings, true);
        //}

        public async Task<bool> translateAfterSyncedBuildings(string lang, List<BuildingWSO> buildings, bool isChangeLang = false)
        {
            long allSigns = 0;
            try
            {
                if ((!isChangeLang && lang == "de") || !AppModel.Instance.AppControll.translation || buildings == null || buildings.Count == 0)
                {
                    return true;
                }
                overlay.IsVisible = true;
                await Task.Delay(1);
                int countFrom = 0;
                int countReady = 0;
                List<AuftragWSO> al = new List<AuftragWSO>();
                List<LeistungWSO> ll = new List<LeistungWSO>();
                List<KategorieWSO> kl = new List<KategorieWSO>();
                List<string> als = new List<string>();
                List<string> lls = new List<string>();
                List<string> kls = new List<string>();

                var req = new TransRequest { list = new List<TransListItem>(), to = AppModel.Instance.Lang.lang };
                buildings.ForEach(b =>
                {
                    var lb = BuildingWSO.LoadBuilding(AppModel.Instance, b.id);
                    //Vergleiche firsches Objekt vom Backend mit gespeichertem Objekt wenn vorhanden
                    if (b.del == 0)
                    {
                        if (b.ArrayOfAuftrag != null && b.ArrayOfAuftrag.Count > 0)
                        {
                            b.ArrayOfAuftrag.ForEach(a =>
                            {
                                AuftragWSO lba = null;
                                KategorieWSO lbk = null;
                                LeistungWSO lbl = null;
                                if (lb != null) { lba = lb.ArrayOfAuftrag.Find(f => f.id == a.id); }
                                if (a.del == 0)
                                {
                                    // übersetzen wenn Sprache sich ändert oder Objekt nicht existiert oder der Auftrag noch garnicht existiert
                                    if (isChangeLang || lb == null || lba == null)
                                    {
                                        countFrom++;
                                        als.Add(a.bezeichnung);
                                    }
                                    // übersetzen wenn Auf.Bez. noch gar nicht übersetzt
                                    else if (!isChangeLang && String.IsNullOrWhiteSpace(lba.bezeichnungLang))
                                    {
                                        countFrom++;
                                        als.Add(a.bezeichnung);
                                    }
                                    // übersetzen wenn AufBez sich geändert hat
                                    else if (!isChangeLang && !String.IsNullOrWhiteSpace(lba.bezeichnungLang) && a.bezeichnung != lba.bezeichnung)
                                    {
                                        countFrom++;
                                        als.Add(a.bezeichnung);
                                    }
                                    // Einfach übernehmen aus voeherigen Datensatz , so das die vorherige Übersetzung übernommen wird
                                    else if (!isChangeLang && !String.IsNullOrWhiteSpace(lba.bezeichnungLang) && a.bezeichnung == lba.bezeichnung)
                                    {
                                        a.bezeichnung = lba.bezeichnung;
                                    }
                                    if (a.kategorien != null && a.kategorien.Count > 0)
                                    {
                                        a.kategorien.ForEach(k =>
                                        {
                                            if (lb != null && lba != null) { lbk = lba.kategorien.Find(f => f.id == k.id); }
                                            if (k.del == 0 && (k.art == "Leistung" || k.art == "Produkt"))
                                            {
                                                // übersetzen wenn Sprache sich ändert oder Objekt nicht existiert oder der Auftrag noch garnicht existiert
                                                // oder die Kategorie nicht existiert
                                                if (isChangeLang || lb == null || lba == null || lbk == null)
                                                {
                                                    countFrom++;
                                                    kls.Add(k.titel);
                                                }
                                                // übersetzen wenn Auf.Bez. noch gar nicht übersetzt
                                                else if (!isChangeLang && String.IsNullOrWhiteSpace(lbk.titelLang))
                                                {
                                                    countFrom++;
                                                    kls.Add(k.titel);
                                                }
                                                // übersetzen wenn KatTit sich geändert hat
                                                else if (!isChangeLang && !String.IsNullOrWhiteSpace(lbk.titelLang) && k.titel != lbk.titel)
                                                {
                                                    countFrom++;
                                                    kls.Add(k.titel);
                                                }
                                                // Einfach übernehmen aus voeherigen Datensatz , so das die vorherige Übersetzung übernommen wird
                                                else if (!isChangeLang && !String.IsNullOrWhiteSpace(lbk.titelLang) && k.titel == lbk.titel)
                                                {
                                                    k.titelLang = lbk.titelLang;
                                                }
                                                if (k.leistungen != null && k.leistungen.Count > 0)
                                                {
                                                    k.leistungen.ForEach(l =>
                                                    {
                                                        if (lb != null && lba != null && lbk != null) { lbl = lbk.leistungen.Find(f => f.id == l.id); }
                                                        if (l.del == 0 && (l.art == "Leistung" || l.art == "Produkt"))
                                                        {
                                                            if (l.ext == null) { l.ext = new LeistungExtWSO(); }
                                                            // übersetzen wenn Sprache sich ändert oder Objekt nicht existiert oder der Auftrag noch garnicht existiert
                                                            // oder die Kategorie nicht existiert oder die Leistung noch nicht existiert
                                                            if (isChangeLang || lb == null || lba == null || lbk == null || lbl == null)
                                                            {
                                                                countFrom++;
                                                                lls.Add(l.GetMobileOriginalText());
                                                            }
                                                            // übersetzen wenn Leistungstext noch gar nicht übersetzt
                                                            else if (!isChangeLang && String.IsNullOrWhiteSpace(lbl.GetMobileLangText()))
                                                            {
                                                                countFrom++;
                                                                lls.Add(l.GetMobileOriginalText());
                                                            }
                                                            //AnweisungsText ist Leer
                                                            else if (!isChangeLang && !String.IsNullOrWhiteSpace(lbl.GetMobileLangText()) && String.IsNullOrWhiteSpace(l.ext.anweisung))
                                                            {
                                                                // BESCHREIBUNG verwenden -  übersetzen wenn Leistungstext sich geändert hat
                                                                if (l.beschreibung != lbl.beschreibung)
                                                                {
                                                                    countFrom++;
                                                                    lls.Add(l.beschreibung);
                                                                }
                                                                // BESCHREIBUNG verwenden - Einfach übernehmen aus voeherigen Datensatz , so das die vorherige Übersetzung übernommen wird.
                                                                else
                                                                {
                                                                    l.ext.anweisungLang = lbl.ext.anweisungLang;
                                                                }
                                                            }
                                                            //AnweisungsText ist gefüllt
                                                            else if (!isChangeLang && !String.IsNullOrWhiteSpace(lbl.GetMobileLangText()) && !String.IsNullOrWhiteSpace(l.ext.anweisung))
                                                            {
                                                                // BESCHREIBUNG verwenden -  übersetzen wenn Leistungstext sich geändert hat
                                                                if (l.ext.anweisung != lbl.ext.anweisung)
                                                                {
                                                                    countFrom++;
                                                                    lls.Add(l.ext.anweisung);
                                                                }
                                                                // BESCHREIBUNG verwenden - Einfach übernehmen aus voeherigen Datensatz , so das die vorherige Übersetzung übernommen wird.
                                                                else
                                                                {
                                                                    l.ext.anweisungLang = lbl.ext.anweisungLang;
                                                                }
                                                            }
                                                        }
                                                    });
                                                }
                                            }
                                        });
                                    }
                                }
                            });
                        }
                    }
                });

                var alist = ListExtensions.ChunkBy(als.Distinct().ToList(), 100);
                var klist = ListExtensions.ChunkBy(kls.Distinct().ToList(), 100);
                var llist = ListExtensions.ChunkBy(lls.Distinct().ToList(), 100);
                ////countFrom = klist.Count + llist.Count;
                //popupContainer_container_changelang_status.Text = "" + countReady + " von " + countFrom;
                await Task.Delay(1);
                var atr = new List<TranslationResult>();
                var ktr = new List<TranslationResult>();
                var ltr = new List<TranslationResult>();
                var service = new TranslateService(new BaseClientService.Initializer { ApiKey = AppModel.Google_Translation_ApiKey });
                var client = new TranslationClientImpl(service, TranslationModel.ServiceDefault);
                //var la = JsonConvert.SerializeObject(client.ListLanguages("de"));
                alist.ForEach(sa =>
                {
                    if (!AppModel.Instance.IsTest)
                    {
                        atr.AddRange(client.TranslateText(sa, lang, "de"));
                    }
                });
                atr.ForEach(tr => { allSigns = allSigns + long.Parse("" + tr.OriginalText.Length); });
                klist.ForEach(sk =>
                {
                    ktr.AddRange(client.TranslateText(sk, lang, "de"));
                });
                ktr.ForEach(tr => { allSigns = allSigns + long.Parse("" + tr.OriginalText.Length); });
                llist.ForEach(sl =>
                {
                    if (!AppModel.Instance.IsTest)
                    {
                        ltr.AddRange(client.TranslateText(sl, lang, "de"));
                    }
                });
                ltr.ForEach(tr => { allSigns = allSigns + long.Parse("" + tr.OriginalText.Length); });

                buildings.ForEach(b =>
                {
                    if (b.del == 0)
                    {
                        if (b.ArrayOfAuftrag != null && b.ArrayOfAuftrag.Count > 0)
                        {
                            b.ArrayOfAuftrag.ForEach(a =>
                            {
                                if (a.del == 0)
                                {
                                    var fa = atr.Find(f => f.OriginalText == a.bezeichnung);
                                    if (fa != null)
                                    {
                                        countReady++;
                                        a.bezeichnungLang = fa.TranslatedText;
                                    }
                                    if (a.kategorien != null && a.kategorien.Count > 0)
                                    {
                                        a.kategorien.ForEach(k =>
                                        {
                                            if (k.del == 0 && (k.art == "Leistung" || k.art == "Produkt"))
                                            {
                                                var fk = ktr.Find(f => f.OriginalText == k.titel);
                                                if (fk != null)
                                                {
                                                    countReady++;
                                                    k.titelLang = fk.TranslatedText;
                                                    AppModel.Instance.AddKategorieNames(k);
                                                }
                                                if (k.leistungen != null && k.leistungen.Count > 0)
                                                {
                                                    k.leistungen.ForEach(l =>
                                                    {
                                                        if (l.del == 0 && (l.art == "Leistung" || l.art == "Produkt") && l.ext != null)
                                                        {
                                                            var fl = ltr.Find(f => f.OriginalText == l.GetMobileOriginalText());
                                                            if (fl != null)
                                                            {
                                                                countReady++;
                                                                l.ext.anweisungLang = fl.TranslatedText;
                                                            }
                                                        }
                                                    });
                                                }
                                            }
                                        });
                                    }
                                }
                            });
                            BuildingWSO.Save(AppModel.Instance, b);
                            // popupContainer_container_changelang_status.Text = "" + countReady + " von " + countFrom;
                        }
                    }
                });

                //if (allSigns > 0)
                //{
                //    // fertig
                //    var allTransSignsItem = new AllTransSignRequest
                //    {
                //        allTransSign = allSigns,
                //        ticks = DateTime.Now.Ticks,
                //        personid = AppModel.Instance.Person.id,
                //        guid = Guid.NewGuid().ToString(),
                //        token = AppModel.Instance.SettingModel.SettingDTO.LoginToken
                //    };
                //    AllTransSign.ToUploadStack(allTransSignsItem);
                //    CheckAllSyncFromUpload(); //SyncTransSigns();
                //}

                //popupContainer_container_changelang_status.Text = "" + countReady + " von " + countFrom;
                //popupContainer_quest_changelang.IsVisible = false;

                //Lang.Save(AppModel.Instance.Lang);
                //lb_settings_sel_trans.Text = lang; // AppModel.Instance.Lang.text.Replace("(Standard)", "");

                await Task.Delay(1000);
                overlay.IsVisible = false;
                return true;
            }
            catch (Exception ex)
            {
                //popupContainer_quest_changelang.IsVisible = false;
                AppModel.Logger.Error("Error: (translateBuildings) - " + ex.Message + "");
                await Task.Delay(1);
                overlay.IsVisible = false;
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_TranslationError_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
                //ShowTranslate_fail();
                return false;
            }
        }






        public void btn_DayOverBackTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }

        public void SetDayOverLastDate(string s)
        {
            dayOverLastDate.Text = s;
        }


        public void btn_DayOverNoTapped(object sender, EventArgs e)
        {
            this.Focus();
            ShowMainPage();
        }

        // BTN Feierabend
        public async void DayOverTapped(object sender, EventArgs e)
        {
            ShowDayOverPage();
        }

        // BTN Handwerker
        public async void btn_WorkerListTapped(object sender, EventArgs e)
        {
            // Handwerker Liste
            MainMenuTapped_Done(false);
            await Task.Delay(210);
            ShowWorkerPage();
        }
        // BTN DSGVO
        public async void btn_DSGVOTapped(object sender, EventArgs e)
        {
            MainMenuTapped_Done(false);
            await Task.Delay(210);
            ShowDSGVOPage();
        }
        // BTN Allgemein
        public async void btn_SyncTapped(object sender, EventArgs e)
        {
            popupContainerSyncFaild.IsVisible = false;
            await Task.Delay(1);
            MainMenuTapped_Done(false);
            await Task.Delay(210);
            SyncBuilding(true);
        }
        // BTN Registrierung
        public async void btn_RegistTapped(object sender, EventArgs e)
        {
            // Handwerker Liste
            MainMenuTapped_Done(false);
            await Task.Delay(210);
            BackToLoginPage();
            // ShowWorkerPage();
        }

        /*********************/
        /* WORKERS METHODS   */
        /*********************/
        private int workerSelectedViewIndex = 0;

        Dictionary<string, List<PersonWSO>> workerCategories = new Dictionary<string, List<PersonWSO>>();
        Dictionary<string, Object> workerCategoriesElements = new Dictionary<string, Object>();
        public async void btn_WorkerCategorySearchTapped(object sender, EventArgs e)
        {
            if (workerSelectedViewIndex == 1) { return; }
            overlay.IsVisible = true;
            list_worker.IsVisible = false;
            WorkerPageContainerView.EntryWorkersearchContainer.IsVisible = false;
            workerSelectedViewIndex = 1;
            btn_workercategorysearch.BackgroundColor = Color.FromArgb("#999999");
            btn_workernamesearch.BackgroundColor = Color.FromArgb("#042d53");
            btn_workerbuildingsearch.BackgroundColor = Color.FromArgb("#042d53");
            await list_worker_scroll.ScrollToAsync(0, 0, false);
            await Task.Delay(1);
            list_worker.Children.Clear();
            BuildWorkerCategoryList();
        }
        private async void BuildWorkerCategoryList()
        {
            if (list_worker.Children != null && list_worker.Children.Count > 0) { return; }
            workerCategories = new Dictionary<string, List<PersonWSO>>();
            workerCategoriesElements = new Dictionary<string, Object>();
            AppModel.Instance.AllWorkers.ForEach(ha =>
            {
                if (workerCategories.ContainsKey(ha.kategorie))
                {
                    workerCategories[ha.kategorie].Add(ha);
                    workerCategories[ha.kategorie] = workerCategories[ha.kategorie].OrderBy(o => o.firma).ToList();
                }
                else
                {
                    workerCategories.Add(ha.kategorie, new List<PersonWSO> { ha });
                }
            });
            workerCategories.ToList().ForEach(item =>
            {

                var mainVertStack = new StackLayout()
                {
                    Padding = new Thickness(6, 0, 0, 0),
                    Margin = new Thickness(0, 5, 0, 0),
                    Spacing = 0,
                    Orientation = StackOrientation.Vertical,
                    HorizontalOptions = LayoutOptions.Fill,
                    ClassId = ("##" + item.Key).ToLower()
                };
                var mainSubStack = new StackLayout()
                {
                    Padding = new Thickness(6, 0, 0, 0),
                    Margin = new Thickness(0, -5, 10, 0),
                    Spacing = 0,
                    Orientation = StackOrientation.Vertical,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = false,
                    ClassId = "" + item.Key,
                };


                var tapGestureRecognizer = new TapGestureRecognizer();
                tapGestureRecognizer.Tapped += (s, e) => { _CategoryCommand(s, e); };
                Border sfb = Elements.GetWorkerCategoryTreeItem(item.Key, "" + item.Value.Count, null);
                sfb.GestureRecognizers.Clear();
                sfb.GestureRecognizers.Add(tapGestureRecognizer);
                sfb.ClassId = ("##" + item.Key).ToLower();
                workerCategoriesElements.Add(item.Key, sfb);
                //list_worker.Children.Add(sfb);
                mainVertStack.Children.Add(sfb);
                mainVertStack.Children.Add(mainSubStack);
                list_worker.Children.Add(mainVertStack);
            });
            await Task.Delay(1);
            list_worker.IsVisible = true;
            overlay.IsVisible = false;
        }
        private void _CategoryCommand(object s, EventArgs e)
        {
            var childs = ((VerticalStackLayout)((Border)s).Content).Children;
            var category = ((Label)((HorizontalStackLayout)childs[0]).Children[1]).Text;
            //var container = (StackLayout)childs[1];
            var parentChilds = ((StackLayout)((Border)s).Parent).Children;
            var container = (StackLayout)parentChilds[1];
            if (container.IsVisible)
            {
                container.IsVisible = false;
            }
            else
            {
                CloseAllWorkerCategories();
                if (container.Children.Count == 0)
                {
                    AppModel.Instance.AllWorkers.ForEach(ha =>
                    {
                        if (category == ha.kategorie)
                        {
                            var sfbgf = Elements.GetWorkerTreeItem(ha, "worker.png", null, _navigationCommand);
                            //sfbgf.ClassId = ("bu_" + ha.firma + "," + ha.name + "," + ha.vorname + "," + ha.strasse + "," + ha.plz + "," + ha.ort + "," + ha.kategorie).ToLower();
                            sfbgf.IsVisible = true;
                            sfbgf.HorizontalOptions = LayoutOptions.Fill;
                            container.Children.Add(sfbgf);
                        }
                    });
                }
                container.IsVisible = true;
            }
        }
        private void CloseAllWorkerCategories()
        {
            workerCategoriesElements.ToList().ForEach(item =>
            {
                var el = ((StackLayout)((Border)item.Value).Parent).Children[1];
                if (el is VisualElement element) element.IsVisible = false;
            });
        }
        private ICommand _navigationCommand = new Command<string>((url) =>
        {
            AppModel.Instance.UseExternHardware = true;
            Launcher.OpenAsync(new Uri(url));
        });


        Dictionary<string, PersonWSO> workerNames = new Dictionary<string, PersonWSO>();
        Dictionary<string, Object> workerNamesElements = new Dictionary<string, Object>();
        public async void btn_WorkerNameSearchTapped(object sender, EventArgs e)
        {
            if (workerSelectedViewIndex == 2) { return; }
            overlay.IsVisible = true;
            list_worker.IsVisible = false;
            workerSelectedViewIndex = 2;
            btn_workercategorysearch.BackgroundColor = Color.FromArgb("#042d53");
            btn_workernamesearch.BackgroundColor = Color.FromArgb("#999999");
            btn_workerbuildingsearch.BackgroundColor = Color.FromArgb("#042d53");
            lb_workerbuildingsearche.Text = Services.LocalizationResourceManager.Instance["MainPage_SearchCraftsman_Label"];
            entry_workersearch.Text = "";
            await Task.Delay(1);
            list_worker.Children.Clear();
            await list_worker_scroll.ScrollToAsync(0, 0, false);
            BuildWorkerNamesList();
        }
        private async void BuildWorkerNamesList()
        {
            if (list_worker.Children != null && workerNames.Count > 0 && list_worker.Children.Count == workerNames.ToList().Count) { return; }

            workerNames = new Dictionary<string, PersonWSO>();
            workerNamesElements = new Dictionary<string, Object>();

            var workers = AppModel.Instance.AllWorkers.OrderBy(o => (String.IsNullOrEmpty(o.firma) ? o.name : o.firma)).ToList();
            workers.ForEach(ha => { workerNames["" + ha.id] = ha; });
            //var i = 0;
            workerNames.ToList().ForEach(item =>
            {

                var mainVertStack = new StackLayout()
                {
                    Padding = new Thickness(6, 0, 0, 0),
                    Margin = new Thickness(0, 5, 0, 0),
                    Spacing = 0,
                    Orientation = StackOrientation.Vertical,
                    HorizontalOptions = LayoutOptions.Fill,
                    ClassId = ("##" + (String.IsNullOrEmpty(item.Value.firma) ? item.Value.name : item.Value.firma) + ";" + item.Value.strasse + ";" + item.Value.plz + ";" + item.Value.ort + ";" + item.Value.kategorie).ToLower()
                };
                var mainSubStack = new StackLayout()
                {
                    Padding = new Thickness(6, 0, 0, 0),
                    Margin = new Thickness(6, -5, 10, 0),
                    Spacing = 0,
                    Orientation = StackOrientation.Vertical,
                    HorizontalOptions = LayoutOptions.Fill,
                    IsVisible = false,
                    ClassId = "" + item.Value.id,
                    BackgroundColor = Color.FromArgb("#144d73"),
                };

                var tapGestureRecognizer = new TapGestureRecognizer();
                tapGestureRecognizer.Tapped += (s, e) => { _NamesCommand(s, e); };
                Border sfb = Elements.GetWorkerNamesTreeItem(item.Value, "worker.png", null);
                sfb.GestureRecognizers.Clear();
                sfb.GestureRecognizers.Add(tapGestureRecognizer);
                sfb.ClassId = ("##" + (String.IsNullOrEmpty(item.Value.firma) ? item.Value.name : item.Value.firma) + ";" + item.Value.strasse + ";" + item.Value.plz + ";" + item.Value.ort + ";" + item.Value.kategorie).ToLower();
                workerNamesElements.Add(item.Key, sfb);
                mainVertStack.Children.Add(sfb);
                mainVertStack.Children.Add(mainSubStack);
                list_worker.Children.Add(mainVertStack);
            });
            WorkerPageContainerView.EntryWorkersearchContainer.IsVisible = true;
            await Task.Delay(1);
            list_worker.IsVisible = true;
            overlay.IsVisible = false;
        }
        private void _NamesCommand(object s, EventArgs e)
        {
            var parentChilds = ((StackLayout)((Border)s).Parent).Children;
            var container = (StackLayout)parentChilds[1];
            var workerid = container.ClassId;
            if (container.IsVisible)
            {
                container.IsVisible = false;
            }
            else
            {
                CloseAllWorkerNames();
                if (container.Children.Count == 0)
                {
                    AppModel.Instance.AllWorkers.ForEach(ha =>
                    {
                        if (workerid == ("" + ha.id))
                        {
                            var sfbgf = Elements.GetWorkerDetailsTreeItem(ha, "worker.png", null, _navigationCommand);
                            sfbgf.IsVisible = true;
                            sfbgf.HorizontalOptions = LayoutOptions.Fill;
                            container.Children.Add(sfbgf);
                        }
                    });
                }
                container.IsVisible = true;
            }
        }
        private void CloseAllWorkerNames()
        {
            workerNamesElements.ToList().ForEach(item =>
            {
                var el = ((StackLayout)((Border)item.Value).Parent).Children[1];
                if (el is VisualElement element) element.IsVisible = false;
            });
        }


        Dictionary<string, BuildingWSO> workerBuildings = new Dictionary<string, BuildingWSO>();
        Dictionary<string, Object> workerBuildingsElements = new Dictionary<string, Object>();
        public async void btn_WorkerBuildingSearchTapped(object sender, EventArgs e)
        {
            if (workerSelectedViewIndex == 3) { return; }
            overlay.IsVisible = true;
            list_worker.IsVisible = false;
            workerSelectedViewIndex = 3;
            lb_workerbuildingsearche.Text = Services.LocalizationResourceManager.Instance["MainPage_SearchObject_Label"];
            btn_workercategorysearch.BackgroundColor = Color.FromArgb("#042d53");
            btn_workernamesearch.BackgroundColor = Color.FromArgb("#042d53");
            btn_workerbuildingsearch.BackgroundColor = Color.FromArgb("#999999");
            entry_workersearch.Text = "";
            await Task.Delay(1);
            list_worker.Children.Clear();
            await list_worker_scroll.ScrollToAsync(0, 0, false);
            BuildWorkerBuildingList();
        }
        private async void BuildWorkerBuildingList()
        {
            if (list_worker.Children != null && workerBuildings.Count > 0 && list_worker.Children.Count == workerBuildings.ToList().Count) { return; }

            workerBuildings = new Dictionary<string, BuildingWSO>();
            workerBuildingsElements = new Dictionary<string, Object>();

            var buildings = AppModel.Instance.AllBuildings.OrderBy(o => o.plz + o.ort + o.strasse + o.hsnr).ToList();
            buildings.ForEach(bu => { workerBuildings["" + bu.id] = bu; });
            workerBuildings.ToList().ForEach(item =>
            {
                if (item.Value.ArrayOfHandwerker.Count > 0)
                {

                    var mainVertStack = new StackLayout()
                    {
                        Padding = new Thickness(6, 0, 0, 0),
                        Margin = new Thickness(0, 5, 0, 0),
                        Spacing = 0,
                        Orientation = StackOrientation.Vertical,
                        HorizontalOptions = LayoutOptions.Fill,
                        ClassId = ("bu_" + item.Value.strasse + ";" + item.Value.hsnr + ";" + item.Value.plz + ";" + item.Value.ort + ";" + item.Value.objektname + ";" + item.Value.objektnr).ToLower()
                    };
                    var mainSubStack = new StackLayout()
                    {
                        Padding = new Thickness(6, 0, 0, 0),
                        Margin = new Thickness(0, -5, 10, 0),
                        Spacing = 0,
                        Orientation = StackOrientation.Vertical,
                        HorizontalOptions = LayoutOptions.Fill,
                        IsVisible = false,
                        ClassId = "" + item.Value.id,
                    };

                    var tapGestureRecognizer = new TapGestureRecognizer();
                    tapGestureRecognizer.Tapped += (s, e) => { WorkerBuildingCommand(s, e); };
                    Border sfb = Elements.GetWorkerBuildingTreeItem(item.Value, "building.png", null);
                    sfb.GestureRecognizers.Clear();
                    sfb.GestureRecognizers.Add(tapGestureRecognizer);
                    sfb.ClassId = ("bu_" + item.Value.strasse + ";" + item.Value.hsnr + ";" + item.Value.plz + ";" + item.Value.ort + ";" + item.Value.objektname + ";" + item.Value.objektnr).ToLower();
                    var tapGestureRecognizerInfo = new TapGestureRecognizer();
                    tapGestureRecognizerInfo.Tapped += (s, e) => { AppModel.Instance.MainPage.OpenBuildingInfoDialog(item.Value); };
                    Border sfbb = Elements.GetWorkerBuildingTreeInfoItem(item.Value, sfb, tapGestureRecognizerInfo);
                    sfbb.ClassId = ("bu_" + item.Value.strasse + ";" + item.Value.hsnr + ";" + item.Value.plz + ";" + item.Value.ort + ";" + item.Value.objektname + ";" + item.Value.objektnr).ToLower();
                    workerBuildingsElements.Add(item.Key, sfb);
                    mainVertStack.Children.Add(sfbb);
                    mainVertStack.Children.Add(mainSubStack);
                    list_worker.Children.Add(mainVertStack);
                }
            });
            await Task.Delay(1);
            WorkerPageContainerView.EntryWorkersearchContainer.IsVisible = true;
            list_worker.IsVisible = true;
            overlay.IsVisible = false;
        }
        private void WorkerBuildingCommand(object s, EventArgs e)
        {
            //var parentChilds = ((StackLayout)((Frame)s).Parent).Children;
            var parentChilds1 = ((Border)s).Parent;
            var parentChilds2 = ((StackLayout)parentChilds1).Parent;
            var parentChilds3 = ((Border)parentChilds2).Parent;
            var parentChilds = ((StackLayout)parentChilds3).Children;
            var container = (StackLayout)parentChilds[1];
            var buildingid = container.ClassId;
            if (container.IsVisible)
            {
                container.IsVisible = false;
            }
            else
            {
                CloseAllWorkerBuildings();
                if (container.Children.Count == 0)
                {
                    AppModel.Instance.AllBuildings.Find(b => ("" + b.id) == buildingid).ArrayOfHandwerker.ForEach(ha =>
                    {
                        var sfbgf = Elements.GetWorkerTreeItem(ha, "worker.png", null, _navigationCommand);
                        sfbgf.IsVisible = true;
                        sfbgf.HorizontalOptions = LayoutOptions.Fill;
                        container.Children.Add(sfbgf);
                    });
                }
                container.IsVisible = true;
            }
        }
        private void CloseAllWorkerBuildings()
        {
            workerBuildingsElements.ToList().ForEach(item =>
            {
                var parentChilds1 = ((Border)item.Value).Parent;
                var parentChilds2 = ((StackLayout)parentChilds1).Parent;
                var parentChilds3 = ((Border)parentChilds2).Parent;
                var parentChilds = ((StackLayout)parentChilds3).Children;
                var container = (StackLayout)parentChilds[1];
                container.IsVisible = false;
            });
        }

        public async void btn_WorkerBackTapped(object sender, EventArgs e)
        {
            WorkerPage_Container.IsVisible = false;
            if (Navigation.ModalStack.LastOrDefault() == WorkerPageContainerView)
            {
                await Navigation.PopModalAsync(animated: false);
            }
            this.Focus();
            ShowMainPage();
        }

        // PersonTimes
        public async void btn_PersonTimesTapped(object sender, EventArgs e)
        {
            // Handwerker Liste
            MainMenuTapped_Done(false);
            await Task.Delay(210);
            ShowPersonTimesPage();
        }

        private async void ShowPersonTimesPage()
        {
            if (_isOpeningPersonTimesModal) { return; }
            _isOpeningPersonTimesModal = true;
            isInitialize = true;
            overlay.IsVisible = true;
            try
            {
                await Task.Delay(1);

                if (!Navigation.ModalStack.Contains(PersonTimesPageView))
                {
                    await Navigation.PushModalAsync(PersonTimesPageView, animated: false);
                }

                // pick_persontimes_year.Items.Clear(); // moved into PersonTimesPageView
                // pick_persontimes_year.Items.Add(DateTime.Now.ToString("yyyy")); // moved into PersonTimesPageView
                // pick_persontimes_year.Items.Add(DateTime.Now.AddYears(-1).ToString("yyyy")); // moved into PersonTimesPageView
                // pick_persontimes_year.Items.Add(DateTime.Now.AddYears(-2).ToString("yyyy")); // moved into PersonTimesPageView
                // pick_persontimes_year.SelectedItem = DateTime.Now.ToString("yyyy"); // moved into PersonTimesPageView
                // pick_persontimes_month.SelectedItem = DateTime.Now.ToString("MMMM"); // moved into PersonTimesPageView
                PersonTimesPageView.PickPersontimesYear.Items.Clear();
                PersonTimesPageView.PickPersontimesYear.Items.Add(DateTime.Now.ToString("yyyy"));
                PersonTimesPageView.PickPersontimesYear.Items.Add(DateTime.Now.AddYears(-1).ToString("yyyy"));
                PersonTimesPageView.PickPersontimesYear.Items.Add(DateTime.Now.AddYears(-2).ToString("yyyy"));
                PersonTimesPageView.PickPersontimesYear.SelectedItem = DateTime.Now.ToString("yyyy");
                PersonTimesPageView.PickPersontimesMonth.SelectedItem = DateTime.Now.ToString("MMMM");

                // PersonTimesPage_Container.IsVisible = true; // moved into PersonTimesPageView
                PersonTimesPageView.SetVisible(true);

                await Task.Delay(1);
                // Scrollen erst nachdem der Container sichtbar und layoutet ist, sonst kann
                // ScrollToAsync auf der noch unsichtbaren View haengen bleiben und die Seite
                // bleibt dauerhaft schwarz, da der Code danach nie ausgefuehrt wird.
                // await list_persontimes_scroll.ScrollToAsync(0, 0, false); // moved into PersonTimesPageView
                await PersonTimesPageView.ListPersontimesScroll.ScrollToAsync(0, 0, false);

            }
            finally
            {
                overlay.IsVisible = false;
                isInitialize = false;
                _isOpeningPersonTimesModal = false;
            }
        }
        private async void pick_persontimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitialize) { return; }
            overlay.IsVisible = true;
            await Task.Delay(1);
            // list_persontimes.Children.Clear(); // moved into PersonTimesPageView
            // stack_persontimes_top.Children.Clear(); // moved into PersonTimesPageView
            // stack_persontimes_top.Children.Add(PersonWSO.GetPersonTimesViewHeaderItem()); // moved into PersonTimesPageView
            // stack_persontimes_bottom.Children.Clear(); // moved into PersonTimesPageView
            PersonTimesPageView.ListPersontimes.Children.Clear();
            PersonTimesPageView.StackPersontimesTop.Children.Clear();
            PersonTimesPageView.StackPersontimesTop.Children.Add(PersonWSO.GetPersonTimesViewHeaderItem(screenWidthDp));
            PersonTimesPageView.StackPersontimesBottom.Children.Clear();

            PersonTimeResponse pts = await Task.Run(() =>
            {
                // return AppModel.Instance.Connections.GetPersonTimes(int.Parse(pick_persontimes_year.SelectedItem.ToString()), pick_persontimes_month.SelectedIndex + 1); // moved into PersonTimesPageView
                return AppModel.Instance.Connections.GetPersonTimes(int.Parse(PersonTimesPageView.PickPersontimesYear.SelectedItem.ToString()), PersonTimesPageView.PickPersontimesMonth.SelectedIndex + 1);
            });

            if (!pts.success)
            {
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_FetchNotPossible_Title"], pts.message, Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            else
            {
                int allMin = 0;
                int allHours = 0;
                int allMins = 0;
                if (pts.times != null && pts.times.Count > 0)
                {
                    pts.times.ForEach(pt =>
                    {
                        try
                        {
                            bool isMinus = false;
                            if (pt.dauer.Contains("--:--")) { pt.dauer = "00:00"; }
                            if (pt.dauer.Contains("-")) { isMinus = true; }

                            var da = pt.dauer.Split(':');

                            // Validierung: Prüfen ob die gesplitteten Werte gültig sind
                            if (da.Length == 2 &&
                                !string.IsNullOrWhiteSpace(da[0]) &&
                                !string.IsNullOrWhiteSpace(da[1]))
                            {
                                var hoursStr = da[0].Replace("-", "").Trim();
                                var minsStr = da[1].Trim();

                                // Prüfen ob nur Zahlen enthalten sind
                                if (int.TryParse(hoursStr, out int hours) &&
                                    int.TryParse(minsStr, out int mins))
                                {
                                    var damin = (hours * 60) + mins;
                                    if (isMinus) { damin = damin * -1; }
                                    allMin += damin;
                                }
                                else
                                {
                                    AppModel.Logger.Warn($"WARN: Ungültiges Zeitformat in pt.dauer: '{pt.dauer}' - Stunden: '{hoursStr}', Minuten: '{minsStr}'");
                                }
                            }
                            else
                            {
                                AppModel.Logger.Warn($"WARN: Ungültiges Zeitformat in pt.dauer: '{pt.dauer}' - Format entspricht nicht HH:MM");
                            }
                        }
                        catch (Exception ex)
                        {
                            AppModel.Logger.Error($"ERROR: Fehler beim Parsen von pt.dauer: '{pt.dauer}' - {ex.Message}");
                        }
                    });
                }
                // list_persontimes.Children.Add(PersonWSO.GetPersonTimesView(pts.times)); // moved into PersonTimesPageView
                PersonWSO.GetPersonTimesView(pts.times, PersonTimesPageView.ListPersontimes, screenWidthDp);
                if (pts.times != null && pts.times.Count > 0)
                {
                    allHours = int.Parse("" + (allMin / 60));
                    allMins = allMin - (allHours * 60);
                    pts.times[0].all = (allHours > 9 ? ("" + allHours) : ("0" + allHours)) + ":" + (allMins > 9 ? ("" + allMins) : ("0" + allMins));
                    // stack_persontimes_bottom.Children.Add(PersonWSO.GetPersonTimesViewAllItem(pts.times[0])); // moved into PersonTimesPageView
                    PersonTimesPageView.StackPersontimesBottom.Children.Add(PersonWSO.GetPersonTimesViewAllItem(pts.times[0]));
                }
            }
            await Task.Delay(1);
            overlay.IsVisible = false;
            this.Focus();
        }
        private int GetTimeSubPause(int m, string p)
        {
            var ps = p.Split(';');
            if (m < 360)
            {
                return int.Parse(ps[0]);
            }
            else if (m >= 360 && m < 540)
            {
                return int.Parse(ps[1]);
            }
            else if (m >= 540)
            {
                return int.Parse(ps[2]);
            }
            return 0;
        }
        public async void btn_PersontimesBackTapped(object sender, EventArgs e)
        {
            // list_persontimes.Children.Clear(); // moved into PersonTimesPageView
            // list_persontimes_scroll.ScrollToAsync(0, 0, false); // moved into PersonTimesPageView
            PersonTimesPageView.ListPersontimes.Children.Clear();
            await PersonTimesPageView.ListPersontimesScroll.ScrollToAsync(0, 0, false);
            PersonTimesPageView.SetVisible(false);
            if (Navigation.ModalStack.LastOrDefault() == PersonTimesPageView)
            {
                await Navigation.PopModalAsync(animated: false);
            }
            this.Focus();
            ShowMainPage();
        }


        public async void btn_TodosTapped(object sender, EventArgs e)
        {
            // Handwerker Liste
            MainMenuTapped_Done(false);
            await Task.Delay(210);
            await ShowTodoPage();
        }
        private async Task ShowTodoPage()
        {
            isInitialize = true;
            overlay.IsVisible = true;
            try
            {
                await TodoModalPage.ShowAsync(this);
            }
            finally
            {
                overlay.IsVisible = false;
                isInitialize = false;
            }
        }

        public void btn_NotScanBackTapped(object sender, EventArgs e)
        {
            list_notscan.Children.Clear();
            this.Focus();
            ShowMainPage();
        }



        public void btn_showall_again_OrderCategoryTapped(object sender, EventArgs e)
        {
            AppModel.Instance._showall_again_OrderCategory = !AppModel.Instance._showall_again_OrderCategory;
            btn_back_inBuildingOrder_category_showall_again_txt.Text = AppModel.Instance._showall_again_OrderCategory ? Services.LocalizationResourceManager.Instance["MainPage_ShowMine_Text"] : Services.LocalizationResourceManager.Instance["MainPage_ShowAll_Text"];

            buildingorderlist_category_container_Again.Children.Clear();
            buildingorderlist_category_container_Again.Children.Add(KategorieWSO.GetCategoryAgainListView(AppModel.Instance, new Command<KategorieWSO>(SelectCategoryAgain)));
            BuildingOrderPage_category_Container_Again.IsVisible = true;
        }

        public async void btn_nachbuchen_Tapped(int pos)
        {
            try
            {
                // WICHTIG: Prüfe ob ein Gebäude ausgewählt ist
                if (AppModel.Instance?.LastBuilding == null)
                {
                    AppModel.Logger?.Warn("btn_nachbuchen_Tapped: Kein Gebäude ausgewählt");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Hint_Title"], Services.LocalizationResourceManager.Instance["MainPage_SelectObjectFirst_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                if (AppModel.Instance.LastBuilding.ArrayOfAuftrag == null || AppModel.Instance.LastBuilding.ArrayOfAuftrag.Count == 0)
                {
                    AppModel.Logger?.Warn("btn_nachbuchen_Tapped: Keine Aufträge im ausgewählten Gebäude");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Hint_Title"], Services.LocalizationResourceManager.Instance["MainPage_ObjectHasNoOrders_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                AppModel.Instance.posAgain = pos;
                overlay.IsVisible = true;
                AppModel.Instance.LastSelectedCategoryAgain = null;
                AppModel.Instance.LastSelectedPositionAgain = null;
                btn_nachbuchen_Pos.BackgroundColor = pos == 0 ? Color.FromArgb("#042d53") : Color.FromArgb("#999999");
                btn_nachbuchen_Produkte.BackgroundColor = pos == 0 ? Color.FromArgb("#999999") : Color.FromArgb("#042d53");
                //await Task.Delay(1);
                //await buildingorderlist_category_scroll_Again.ScrollToAsync(0, 0, false);
                BuildNachbuchenList();
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"btn_nachbuchen_Tapped: {ex.Message}");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_RebookOpenFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
                overlay.IsVisible = false;
            }
        }

        public async void BuildNachbuchenList()
        {
            try
            {
                AppModel.Instance.LastSelectedOrderAgain = null;
                AppModel.Instance.LastSelectedCategoryAgain = null;
                AppModel.Instance.LastSelectedPositionAgain = null;

                // Prüfe ob LastBuilding nach Customer-Wechsel vorhanden ist
                if (AppModel.Instance?.LastBuilding == null)
                {
                    AppModel.Logger?.Error("BuildNachbuchenList: LastBuilding is null (möglicherweise nach Customer-Wechsel)");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoObjectData_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    overlay.IsVisible = false;
                    return;
                }

                if (AppModel.Instance.LastBuilding.ArrayOfAuftrag == null)
                {
                    AppModel.Logger?.Error("BuildNachbuchenList: ArrayOfAuftrag is null");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoOrdersAvailable_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    overlay.IsVisible = false;
                    return;
                }

                BuildingOrderPage_category_Container_Again.IsVisible = true;
                BuildingOrderPage_position_Container_Again.IsVisible = false;
                inBuildingOrder_position_stack_Again.IsVisible = false;

                LeistungWSO firstLeistungInWork = null;
                AppModel.Instance.IsOptionalPosAgain = false;
                var selOrderId = -1;
                if (AppModel.Instance.allPositionInWork != null && AppModel.Instance.allPositionInWork.leistungen != null && AppModel.Instance.allPositionInWork.leistungen.Count > 0)
                {
                    AppModel.Instance.allPositionInWork.leistungen.ForEach(liw =>
                    {
                        AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(a =>
                        {
                            a.kategorien?.ForEach(k =>
                            {
                                if (firstLeistungInWork == null)
                                {
                                    firstLeistungInWork = k.leistungen?.Find(l => l.art == "Leistung" && liw.id == l.id);
                                }
                            });
                        });
                    });
                    AppModel.Instance.IsOptionalPosAgain = firstLeistungInWork != null && firstLeistungInWork.nichtpauschal == 1;
                    var first = AppModel.Instance.allPositionInWork.leistungen.First();
                    if (first != null) { selOrderId = first.auftragid; } else { selOrderId = -1; }
                }
                AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(o =>
                {
                    if (o.id == selOrderId || selOrderId < 0)
                    {
                        AppModel.Instance.LastSelectedOrderAgain = o;
                        lb_inBuildingOrder_categorypos_text_Again.Text = o.GetMobileText();// + " \nNr.: " + o.id + "  Typ: " + o.typ;
                        lb_inBuildingOrder_position_text_Again.Text = "";
                    }
                });

                ShowOrderCategoryAgainPage(AppModel.Instance.LastSelectedOrderAgain);

                await Task.Delay(1);
                list_nachbuchen.IsVisible = true;
                overlay.IsVisible = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"BuildNachbuchenList: {ex.Message}");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_RebookListLoadFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
                overlay.IsVisible = false;
            }
        }

        private async void ShowOrderCategoryAgainPage(AuftragWSO order)
        {
            try
            {
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                // Prüfe ob Order vorhanden ist (wichtig nach Customer-Wechsel)
                if (order == null)
                {
                    AppModel.Logger?.Error("ShowOrderCategoryAgainPage: order is null (möglicherweise nach Customer-Wechsel)");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoOrderSelected_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    overlay.IsVisible = false;
                    isInitialize = false;
                    return;
                }

                // WICHTIG: Zuerst auf null setzen, BEVOR die UI erstellt wird
                AppModel.Instance.LastSelectedCategoryAgain = null;
                AppModel.Instance.LastSelectedPositionAgain = null;

                BuildingOrderPage_position_Container_Again.IsVisible = false;
                inBuildingOrder_position_stack_Again.IsVisible = false;

                buildingorderlist_category_container_Again.Children.Clear();
                buildingorderlist_category_container_Again.Children.Add(KategorieWSO.GetCategoryAgainListView(AppModel.Instance, new Command<KategorieWSO>(SelectCategoryAgain)));
                BuildingOrderPage_category_Container_Again.IsVisible = true;

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"ShowOrderCategoryAgainPage: {ex.Message}");
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_CategoriesLoadFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
                overlay.IsVisible = false;
                isInitialize = false;
            }
        }
        public async void SelectCategoryAgain(KategorieWSO category)
        {
            try
            {
                // Null-Check für übergebene Kategorie
                if (category == null)
                {
                    AppModel.Logger?.Error("SelectCategoryAgain: category parameter is null");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_InvalidCategorySelected_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    return;
                }

                //// Prüfe ob bereits eine Operation läuft
                //if (isInitialize)
                //{
                //    AppModel.Logger?.Warn("SelectCategoryAgain: Operation already in progress, ignoring click");
                //    return;
                //}

                AppModel.Instance.LastSelectedCategoryAgain = category;
                BuildingOrderPage_category_Container_Again.IsVisible = false;
                inBuildingOrder_position_stack_Again.IsVisible = true;
                lb_inBuildingOrder_categorypos_text_Again.Text = AppModel.Instance.LastSelectedOrderAgain.GetMobileText();// + " \nNr.: " + AppModel.Instance.LastSelectedOrderAgain.id + "  Typ: " + AppModel.Instance.LastSelectedOrderAgain.typ;
                lb_inBuildingOrder_position_text_Again.Text = category.GetMobileText();
                ShowOrderPositionPageAgain();
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"SelectCategoryAgain: {ex.Message}", ex);
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_CategorySelectFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
        }
        private async void ShowOrderPositionPageAgain()
        {
            try
            {
                isInitialize = true;
                overlay.IsVisible = true;
                await Task.Delay(1);

                // Null-Check vor dem Zugriff
                if (AppModel.Instance?.LastSelectedCategoryAgain == null)
                {
                    AppModel.Logger?.Error("ShowOrderPositionPageAgain: LastSelectedCategoryAgain is null");
                    await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], Services.LocalizationResourceManager.Instance["MainPage_NoCategorySelected_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
                    overlay.IsVisible = false;
                    isInitialize = false;
                    return;
                }

                buildingorderlist_position_container_Again.Children.Clear();
                buildingorderlist_position_container_Again.Children.Add(LeistungWSO.GetPositionAgainListView(AppModel.Instance, new Command<LeistungWSO>(SelectPositionToWorkAgain)));
                BuildingOrderPage_position_Container_Again.IsVisible = true;

                AppModel.Instance.LastSelectedPositionAgain = null;

                await Task.Delay(1);
                overlay.IsVisible = false;
                isInitialize = false;
            }
            catch (Exception ex)
            {
                AppModel.Logger?.Error($"ShowOrderPositionPageAgain: {ex.Message}", ex);
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_Error_Title"], string.Format(Services.LocalizationResourceManager.Instance["MainPage_PositionsLoadFailed_Message"], ex.Message), Services.LocalizationResourceManager.Instance["Common_OK"]);
                overlay.IsVisible = false;
                isInitialize = false;
            }   
        }
        public async void SelectPositionToWorkAgain(LeistungWSO position)
        {


            //if(AppModel.Instance.IsOptionalPosAgain == false) { }
            //bool inWork = false;
            //if (AppModel.Instance.allPositionInWork != null)
            //{
            //    var foundInWork = AppModel.Instance.allPositionInWork.leistungen.Find(l => l.id == position.id);
            //    inWork = foundInWork != null;
            //}
            //if (position.disabled || inWork) { return; }

            overlay.IsVisible = true;
            //await Task.Delay(1);

            AppModel.Instance.LastSelectedPositionAgain = position;
            Border framePos = null;
            var selPost = AppModel.Instance.allSelectedPositionAgainToWork.Find(p => p.id == position.id);
            if (selPost != null)
            {
                // entfernen da schon selectiert 
                AppModel.Instance.allSelectedPositionAgainToWork.Remove(position);
                if (AppModel.Instance.allPositionAgainInShowingListView.TryGetValue(position.id, out framePos))
                {
                    position.selected = false;
                    framePos.Content = LeistungWSO.GetPositionCardView(position, AppModel.Instance, ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command).Content;
                }
            }
            else
            {
                // hinzufügen
                AppModel.Instance.allSelectedPositionAgainToWork.Add(position);
                if (AppModel.Instance.allPositionAgainInShowingListView.TryGetValue(position.id, out framePos))
                {
                    position.selected = true;
                    framePos.Content = LeistungWSO.GetSelectedPositionCardView(position, AppModel.Instance, ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command).Content;
                }
            }
            btn_showselected_pos_container_Again.IsVisible = AppModel.Instance.allSelectedPositionAgainToWork.Count > 0;
            btn_showselected_pos_container_not_Again.IsVisible = !(AppModel.Instance.allSelectedPositionAgainToWork.Count > 0);
            btn_showselected_pos_container2.IsVisible = AppModel.Instance.allSelectedPositionAgainToWork.Count > 0;
            CheckForOptionalToWorkAgain();

            //await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void RemoveSelectPositionAgainFromToWork(LeistungWSO position)
        {
            overlay.IsVisible = true;
            //await Task.Delay(1);

            Border framePos;
            SwipeView swipePos;
            // entfernen da schon selectiert 
            AppModel.Instance.allSelectedPositionAgainToWork.Remove(position);
            position.selected = false;
            if (AppModel.Instance.allPositionAgainInShowingListView.TryGetValue(position.id, out framePos))
            {
                framePos.Content = LeistungWSO.GetPositionCardView(position, AppModel.Instance, ((TapGestureRecognizer)framePos.Content.GestureRecognizers[0]).Command).Content;
            }
            if (AppModel.Instance.allPositionAgainInShowingSmallListView.TryGetValue(position.id, out swipePos))
            {
                swipePos.IsVisible = false;
            }

            btn_showselected_pos_container_Again.IsVisible = AppModel.Instance.allSelectedPositionAgainToWork.Count > 0;
            btn_showselected_pos_container_not_Again.IsVisible = !(AppModel.Instance.allSelectedPositionAgainToWork.Count > 0);
            btn_showselected_pos_container2.IsVisible = AppModel.Instance.allSelectedPositionAgainToWork.Count > 0;
            CheckForOptionalToWorkAgain();
            if (AppModel.Instance.allSelectedPositionAgainToWork.Count == 0)
            {
                await Task.Delay(100);
                AuswahlAnzeigenTapped_Done(false);
                //await Task.Delay(100);
                //if (BuildingOrderPage_order_Container.IsVisible)
                //{
                //    buildingorderlist_order_container.Children.Clear();
                //    buildingorderlist_order_container.Children.Add(AuftragWSO.GetOrderListView(AppModel.Instance, new Command<AuftragWSO>(SelectOrder)));
                //}
            }
            await Task.Delay(1);
            overlay.IsVisible = false;
        }
        public async void CheckForOptionalToWorkAgain()
        {
            if (AppModel.Instance.IsOptionalPosAgain)
            {
                lb_PosSelectionType_text_Again.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyOptionalPositionsActive_Message"];
            }
            else
            {
                lb_PosSelectionType_text_Again.Text = Services.LocalizationResourceManager.Instance["MainPage_OnlyPlannedPositionsActive_Message"];
            }
        }






        private void WorkerListLayoutRefresh()
        {
            if (list_worker.Children.Count > 0)
            {
                foreach (var stack in list_worker.Children)
                {
                    // Cast zu VisualElement (hat IsVisible und ClassId)
                    if (stack is VisualElement element)
                    {
                        element.IsVisible = true;
                    }
                }
            }
        }












        public void InitStartPageHandlers()
        {
            try
            {
                //btn_regScanWarn_img.Source = imagesBase.AlertMessage;

                frame_planConA_img_reloadx.Source = GetMuellInOutXImageName(AppModel.Instance.AppSetModel.ViewOnlyMuell);

                // LoginPerson and Version 
                lb_LoginUser.Text = AppModel.Instance.Person.anrede + " " + (String.IsNullOrWhiteSpace(AppModel.Instance.Person.vorname) ? "" : (AppModel.Instance.Person.vorname.Length > 0 ? AppModel.Instance.Person.vorname.Substring(0, 1) + ". " : "")) + AppModel.Instance.Person.name;
                lb_version.Text = "V" + AppModel.Instance.Version; //+ " (" + AppModel.Instance.Build + ")";
                if (AppModel.Instance.Companies.Count > -1)
                {
                    lb_LoginCustomer.IsVisible = true;
                    lb_LoginCustomer.Text = AppModel.Instance.SettingModel.SettingDTO.CustomerName.Length > 30 ? (AppModel.Instance.SettingModel.SettingDTO.CustomerName.Substring(0, 30) + "...") : AppModel.Instance.SettingModel.SettingDTO.CustomerName;
                }
                else
                {
                    lb_LoginCustomer.IsVisible = false;
                }

                frm_img_LoginUser.IsVisible = false;
                var userIconBytes = AppModel.Instance.Person?.userIcon;
                if (userIconBytes != null && userIconBytes.Length > 0)
                {
                    ImageSource userIconImageSource = ImageSource.FromStream(() => userIconBytes != null && userIconBytes.Length > 0 ? new MemoryStream(userIconBytes) : null);
                    img_LoginUser.Source = userIconImageSource;
                    frm_img_LoginUser.IsVisible = true;
                }

                SetAppControll();

                // Jetzt beenden
                btn_endselectedwork.GestureRecognizers.Clear();
                var tgr_over = new TapGestureRecognizer();
                tgr_over.Tapped -= ScanRunningWorksOver;
                tgr_over.Tapped += ScanRunningWorksOver;
                btn_endselectedwork.GestureRecognizers.Add(tgr_over);
                btn_endselectedcancel.GestureRecognizers.Clear();
                var tgr_cancel = new TapGestureRecognizer();
                tgr_cancel.Tapped -= (object o, TappedEventArgs ev) => { popupContainer_quest_endwork.IsVisible = false; };
                tgr_cancel.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_endwork.IsVisible = false; };
                btn_endselectedcancel.GestureRecognizers.Add(tgr_cancel);


                //****************************************
                // Checks Bemerkung
                btn_notice_save_check_ready.GestureRecognizers.Clear();
                var tgr_btn_notice_save_check_ready = new TapGestureRecognizer();
                tgr_btn_notice_save_check_ready.Tapped += btn_ReadyCheckAToUploadTapped_check_bem;
                btn_notice_save_check_ready.GestureRecognizers.Add(tgr_btn_notice_save_check_ready);

                btn_back_notice_check_bem.GestureRecognizers.Clear();
                var tgr_back_notice_check_bem = new TapGestureRecognizer();
                tgr_back_notice_check_bem.Tapped += btn_NoticeBackTapped_check_bem;
                btn_back_notice_check_bem.GestureRecognizers.Add(tgr_back_notice_check_bem);

                btn_notice_save_check_bem.GestureRecognizers.Clear();
                var tgr_back_notice_save_check_bem = new TapGestureRecognizer();
                tgr_back_notice_save_check_bem.Tapped += btn_NoticeSaveTapped_check_bem;
                btn_notice_save_check_bem.GestureRecognizers.Add(tgr_back_notice_save_check_bem);

                btn_takePhoto_frame_check_bem.GestureRecognizers.Clear();
                var tgr_btn_takePhoto_check_bem = new TapGestureRecognizer();
                tgr_btn_takePhoto_check_bem.Tapped += async (s, e) => await btn_takePhoto_check_bem(s, e);
                btn_takePhoto_frame_check_bem.GestureRecognizers.Add(tgr_btn_takePhoto_check_bem);
                btn_takePhotoAttachment_frame_check_bem.GestureRecognizers.Clear();
                var tgr_btn_takePhotoAttachment_check_bem = new TapGestureRecognizer();
                tgr_btn_takePhotoAttachment_check_bem.Tapped += async (s, e) => await btn_pickPhotos_check_bem(s, e);
                btn_takePhotoAttachment_frame_check_bem.GestureRecognizers.Add(tgr_btn_takePhotoAttachment_check_bem);

                btn_startcheckquest.GestureRecognizers.Clear();
                var tgr_btn_startcheckquest = new TapGestureRecognizer();
                tgr_btn_startcheckquest.Tapped += (object o, TappedEventArgs ev) => { StartOrOpenCheckA_next_start(); };
                btn_startcheckquest.GestureRecognizers.Add(tgr_btn_startcheckquest);

                btn_startcheckquestcancel.GestureRecognizers.Clear();
                var tgr_btn_startcheckquestcancel = new TapGestureRecognizer();
                tgr_btn_startcheckquestcancel.Tapped += (object o, TappedEventArgs ev) => { StartOrOpenCheckA_next_cancel(); };
                btn_startcheckquestcancel.GestureRecognizers.Add(tgr_btn_startcheckquestcancel);


                btn_check_del.GestureRecognizers.Clear();
                var tgr_btn_check_del = new TapGestureRecognizer();
                tgr_btn_check_del.Tapped += (object o, TappedEventArgs ev) => { OpenDelCheckA(); };
                btn_check_del.GestureRecognizers.Add(tgr_btn_check_del);
                btn_delcheckquest.GestureRecognizers.Clear();
                var tgr_btn_delcheckquest = new TapGestureRecognizer();
                tgr_btn_delcheckquest.Tapped += (object o, TappedEventArgs ev) => { DelCheckA_now(); };
                btn_delcheckquest.GestureRecognizers.Add(tgr_btn_delcheckquest);

                btn_delcheckquestcancel.GestureRecognizers.Clear();
                var tgr_btn_delcheckquestcancel = new TapGestureRecognizer();
                tgr_btn_delcheckquestcancel.Tapped += (object o, TappedEventArgs ev) => { DelCheckA_cancel(); };
                btn_delcheckquestcancel.GestureRecognizers.Add(tgr_btn_delcheckquestcancel);


                // Direktbuchen WINTER Dialog
                btn_quest_direktbuchenwinter_cancel.GestureRecognizers.Clear();
                var t_quest_direktbuchenwinter_cancel = new TapGestureRecognizer();
                t_quest_direktbuchenwinter_cancel.Tapped -= (object o, TappedEventArgs ev) => { CloseDirektbuchenWinterAusPlanliste(); };
                t_quest_direktbuchenwinter_cancel.Tapped += (object o, TappedEventArgs ev) => { CloseDirektbuchenWinterAusPlanliste(); };
                btn_quest_direktbuchenwinter_cancel.GestureRecognizers.Add(t_quest_direktbuchenwinter_cancel);
                btn_quest_direktbuchenwinter.GestureRecognizers.Clear();
                var t_quest_direktbuchenwinter = new TapGestureRecognizer();
                t_quest_direktbuchenwinter.Tapped -= (object o, TappedEventArgs ev) => { SaveDirektbuchenWinterAusPlanliste(); };
                t_quest_direktbuchenwinter.Tapped += (object o, TappedEventArgs ev) => { SaveDirektbuchenWinterAusPlanliste(); };
                btn_quest_direktbuchenwinter.GestureRecognizers.Add(t_quest_direktbuchenwinter);

                // Direktbuchen Dialog
                btn_quest_direktbuchen.GestureRecognizers.Clear();
                var t_quest_direktbuchen = new TapGestureRecognizer();
                t_quest_direktbuchen.Tapped -= (object o, TappedEventArgs ev) => { SaveDirektbuchenAusPlanliste(); };
                t_quest_direktbuchen.Tapped += (object o, TappedEventArgs ev) => { SaveDirektbuchenAusPlanliste(); };
                btn_quest_direktbuchen.GestureRecognizers.Add(t_quest_direktbuchen);
                btn_quest_direktbuchen_cancel.GestureRecognizers.Clear();
                var t_quest_direktbuchen_cancel = new TapGestureRecognizer();
                t_quest_direktbuchen_cancel.Tapped -= (object o, TappedEventArgs ev) => { CloseDirektbuchenAusPlanliste(); };
                t_quest_direktbuchen_cancel.Tapped += (object o, TappedEventArgs ev) => { CloseDirektbuchenAusPlanliste(); };
                btn_quest_direktbuchen_cancel.GestureRecognizers.Add(t_quest_direktbuchen_cancel);



                // StartPage
                //frame_plantabA.GestureRecognizers.Clear();
                //var t_frame_plantabA = new TapGestureRecognizer();
                //t_frame_plantabA.Tapped += btn_PlanTabATapped;
                //frame_plantabA.GestureRecognizers.Add(t_frame_plantabA);
                //frame_plantabB.GestureRecognizers.Clear();
                //var t_frame_plantabB = new TapGestureRecognizer();
                //t_frame_plantabB.Tapped += btn_PlanTabBTapped;
                //frame_plantabB.GestureRecognizers.Add(t_frame_plantabB);
                //frame_plantabCe.GestureRecognizers.Clear();
                //var t_frame_plantabCe = new TapGestureRecognizer();
                //t_frame_plantabCe.Tapped += btn_PlanTabCeTapped;
                //frame_plantabCe.GestureRecognizers.Add(t_frame_plantabCe);

                //frame_plantabC.GestureRecognizers.Clear();
                //var t_frame_plantabC = new TapGestureRecognizer();
                //t_frame_plantabC.Tapped += btn_PlanTabCTapped;
                //frame_plantabC.GestureRecognizers.Add(t_frame_plantabC);


                btn_objektinfo.GestureRecognizers.Clear();
                var t_btn_objektinfo = new TapGestureRecognizer();
                t_btn_objektinfo.Tapped += (object o, TappedEventArgs ev) => { OpenObjektInfoDialog(); };
                btn_objektinfo.GestureRecognizers.Add(t_btn_objektinfo);

                popupContainer_infodialog_close.GestureRecognizers.Clear();
                var t_popupContainer_infodialog_close = new TapGestureRecognizer();
                t_popupContainer_infodialog_close.Tapped += (object o, TappedEventArgs ev) => { CloseInfoDialog(); };
                popupContainer_infodialog_close.GestureRecognizers.Add(t_popupContainer_infodialog_close);


                popupContainer_quest_daypicker_close.GestureRecognizers.Clear();
                var t_popupContainer_quest_daypicker_close = new TapGestureRecognizer();
                t_popupContainer_quest_daypicker_close.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_daypicker.IsVisible = false; };
                popupContainer_quest_daypicker_close.GestureRecognizers.Add(t_popupContainer_quest_daypicker_close);
                popupContainer_quest_daypicker_open.GestureRecognizers.Clear();
                var t_popupContainer_quest_daypicker_open = new TapGestureRecognizer();
                t_popupContainer_quest_daypicker_open.Tapped += (object o, TappedEventArgs ev) => { popupContainer_quest_daypicker.IsVisible = true; };
                popupContainer_quest_daypicker_open.GestureRecognizers.Add(t_popupContainer_quest_daypicker_open);

                popupContainer_ObjektPlanWeek_otherperson.GestureRecognizers.Clear();
                var t_popupContainer_ObjektPlanWeek_otherperson = new TapGestureRecognizer();
                t_popupContainer_ObjektPlanWeek_otherperson.Tapped += (object o, TappedEventArgs ev) => { OpenOtherPerson(); };
                popupContainer_ObjektPlanWeek_otherperson.GestureRecognizers.Add(t_popupContainer_ObjektPlanWeek_otherperson);

                popupContainer_ObjektPlanWeek_otherperson2.GestureRecognizers.Clear();
                var t_popupContainer_ObjektPlanWeek_otherperson2 = new TapGestureRecognizer();
                t_popupContainer_ObjektPlanWeek_otherperson2.Tapped += (object o, TappedEventArgs ev) => { OpenOtherPerson(); };
                popupContainer_ObjektPlanWeek_otherperson2.GestureRecognizers.Add(t_popupContainer_ObjektPlanWeek_otherperson2);

                popupContainer_quest_personpicker_close.GestureRecognizers.Clear();
                var t_popupContainer_ObjektPlanWeek_personpicker_close = new TapGestureRecognizer();
                t_popupContainer_ObjektPlanWeek_personpicker_close.Tapped += (object o, TappedEventArgs ev) => { CloseOtherPerson(); };
                popupContainer_quest_personpicker_close.GestureRecognizers.Add(t_popupContainer_ObjektPlanWeek_personpicker_close);

                //popupContainer_quest_langpicker_close.GestureRecognizers.Clear();
                //var t_popupContainer_langpicker_close = new TapGestureRecognizer();
                //t_popupContainer_langpicker_close.Tapped += (object o, TappedEventArgs ev) => { CloseLanguage(); };
                //popupContainer_quest_langpicker_close.GestureRecognizers.Add(t_popupContainer_langpicker_close);

                popupContainer_ObjektPlanWeek_Type.GestureRecognizers.Clear();
                var t_popupContainer_ObjektPlanWeek_Type = new TapGestureRecognizer();
                t_popupContainer_ObjektPlanWeek_Type.Tapped += (object o, TappedEventArgs ev) => { PlanTypeChange(); };
                popupContainer_ObjektPlanWeek_Type.GestureRecognizers.Add(t_popupContainer_ObjektPlanWeek_Type);

                popupContainer_ObjektPlanWeek_Reload.GestureRecognizers.Clear();
                var t_popupContainer_ObjektPlanWeek_Reload = new TapGestureRecognizer();
                t_popupContainer_ObjektPlanWeek_Reload.Tapped += (object o, TappedEventArgs ev) => { ReloadPlanData(0); };
                popupContainer_ObjektPlanWeek_Reload.GestureRecognizers.Add(t_popupContainer_ObjektPlanWeek_Reload);

                popupContainer_ObjektPlanWeek_Reload2.GestureRecognizers.Clear();
                var t_popupContainer_ObjektPlanWeek_Reload2 = new TapGestureRecognizer();
                t_popupContainer_ObjektPlanWeek_Reload2.Tapped += (object o, TappedEventArgs ev) => { ReloadPlanData(1); };
                popupContainer_ObjektPlanWeek_Reload2.GestureRecognizers.Add(t_popupContainer_ObjektPlanWeek_Reload2);




                frame_planConCe_LoadAll.GestureRecognizers.Clear();
                var t_frame_planConCe_LoadAll = new TapGestureRecognizer();
                t_frame_planConCe_LoadAll.Tapped += (object o, TappedEventArgs ev) => { GetChecksInfo(checkInfoLastView, true); };
                frame_planConCe_LoadAll.GestureRecognizers.Add(t_frame_planConCe_LoadAll);

                frame_planConCe_LoadAll1.GestureRecognizers.Clear();
                var t_frame_planConCe_LoadAll1 = new TapGestureRecognizer();
                t_frame_planConCe_LoadAll1.Tapped += (object o, TappedEventArgs ev) => { GetChecksInfo(7, true); };
                frame_planConCe_LoadAll1.GestureRecognizers.Add(t_frame_planConCe_LoadAll1);

                frame_planConCe_LoadAll2.GestureRecognizers.Clear();
                var t_frame_planConCe_LoadAll2 = new TapGestureRecognizer();
                t_frame_planConCe_LoadAll2.Tapped += (object o, TappedEventArgs ev) => { GetChecksInfo(99, true); };
                frame_planConCe_LoadAll2.GestureRecognizers.Add(t_frame_planConCe_LoadAll2);



                popupContainerSyncFaild_btn.GestureRecognizers.Clear();
                var tgr_popupContainerSyncFaild_btn = new TapGestureRecognizer();
                tgr_popupContainerSyncFaild_btn.Tapped += btn_SyncTapped;
                popupContainerSyncFaild_btn.GestureRecognizers.Add(tgr_popupContainerSyncFaild_btn);


                //btn_mainmenu.GestureRecognizers.Clear();
                //var tgr_MainMenu = new TapGestureRecognizer();
                //tgr_MainMenu.Tapped += btn_MainMenuTapped;
                //btn_mainmenu.GestureRecognizers.Add(tgr_MainMenu);

                btn_objScan.GestureRecognizers.Clear();
                var tgr_BuildingScan = new TapGestureRecognizer();
                tgr_BuildingScan.Tapped += btn_BuildingScanTapped;
                btn_objScan.GestureRecognizers.Add(tgr_BuildingScan);
                btn_objScanB.GestureRecognizers.Clear();
                var tgr_BuildingScanB = new TapGestureRecognizer();
                tgr_BuildingScanB.Tapped += btn_BuildingScanTapped;
                btn_objScanB.GestureRecognizers.Add(tgr_BuildingScanB);
                btn_objNotScan.GestureRecognizers.Clear();
                var tgr_BuildingNotScan = new TapGestureRecognizer();
                tgr_BuildingNotScan.Tapped += btn_BuildingNotScanTapped;
                btn_objNotScan.GestureRecognizers.Add(tgr_BuildingNotScan);

                btn_workerlist.GestureRecognizers.Clear();
                var tgr_WorkerList = new TapGestureRecognizer();
                tgr_WorkerList.Tapped += btn_WorkerListTapped;
                btn_workerlist.GestureRecognizers.Add(tgr_WorkerList);
                btn_todos.GestureRecognizers.Clear();
                var tgr_Todos = new TapGestureRecognizer();
                tgr_Todos.Tapped += btn_TodosTapped;
                btn_todos.GestureRecognizers.Add(tgr_Todos);

                btn_persontimes.GestureRecognizers.Clear();
                var tgr_persontimes = new TapGestureRecognizer();
                tgr_persontimes.Tapped += btn_PersonTimesTapped;
                btn_persontimes.GestureRecognizers.Add(tgr_persontimes);

                btn_regist.GestureRecognizers.Clear();
                var tgr_Regist = new TapGestureRecognizer();
                tgr_Regist.Tapped += btn_RegistTapped;
                btn_regist.GestureRecognizers.Add(tgr_Regist);

                btn_settings.GestureRecognizers.Clear();
                var tgr_Settings = new TapGestureRecognizer();
                tgr_Settings.Tapped += btn_SettingsTapped;
                btn_settings.GestureRecognizers.Add(tgr_Settings);




                btn_sync.GestureRecognizers.Clear();
                var tgr_sync = new TapGestureRecognizer();
                tgr_sync.Tapped += btn_SyncTapped;
                btn_sync.GestureRecognizers.Add(tgr_sync);

                btn_dsgvo.GestureRecognizers.Clear();
                var tgr_dsgvo = new TapGestureRecognizer();
                tgr_dsgvo.Tapped += btn_DSGVOTapped;
                btn_dsgvo.GestureRecognizers.Add(tgr_dsgvo);

                btn_worker_back.GestureRecognizers.Clear();
                var tgr_WorkerBack = new TapGestureRecognizer();
                tgr_WorkerBack.Tapped += btn_WorkerBackTapped;
                btn_worker_back.GestureRecognizers.Add(tgr_WorkerBack);

                btn_notscan_back.GestureRecognizers.Clear();
                var tgr_NotScanBack = new TapGestureRecognizer();
                tgr_NotScanBack.Tapped += btn_NotScanBackTapped;
                btn_notscan_back.GestureRecognizers.Add(tgr_NotScanBack);

                // btn_persontimes_back.GestureRecognizers.Clear(); // moved into PersonTimesPageView
                // tgr_PersontimesBack.Tapped += btn_PersontimesBackTapped; // moved into PersonTimesPageView
                // btn_persontimes_back.GestureRecognizers.Add(tgr_PersontimesBack); // moved into PersonTimesPageView
                PersonTimesPageView.BtnPersontimesBack.GestureRecognizers.Clear();
                var tgr_PersontimesBack = new TapGestureRecognizer();
                tgr_PersontimesBack.Tapped += btn_PersontimesBackTapped;
                PersonTimesPageView.BtnPersontimesBack.GestureRecognizers.Add(tgr_PersontimesBack);

                // btn_persontime_load.GestureRecognizers.Clear(); // moved into PersonTimesPageView
                // tgr_PersontimesLoad.Tapped += pick_persontimes_SelectedIndexChanged; // moved into PersonTimesPageView
                // btn_persontime_load.GestureRecognizers.Add(tgr_PersontimesLoad); // moved into PersonTimesPageView
                PersonTimesPageView.BtnPersontimeLoad.GestureRecognizers.Clear();
                var tgr_PersontimesLoad = new TapGestureRecognizer();
                tgr_PersontimesLoad.Tapped += pick_persontimes_SelectedIndexChanged;
                PersonTimesPageView.BtnPersontimeLoad.GestureRecognizers.Add(tgr_PersontimesLoad);




                //popupContainer_Alert_btn.GestureRecognizers.Clear();
                //var tgr9 = new TapGestureRecognizer();
                //tgr9.Tapped -= HideAlertMessage;
                //tgr9.Tapped += HideAlertMessage;
                //popupContainer_Alert_btn.GestureRecognizers.Add(tgr9);

                // Handwerker nach Kategorien suchen
                btn_workercategorysearch.GestureRecognizers.Clear();
                var tgr_workercategorysearch = new TapGestureRecognizer();
                tgr_workercategorysearch.Tapped += btn_WorkerCategorySearchTapped;
                btn_workercategorysearch.GestureRecognizers.Add(tgr_workercategorysearch);
                // Handwerker nach Namen suchen
                btn_workernamesearch.GestureRecognizers.Clear();
                var tgr_WorkerNamesearch = new TapGestureRecognizer();
                tgr_WorkerNamesearch.Tapped += btn_WorkerNameSearchTapped;
                btn_workernamesearch.GestureRecognizers.Add(tgr_WorkerNamesearch);
                // Handwerker nach Objekten suchen
                btn_workerbuildingsearch.GestureRecognizers.Clear();
                var tgr_WorkerBuildingsearch = new TapGestureRecognizer();
                tgr_WorkerBuildingsearch.Tapped += btn_WorkerBuildingSearchTapped;
                btn_workerbuildingsearch.GestureRecognizers.Add(tgr_WorkerBuildingsearch);


                // BuidlingOutScan Back to MainPage
                btn_overtootherBuildingSave.GestureRecognizers.Clear();
                var tgr_overtootherBuildingSave = new TapGestureRecognizer();
                tgr_overtootherBuildingSave.Tapped += btn_done_BuildingOutScanTapped;
                btn_overtootherBuildingSave.GestureRecognizers.Add(tgr_overtootherBuildingSave);
                //btn_back_inBuildingOutScan.GestureRecognizers.Clear();
                //var tgr_back_inBuildingOutScan = new TapGestureRecognizer();
                //tgr_back_inBuildingOutScan.Tapped += btn_back_BuildingOutScanTapped;
                //btn_back_inBuildingOutScan.GestureRecognizers.Add(tgr_back_inBuildingOutScan);
                //btn_flashlight_Out_container.GestureRecognizers.Clear();
                //var tapGestureRecognizer1b = new TapGestureRecognizer();
                //tapGestureRecognizer1b.Tapped += AppModel.Instance.Scan.Btn_FlashlightTapped;
                //btn_flashlight_Out_container.GestureRecognizers.Add(tapGestureRecognizer1b);

                // BuidlingScan Back to MainPage
                //btn_back_inBuildingScan.GestureRecognizers.Clear();
                //var tgr_back_inBuildingScan = new TapGestureRecognizer();
                //tgr_back_inBuildingScan.Tapped += btn_back_BuildingScanTapped;
                //btn_back_inBuildingScan.GestureRecognizers.Add(tgr_back_inBuildingScan);
                //btn_flashlight_container.GestureRecognizers.Clear();
                //var tapGestureRecognizer1 = new TapGestureRecognizer();
                //tapGestureRecognizer1.Tapped += AppModel.Instance.Scan.Btn_FlashlightTapped;
                //btn_flashlight_container.GestureRecognizers.Add(tapGestureRecognizer1);


                // BuildingOrder 
                btn_back_inBuildingOrder.GestureRecognizers.Clear();
                var tapGestureRecognizer2 = new TapGestureRecognizer();
                tapGestureRecognizer2.Tapped += btn_back_BuildingOrderTapped;
                btn_back_inBuildingOrder.GestureRecognizers.Add(tapGestureRecognizer2);
                btn_back_inBuildingOrder_category.GestureRecognizers.Clear();
                var tapGestureRecognizer2b = new TapGestureRecognizer();
                tapGestureRecognizer2b.Tapped += btn_back_OrderCategoryTapped;
                btn_back_inBuildingOrder_category.GestureRecognizers.Add(tapGestureRecognizer2b);

                btn_back_inBuildingOrder_category_showall.GestureRecognizers.Clear();
                var tapGestureRecognizer2ball = new TapGestureRecognizer();
                tapGestureRecognizer2ball.Tapped += btn_showall_OrderCategoryTapped;
                btn_back_inBuildingOrder_category_showall.GestureRecognizers.Add(tapGestureRecognizer2ball);

                btn_back_inBuildingOrder_category_showall_again.GestureRecognizers.Clear();
                var tapGestureRecognizer2ball_again = new TapGestureRecognizer();
                tapGestureRecognizer2ball_again.Tapped += btn_showall_again_OrderCategoryTapped;
                btn_back_inBuildingOrder_category_showall_again.GestureRecognizers.Add(tapGestureRecognizer2ball_again);


                btn_back_inBuildingOrder_position.GestureRecognizers.Clear();
                var tapGestureRecognizer2c = new TapGestureRecognizer();
                tapGestureRecognizer2c.Tapped += btn_back_CategoryPositionTapped;
                btn_back_inBuildingOrder_position.GestureRecognizers.Add(tapGestureRecognizer2c);


                btn_objvalues_container.GestureRecognizers.Clear();
                var tgr_objvalues_container = new TapGestureRecognizer();
                tgr_objvalues_container.Tapped += btn_ShowObjectValuesTapped;
                btn_objvalues_container.GestureRecognizers.Add(tgr_objvalues_container);

                btn_back_ObjectValues.GestureRecognizers.Clear();
                var tgr_back_ObjectValue = new TapGestureRecognizer();
                tgr_back_ObjectValue.Tapped += btn_CloseObjectValuesTapped;
                btn_back_ObjectValues.GestureRecognizers.Add(tgr_back_ObjectValue);

                btn_back_ObjectValues_edit.GestureRecognizers.Clear();
                var tgr_back_ObjectValue_edit = new TapGestureRecognizer();
                tgr_back_ObjectValue_edit.Tapped += btn_CloseObjectValuesEditTapped;
                btn_back_ObjectValues_edit.GestureRecognizers.Add(tgr_back_ObjectValue_edit);

                btn_buildingout_container.GestureRecognizers.Clear();
                var tapGestureRecognizer4 = new TapGestureRecognizer();
                tapGestureRecognizer4.Tapped += btn_ClearLastBuildingTapped;
                btn_buildingout_container.GestureRecognizers.Add(tapGestureRecognizer4);

                btn_buildingorder.GestureRecognizers.Clear();
                var tapGestureRecognizer3 = new TapGestureRecognizer();
                tapGestureRecognizer3.Tapped += btn_AuftraegeAuswaehlen;
                btn_buildingorder.GestureRecognizers.Add(tapGestureRecognizer3);

                btn_inwork.GestureRecognizers.Clear();
                var tapGestureRecognizer6 = new TapGestureRecognizer();
                tapGestureRecognizer6.Tapped += btn_ShowRunningWorks;
                btn_inwork.GestureRecognizers.Add(tapGestureRecognizer6);


                btn_ticketinwork.GestureRecognizers.Clear();
                var tapGestureRecognizer6b = new TapGestureRecognizer();
                tapGestureRecognizer6b.Tapped += ShowRunningTicketAuftragWorksView;// ShowRunningTicketWorksView;
                btn_ticketinwork.GestureRecognizers.Add(tapGestureRecognizer6b);

                // Show Leistungen zur Ausführen ausgewählt
                btn_showselected_pos.GestureRecognizers.Clear();
                var tapGestureRecognizer7 = new TapGestureRecognizer();
                tapGestureRecognizer7.Tapped += btn_AuswahlAnzeigen;
                btn_showselected_pos.GestureRecognizers.Add(tapGestureRecognizer7);
                btn_showselected_pos2.GestureRecognizers.Clear();
                var tapGestureRecognizer8 = new TapGestureRecognizer();
                tapGestureRecognizer8.Tapped += btn_AuswahlAnzeigen;
                btn_showselected_pos2.GestureRecognizers.Add(tapGestureRecognizer8);


                btn_startselected_pos.GestureRecognizers.Clear();
                var tgr_startselected_pos = new TapGestureRecognizer();
                tgr_startselected_pos.Tapped += StartSelectedPos;
                btn_startselected_pos.GestureRecognizers.Add(tgr_startselected_pos);
                btn_startselectedTicket_pos.GestureRecognizers.Clear();
                var tgr_startselectedTicket_pos = new TapGestureRecognizer();
                tgr_startselectedTicket_pos.Tapped += StartSelectedTicketPos;
                btn_startselectedTicket_pos.GestureRecognizers.Add(tgr_startselectedTicket_pos);

                // RunningWorks
                btn_back_runningworks.GestureRecognizers.Clear();
                var tgr_back_runningworks = new TapGestureRecognizer();
                tgr_back_runningworks.Tapped += btn_RunningWorksBackTapped;
                btn_back_runningworks.GestureRecognizers.Add(tgr_back_runningworks);

                // Bemerkung
                btn_alertmessage_container.GestureRecognizers.Clear();
                var tgr_alertmessage_container = new TapGestureRecognizer();
                tgr_alertmessage_container.Tapped += btn_ShowNoticePrioTapped;
                btn_alertmessage_container.GestureRecognizers.Add(tgr_alertmessage_container);
                btn_message_container.GestureRecognizers.Clear();
                var tgr_message_container = new TapGestureRecognizer();
                tgr_message_container.Tapped += btn_ShowNoticeTapped;
                btn_message_container.GestureRecognizers.Add(tgr_message_container);


                //ChecklistContainer
                btn_back_check.GestureRecognizers.Clear();
                var tgr_back_check = new TapGestureRecognizer();
                tgr_back_check.Tapped += CloseCheckA;
                btn_back_check.GestureRecognizers.Add(tgr_back_check);
                btn_back_check_signature.GestureRecognizers.Clear();
                var tgr_back_check_signature = new TapGestureRecognizer();
                tgr_back_check_signature.Tapped += CloseCheckA_Singature;
                btn_back_check_signature.GestureRecognizers.Add(tgr_back_check_signature);


                btn_exitwork.GestureRecognizers.Clear();
                var tgr_ExitWork = new TapGestureRecognizer();
                tgr_ExitWork.Tapped += DayOverTapped;
                btn_exitwork.GestureRecognizers.Add(tgr_ExitWork);



                //btn_back_pn.GestureRecognizers.Clear();
                //var tgr_back_pn = new TapGestureRecognizer();
                //tgr_back_pn.Tapped += btn_PN_BackTapped;
                //btn_back_pn.GestureRecognizers.Add(tgr_back_pn);


                btn_nachbuchen_back.GestureRecognizers.Clear();
                var tgr_btn_nachbuchen_back = new TapGestureRecognizer();
                tgr_btn_nachbuchen_back.Tapped += (object o, TappedEventArgs ev) =>
                {
                    if (AppModel.Instance.LastSelectedCategoryAgain == null)
                    {
                        btn_back_inBuildingOrder_category_showall_again_txt.Text = Services.LocalizationResourceManager.Instance["MainPage_ShowAll_Text"];
                        AppModel.Instance._showall_again_OrderCategory = false;
                        this.Focus(); ShowMainPage();
                    }
                    else
                    {
                        btn_nachbuchen_Tapped(AppModel.Instance.posAgain);
                    }
                };
                btn_nachbuchen_back.GestureRecognizers.Add(tgr_btn_nachbuchen_back);
                btn_nachbuchen_cat_back.GestureRecognizers.Clear();
                var tgr_nachbuchen_cat_back = new TapGestureRecognizer();
                tgr_nachbuchen_cat_back.Tapped += (object o, TappedEventArgs ev) => { btn_nachbuchen_Tapped(AppModel.Instance.posAgain); };
                btn_nachbuchen_cat_back.GestureRecognizers.Add(tgr_nachbuchen_cat_back);
                btn_nachbuchen.GestureRecognizers.Clear();
                var tgr_nachbuchen = new TapGestureRecognizer();
                tgr_nachbuchen.Tapped += (object o, TappedEventArgs ev) => { ShowNachbuchenPage(AppModel.Instance.posAgain); };
                btn_nachbuchen.GestureRecognizers.Add(tgr_nachbuchen);
                btn_nachbuchen_Produkte.GestureRecognizers.Clear();
                var tgr_produkt_nachbuchen = new TapGestureRecognizer();
                tgr_produkt_nachbuchen.Tapped += (object o, TappedEventArgs ev) => { btn_nachbuchen_Tapped(0); };
                btn_nachbuchen_Produkte.GestureRecognizers.Add(tgr_produkt_nachbuchen);
                btn_nachbuchen_Pos.GestureRecognizers.Clear();
                var tgr_nachbuchen_Pos = new TapGestureRecognizer();
                tgr_nachbuchen_Pos.Tapped += (object o, TappedEventArgs ev) => { btn_nachbuchen_Tapped(1); };
                btn_nachbuchen_Pos.GestureRecognizers.Add(tgr_nachbuchen_Pos);
                btn_showselected_pos_Again.GestureRecognizers.Clear();
                var tgr_showselected_pos_Again = new TapGestureRecognizer();
                tgr_showselected_pos_Again.Tapped += btn_AuswahlAnzeigen_Again;
                btn_showselected_pos_Again.GestureRecognizers.Add(tgr_showselected_pos_Again);


                btn_objectValuesNow.GestureRecognizers.Clear();
                var tgr_btn_objectValuesNow = new TapGestureRecognizer();
                tgr_btn_objectValuesNow.Tapped += btn_objectValuesNowTapped;
                btn_objectValuesNow.GestureRecognizers.Add(tgr_btn_objectValuesNow);
                btn_objectValuesToday.GestureRecognizers.Clear();
                var tgr_btn_objectValuesToday = new TapGestureRecognizer();
                tgr_btn_objectValuesToday.Tapped += btn_objectValuesTodayTapped;
                btn_objectValuesToday.GestureRecognizers.Add(tgr_btn_objectValuesToday);
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error("Error in InitStartPageHandlers(MainPage): " + ex.Message + " | Stacktrace: " + ex.StackTrace);
            }
        }

        /*******************/
        /* LAST  BUILDINGS */
        /*******************/
        public async void SetLastBuilding()
        {
            lastBuilding_Container.IsVisible = (AppModel.Instance.LastBuilding != null);
            lastBuilding_ContainerBottom.IsVisible = (AppModel.Instance.LastBuilding != null);

            lastBuilding_info_Container.IsVisible = true;
            last_building_addressZipCity.IsVisible = true;
            btn_buildingorder_container.IsVisible = true;
            btn_inwork_container.IsVisible = true;

            btn_objektinfo_container.IsVisible = (AppModel.Instance.LastBuilding != null && !String.IsNullOrWhiteSpace(AppModel.Instance.LastBuilding.notiz));

            // bool isTicketInWork = AppModel.Instance.allPositionInWork != null && AppModel.Instance.allPositionInWork.ticket != null && AppModel.Instance.allPositionInWork.ticketLeistung != null;
            bool isTicketWithOUTAuftragInWork = AppModel.Instance.allPositionInWork != null 
                && AppModel.Instance.allPositionInWork.ticket != null 
                && AppModel.Instance.allPositionInWork.ticketLeistung != null;

            bool isTicketWithAuftragInWork = AppModel.Instance.allPositionInWork != null 
                && AppModel.Instance.allPositionInWork.ticket != null 
                && AppModel.Instance.allPositionInWork.ticket.auftragid > 0;

            bool isTicketWithObjektInWork = AppModel.Instance.allPositionInWork != null
                && AppModel.Instance.allPositionInWork.ticket != null
                && AppModel.Instance.allPositionInWork.ticket.objektid > 0;

            if (isTicketWithAuftragInWork || isTicketWithOUTAuftragInWork)
            {
                SelectedTicket = AppModel.Instance.allPositionInWork.ticket;
            }

            btn_buildingorder_container.IsVisible = AppModel.Instance.LastBuilding != null;
            btn_exitwork.IsVisible = AppModel.Instance.allPositionInWork == null;

            // von Ticketview wieder zurücksetzten
            editticket_container.IsVisible = false;
            editticket_container.Margin = new Thickness(0,0,0,0);
            editticket_nav_container.IsVisible = true;
            // von Ticketview wieder zurücksetzten
            RunningWorksPage_Container.IsVisible = false;
            btn_RunningWorksOverP_Name.IsVisible = false;
            RunningWorksPage_head_Container.IsVisible = true;
            RunningWorksPage_Container.Margin = new Thickness(0, 0, 0, 0);

            if (false && isTicketWithOUTAuftragInWork && !isTicketWithAuftragInWork)
            {
                // Tickets OHNE Auftrag

                editticket_container.IsVisible = true;
                editticket_container.Margin = new Thickness(0, 112, 0, 0);
                ShowRunningTicketWorksView(null, null);// Eingeschränke View zeigen!
                editticket_nav_container.IsVisible = false; 
                ticket_startnow_btn.IsVisible = false;
                ticket_closenow_btn.IsVisible = true;
                LoadTicketChat(AppModel.Instance.allPositionInWork.ticket);
                // Plan zeigen/ ausblenden
                ObjektPlanWeekMobil_Stack_Spacer.IsVisible = false;

                lastBuilding_info_Container.IsVisible = isTicketWithObjektInWork; 
                last_building_addressZipCity.IsVisible = isTicketWithObjektInWork; 
                MainView_Container.IsVisible = false;
                
                // BTN Aktuelle Leistung in Arbeit (Ticket) zeigen
                btn_ticketinwork_container.IsVisible = true;

                btn_inwork_container.IsVisible = false;
                btn_nachbuchen_container.IsVisible = false;
                btn_regist.IsVisible = AppModel.Instance.allPositionInWork == null;
                btn_regist_info.IsVisible = AppModel.Instance.allPositionInWork != null;

                btn_objScan.IsVisible = false;
                btn_objNotScan.IsVisible = false;
                btn_objScanB.IsVisible = false;

                if (AppModel.Instance.allPositionInWork != null)
                {
                    btn_buildingorder_container.IsVisible = false;
                    btn_exitwork.IsVisible = false;
                    // Erstmal deaktiviert, da implementierung noch gemacht werden mus für das Stopen der laufenden und dann wieder die Neuen 
                    var ts = (DateTime.Now - new DateTime(AppModel.Instance.allPositionInWork.startticks));
                    ticketinwork_starttime_text.Text = (ts.TotalDays > 1 ? ts.ToString("%d") + "T " : "") + ts.ToString(@"hh\:mm");

                    if (AppModel.Instance.allPositionInWork.ticketLeistung != null)
                    {
                        ticketinwork_start_count_text.Text = "1";
                    }
                    if (AppModel.Instance.allPositionInWork.ticket.auftragid > 0 && AppModel.Instance.allPositionInWork.leistungen != null)
                    {
                        ticketinwork_start_count_text.Text = "" +AppModel.Instance.allPositionInWork.leistungen.Count();
                    }
                }

                btn_PlanTabCTapped(null, null);
            }
            //else if (!isTicketWithOUTAuftragInWork && isTicketWithAuftragInWork)
            else if (isTicketWithOUTAuftragInWork || isTicketWithAuftragInWork)
            {
                // Ticket MIT Auftrag

                //editticket_container.IsVisible = true;
                //editticket_container.Margin = new Thickness(0, 112, 0, 0);
                //xShowRunningTicketWorksView(null, null);// Eingeschränke View zeigen!
                editticket_nav_container.IsVisible = false;
                ticket_startnow_btn.IsVisible = false;
                ticket_closenow_btn.IsVisible = true;
                LoadTicketChat(AppModel.Instance.allPositionInWork.ticket);
                // Plan zeigen/ ausblenden
                ObjektPlanWeekMobil_Stack_Spacer.IsVisible = true;

                lastBuilding_Container.IsVisible = true;
                lastBuilding_info_Container.IsVisible = isTicketWithObjektInWork;
                last_building_addressZipCity.IsVisible = isTicketWithObjektInWork;
                MainView_Container.IsVisible = true;

                // BTN Aktuelle Leistung in Arbeit (Ticket) zeigen
                btn_ticketinwork_container.IsVisible = true;
                btn_inwork_container.IsVisible = false;
                btn_nachbuchen_container.IsVisible = isTicketWithAuftragInWork; 

                // Anzeige im Menu - false noch Arbeiten Offen
                btn_regist.IsVisible = AppModel.Instance.allPositionInWork == null;
                btn_regist_info.IsVisible = AppModel.Instance.allPositionInWork != null;

                btn_objScan.IsVisible = false;
                btn_objNotScan.IsVisible = false;
                btn_objScanB.IsVisible = false;

                if (AppModel.Instance.allPositionInWork != null)
                {
                    btn_buildingorder_container.IsVisible = false;
                    btn_exitwork.IsVisible = false;
                    // Erstmal deaktiviert, da implementierung noch gemacht werden mus für das Stopen der laufenden und dann wieder die Neuen 
                    var ts = (DateTime.Now - new DateTime(AppModel.Instance.allPositionInWork.startticks));
                    ticketinwork_starttime_text.Text = (ts.TotalDays > 1 ? ts.ToString("%d") + "T " : "") + ts.ToString(@"hh\:mm");

                    if (AppModel.Instance.allPositionInWork.ticketLeistung != null)
                    {
                        ticketinwork_start_count_text.Text = "1";
                    }
                    if (AppModel.Instance.allPositionInWork.ticket.auftragid > 0 && AppModel.Instance.allPositionInWork.leistungen != null)
                    {
                        ticketinwork_start_count_text.Text = "" + AppModel.Instance.allPositionInWork.leistungen.Count();
                    }
                }
                // Tab für Ticket in Arbeit anzeigen
                btn_PlanTabCTapped(null, null);
            }

            else
            {
                // Plan zeigen/ ausblenden
                ObjektPlanWeekMobil_Stack_Spacer.IsVisible = true;

                MainView_Container.IsVisible = true;
                lastBuilding_info_Container.IsVisible = true;
                last_building_addressZipCity.IsVisible = true;

                ticket_startnow_btn.IsVisible = true;
                ticket_closenow_btn.IsVisible = false;

                btn_ticketinwork_container.IsVisible = false;
                btn_inwork_container.IsVisible = AppModel.Instance.allPositionInWork != null;
                btn_nachbuchen_container.IsVisible = AppModel.Instance.allPositionInWork != null;
                btn_regist.IsVisible = AppModel.Instance.allPositionInWork == null;
                btn_regist_info.IsVisible = AppModel.Instance.allPositionInWork != null;

                // zurücksetzen von TicketInWork zu TickteListe
                //if (frame_planConCInWork.IsVisible)
                //{
                //    ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;
                //    box_buildingInformation2.IsVisible = true;
                //    frame_planConC.IsVisible = true;
                //    frame_planConCInWork.IsVisible = false;
                //}

                // Trennlinie zeigen
                if (AppModel.Instance.AppControll.direktBuchenPos)
                {
                    btn_objScan.IsVisible = false;
                    btn_objNotScan.IsVisible = (AppModel.Instance.LastBuilding == null || AppModel.Instance.allPositionInWork == null);
                    btn_objScanB.IsVisible = (AppModel.Instance.LastBuilding == null || AppModel.Instance.allPositionInWork == null);
                }
                else
                {
                    btn_objScan.IsVisible = (AppModel.Instance.LastBuilding == null || AppModel.Instance.allPositionInWork == null);
                    btn_objNotScan.IsVisible = false;
                    btn_objScanB.IsVisible = false;
                }


                if (AppModel.Instance.allPositionInWork != null)
                {
                    btn_buildingorder_container.IsVisible = false;
                    btn_exitwork.IsVisible = false;
                    // Erstmal deaktiviert, da implementierung noch gemacht werden mus für das Stopen der laufenden und dann wieder die Neuen 
                    var ts = (DateTime.Now - new DateTime(AppModel.Instance.allPositionInWork.startticks));
                    inwork_starttime_text.Text = (ts.TotalDays > 1 ? ts.ToString("%d") + "T " : "") + ts.ToString(@"hh\:mm");

                    if (AppModel.Instance.allPositionInWork.leistungen != null)
                    {
                        inwork_start_count_text.Text = "" + AppModel.Instance.allPositionInWork.leistungen.Count;
                    }
                    if (AppModel.Instance.allPositionInWork.ticket != null && AppModel.Instance.allPositionInWork.ticketLeistung != null)
                    {
                        inwork_start_count_text.Text = "1";
                    }
                    if (AppModel.Instance.allPositionInWork.ticket != null)
                    {
                        //TODO: inwork_start_count_text.Text = "1";
                    }
                }


            }


            ObjektPlanWeekMobil_Stack_A.Margin = new Thickness(2, (AppModel.Instance.allPositionInWork == null ? 20 : 0), 2, 0);

            //// Plan zeigen/ ausblenden
            //if (btn_nachbuchen_container.IsVisible)
            //{
            //    //HidePlaningView(); 
            //    // ObjektPlanWeekMobil_Stack_Spacer.IsVisible = true; 
            //}
            //else
            //{
            //    //SetAppControll();
            //    // ObjektPlanWeekMobil_Stack_Spacer.IsVisible = false; 
            //}



            if (AppModel.Instance.LastBuilding != null)
            {
                last_building_name.IsVisible = !String.IsNullOrWhiteSpace(AppModel.Instance.LastBuilding.objektname);
                //last_building_addressZipCity.IsVisible = !String.IsNullOrWhiteSpace(AppModel.Instance.LastBuilding.objektname);
                last_building_name.Text = AppModel.Instance.LastBuilding.objektname;
                last_building_address.Text = AppModel.Instance.LastBuilding.strasse + " " + AppModel.Instance.LastBuilding.hsnr;
                var la = AppModel.Instance.LastBuilding.land.Length > 2 ? AppModel.Instance.LastBuilding.land.Substring(0, 3) : ((String.IsNullOrWhiteSpace(AppModel.Instance.LastBuilding.land) ? "" : AppModel.Instance.LastBuilding.land));
                last_building_zip_city.Text = (String.IsNullOrWhiteSpace(la) ? "" : la + " ") + AppModel.Instance.LastBuilding.plz + " " + AppModel.Instance.LastBuilding.ort;

                // MainPage Badge in Ausgewähltes Objekt
                double _prio = 100000000;
                AppModel.Instance.LastBuilding.ArrayOfAuftrag.ForEach(order =>
                {
                    order.kategorien.ForEach(c =>
                    {
                        c.leistungen.ForEach(l =>
                        {
                            l.prio = Prio.GetLeistungPrio(l, AppModel.Instance);
                            _prio = Math.Min(_prio, l.prio.days);
                        });
                    });
                });
                // Zeige Heute und Fällige 
                btn_buildingorderToTime_count.IsVisible = (_prio < 1);
                btn_buildingorderToTime_counttext.Text = "" + _prio;

            }

            var dayOverLast = DayOverWSO.LoadLast(AppModel.Instance);
            if (dayOverLast != null)
            {
                var dt = new DateTime(dayOverLast.endticks);
                dayOverLastDate.Text = dt.ToString("dd.MM.yyyy") + " - " + dt.ToString("HH:mm");
            }
        }

        /*******************/
        /* CHECK BUILDINGS */
        /*******************/
        private async void SyncBuilding(bool manuellSync = false)
        {
            if (manuellSync || String.IsNullOrWhiteSpace(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks))
            {
                SyncBuildingManuell(true);
            }
            else
            {
                if (long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) < DateTime.Now.AddDays(-4).Ticks)
                {
                    SyncBuildingManuell(true);
                }
                else
                {
                    FastSync();
                }
            }
            // Checlisten Count setzen
            SetChecksCount();
        }

        private async void CheckForBuildingFailed(IpmBuildingResponse ipmBuildingResponse)
        {
            if (AppModel.Instance.AllBuildings == null || AppModel.Instance.AllBuildings.Count == 0)
            {
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ObjectCheckNotPossible_Title"],
                    ipmBuildingResponse != null ? ipmBuildingResponse.message : Services.LocalizationResourceManager.Instance["MainPage_MustGoOnlineError_Message"], Services.LocalizationResourceManager.Instance["Common_Back_Upper"]);
            }
        }
        private void SyncBuildingDone(IpmBuildingResponse ipmBuildingResponse)
        {
            ipmBuildingResponse.builgings.ForEach(b => { BuildingWSO.Save(AppModel.Instance, b); });
            AppModel.Instance.AllBuildings = ipmBuildingResponse.builgings.OrderBy(o => o.id).ToList();
            AppModel.Instance.InitBuildingsAgain();
            SetLastBuilding();
        }

        /// <summary>
        /// Starts the building sync (Gebäude + Aufträge) with background protection.
        /// On Android: Starts ForegroundService which handles the sync
        /// On iOS: Disables IdleTimer and runs sync on UI thread
        /// Progress and completion are communicated back via SyncCoordinator events.
        /// </summary>
        private async void SyncBuildingManuell(bool manuellSync = false)
        {
            try
            {
                popupContainer.IsVisible = true;
                popupContainer_count.Text = string.Format(Services.LocalizationResourceManager.Instance["MainPage_SyncProgress_Format"], 0);
                await Task.Delay(1);

                // Get or initialize the background sync service
                if (_backgroundSyncService == null)
                {
                    try
                    {
                        _backgroundSyncService = IPlatformApplication.Current?.Services?.GetService<iPMCloud.Mobile.Services.IBackgroundSyncService>();
                    }
                    catch (Exception ex)
                    {
                        AppModel.Logger?.Warn($"Could not resolve IBackgroundSyncService: {ex.Message}");
                    }
                }

                // Always unsubscribe before subscribing to prevent duplicate registrations
                iPMCloud.Mobile.Services.SyncCoordinator.ProgressChanged -= OnSyncProgress;
                iPMCloud.Mobile.Services.SyncCoordinator.SyncCompleted -= OnSyncCompleted;
                iPMCloud.Mobile.Services.SyncCoordinator.ProgressChanged += OnSyncProgress;
                iPMCloud.Mobile.Services.SyncCoordinator.SyncCompleted += OnSyncCompleted;

                // Start background protection and sync
                bool protectionStarted = false;
                if (_backgroundSyncService != null)
                {
                    protectionStarted = await _backgroundSyncService.StartSyncProtectionAsync();
                    AppModel.Logger?.Info($"Background sync protection started: {protectionStarted}");
                }

                // On Android, the ForegroundService handles the sync.
                // On iOS/other platforms, we run it here with IdleTimer disabled.
#if !ANDROID
                    // iOS and other platforms: run sync here with background protection (IdleTimer disabled)
                    Task.Run(() => iPMCloud.Mobile.Services.SyncCoordinator.Instance.RunAsync())
                        .ContinueWith(t =>
                        {
                            if (t.IsFaulted)
                                AppModel.Logger.Error("SyncBuildingManuell Task faulted: " + t.Exception?.GetBaseException()?.Message);
                        }, TaskContinuationOptions.OnlyOnFaulted);
#else
                // Android: Sync is handled by SyncForegroundService (already started above)
                // Do not start sync here to avoid duplicate execution
                AppModel.Logger?.Info("Android: Sync delegated to SyncForegroundService");
#endif

            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"Method => MainPage-SyncBuildingManuell(catch): {ex.Message} | StackTrace: {ex.StackTrace}");
                AppModel.Instance.InclFilesAsJson = true;
                var ok = AppModel.Instance.SendLogZipFile();
                await Task.Delay(2000);

                // Ensure UI is reset in case of error
                try
                {
                    popupContainer.IsVisible = false;
                }
                catch { }
            }
        }

        /// <summary>Updates the progress popup text during sync.</summary>
        private void OnSyncProgress(object sender, iPMCloud.Mobile.Services.SyncProgressEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                try { popupContainer_count.Text = e.StatusText; }
                catch (Exception ex) { AppModel.Logger.Warn("OnSyncProgress UI: " + ex.Message); }
            });
        }

        /// <summary>Called when SyncCoordinator finishes (success or failure).</summary>
        private void OnSyncCompleted(object sender, iPMCloud.Mobile.Services.SyncCompletedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    // Always unsubscribe first
                    iPMCloud.Mobile.Services.SyncCoordinator.ProgressChanged -= OnSyncProgress;
                    iPMCloud.Mobile.Services.SyncCoordinator.SyncCompleted -= OnSyncCompleted;

#if !ANDROID
                    // On iOS and other non-Android platforms, stop the background protection
                    // (On Android, the ForegroundService stops itself)
                    if (_backgroundSyncService != null && _backgroundSyncService.IsActive)
                    {
                        try
                        {
                            await _backgroundSyncService.StopSyncProtectionAsync();
                            AppModel.Logger?.Info("Background sync protection stopped (iOS)");
                        }
                        catch (Exception ex)
                        {
                            AppModel.Logger?.Error($"Error stopping background sync protection: {ex.Message}");
                        }
                    }
#endif

                    if (e.Success && e.Response != null)
                    {
                        // AppControll UI refresh (data was already saved by SyncCoordinator)
                        SetAppControll();
                        UpdateSyncCounter(100d);
                        box_buildingInformation.Children.Clear();
                        box_buildingInformation.Children.Add(BuildingWSO.GetBuildingInformation(AppModel.Instance, DateTime.Now));
                        await SyncNewBuildingManuell_nextAsync(e.Response);
                    }
                    else
                    {
                        // Synchronisierung FAILED
                        AppModel.Logger.Warn("WARN: iPM.Mobile Error (0): Sync FEHLGESCHLAGEN  => NewSyncBuilding: " + e.ErrorMessage);
                        popupContainer.IsVisible = false;
                        await Task.Delay(1);
                        if (e.ErrorMessage == "Nicht vollständig synchronisiert")
                        {
                            popupContainerSyncFaild.IsVisible = true;
                        }
                        else
                        {
                            CheckForNewBuildingFailed(e.Response);
                            await Load_PlanTabsAsync(((int)DateTime.Now.DayOfWeek));

                            var dt = String.IsNullOrEmpty(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) ?
                                DateTime.Now.AddDays(-2) : new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
                            box_buildingInformation.Children.Clear();
                            box_buildingInformation.Children.Add(BuildingWSO.GetBuildingInformation(AppModel.Instance, dt));
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Error($"Method => MainPage-OnSyncCompleted(catch): {ex.Message} | StackTrace: {ex.StackTrace}");

                    // Ensure UI is in a consistent state even if an error occurs
                    try
                    {
                        popupContainer.IsVisible = false;
                    }
                    catch { }
                }
                finally
                {
                    __isFirstInit = false;
                }
            });
        }
        private async void UpdateSyncCounter(double pr)
        {
            popupContainer_count.Text = string.Format(Services.LocalizationResourceManager.Instance["MainPage_SyncProgress_Format"], pr.ToString("###,##"));
            await Task.Delay(1);
        }

        /// <summary>
        /// Async version of SyncNewBuildingManuell_next to properly handle async/await chain
        /// </summary>
        private async Task SyncNewBuildingManuell_nextAsync(IpmNewSyncResponse ipmNewBuildingResponse)
        {
            try
            {
                // Erfolgreich synchronisiert
                // AppModel.Logger.Info("Info: Sync war erfolgreich => SyncBuilding");
                AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks = DateTime.Now.Ticks.ToString();
                //var dt = new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
                AppModel.Instance.SettingModel.SaveSettings();

                BuildingWSO.DeleteBuildings(ipmNewBuildingResponse.deletedBuidlings);

                if (AppModel.Instance.AppControll.lang == "de" || !AppModel.Instance.AppControll.translation)
                {
                    NewSyncBuildingDone(ipmNewBuildingResponse);
                    AppModel.Instance.SetAllKategorieNames();
                }
                else
                {
                    //Sync und Übersetzen
                    var _ = await translateAfterSyncedBuildings(AppModel.Instance.AppControll.lang, ipmNewBuildingResponse.builgings, AppModel.Instance.Lang.lang != AppModel.Instance.AppControll.lang);
                    AppModel.Instance.AllBuildings = ipmNewBuildingResponse.builgings.OrderBy(o => o.id).ToList();
                    AppModel.Instance.InitBuildingsAgain();
                    SetLastBuilding();
                    AppModel.Instance.SetAllKategorieNames();
                }

                if (AppModel.Instance.Lang.lang != AppModel.Instance.AppControll.lang)
                {
                    AppModel.Instance.Lang.lang = AppModel.Instance.AppControll.lang;
                    Lang.Save(AppModel.Instance.Lang);
                }

                AppModel.Instance.ApplyBackendLanguage();


                popupContainer.IsVisible = false;
                await Task.Delay(1000);
                //********* Update Plandaten 
                await Load_PlanTabsAsync(((int)DateTime.Now.DayOfWeek));

            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"Method => MainPage-SyncNewBuildingManuell_nextAsync(catch): {ex.Message} | StackTrace: {ex.StackTrace}");
                AppModel.Instance.InclFilesAsJson = false;
                throw; // Re-throw to be caught by OnSyncCompleted's catch block
            }
        }


        private async void CheckForNewBuildingFailed(IpmNewSyncResponse ipmNewBuildingResponse)
        {
            if (AppModel.Instance.AllBuildings == null || AppModel.Instance.AllBuildings.Count == 0)
            {
                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_ObjectCheckNotPossible_Title"],
                    ipmNewBuildingResponse != null ? ipmNewBuildingResponse.message : Services.LocalizationResourceManager.Instance["MainPage_OnlineConnectionNotPossible_Message"], Services.LocalizationResourceManager.Instance["Common_Back_Upper"]);
            }
        }
        private void NewSyncBuildingDone(IpmNewSyncResponse ipmNewBuildingResponse)
        {
            ipmNewBuildingResponse.builgings.ForEach(b => { BuildingWSO.Save(AppModel.Instance, b); });
            AppModel.Instance.AllBuildings = ipmNewBuildingResponse.builgings.OrderBy(o => o.id).ToList();
            AppModel.Instance.InitBuildingsAgain();
            SetLastBuilding();
        }

        public async void FastSync(bool run = false)
        {
            var dt = String.IsNullOrEmpty(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) ?
                DateTime.Now.AddDays(-2) : new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
            if (run || dt.AddHours(AppModel.Instance.SettingModel.SettingDTO.SyncTimeHours) < DateTime.Now) //(dt.AddHours(4) < DateTime.Now || manuellSync)
            {
                //AppModel.Logger.Info("Info: STARTE FastSync Objekte/Auftraege/Leistungen/weitere... => FastSync");
                // Objekte sycnen erforderlich nach 12 Stunden
                popupContainer.IsVisible = true;
                await Task.Delay(1);

                IpmBuildingResponse fastSyncResponse = await Task.Run(() => { return AppModel.Instance.Connections.IpmFastSync(); });
                if (fastSyncResponse == null || !fastSyncResponse.success)
                {
                    // Synchronisierung FAILED
                    AppModel.Logger.Warn("WARN: iPM.Mobile Error (0): FastSync FEHLGESCHLAGEN  => FastSync" +
                        (fastSyncResponse != null ? fastSyncResponse.message : ""));
                    popupContainer.IsVisible = false;
                    await Task.Delay(1);
                    //********* Update Plandaten 
                    __isFirstInit = false;
                    Load_PlanTabs(((int)DateTime.Now.DayOfWeek));
                }
                else
                {
                    if (fastSyncResponse.AppControll != null)
                    {
                        AppModel.Instance.AppControll = fastSyncResponse.AppControll;
                        if (AppModel.Instance.AppControll == null) { AppModel.Instance.AppControll = new AppControll(); }
                        AppControll.Save(AppModel.Instance, AppModel.Instance.AppControll);
                        SetAppControll();
                    }

                    // Erfolgreich synchronisiert
                    //AppModel.Logger.Info("Info: FastSync war erfolgreich => FastSync");
                    AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks = DateTime.Now.Ticks.ToString();
                    //dt = new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
                    AppModel.Instance.SettingModel.SaveSettings();

                    //BuildingWSO.DeleteBuildings(fastSyncResponse.deletedBuidlings);

                    // Sprache hat sich geändert 
                    if (AppModel.Instance.Lang.lang != AppModel.Instance.AppControll.lang && AppModel.Instance.AppControll.translation)
                    {
                        SyncBuildingManuell(true);
                        return;
                    }
                    else
                    {
                        if (AppModel.Instance.AppControll.lang == "de" || !AppModel.Instance.AppControll.translation)
                        {
                            FastSyncUpdate(fastSyncResponse, true);
                            AppModel.Instance.SetAllKategorieNames();
                        }
                        else
                        {
                            //Sync und Übersetzen
                            var _ = await translateAfterSyncedBuildings(AppModel.Instance.AppControll.lang, fastSyncResponse.builgings, AppModel.Instance.Lang.lang != AppModel.Instance.AppControll.lang);
                            FastSyncUpdate(fastSyncResponse, false);
                            AppModel.Instance.SetAllKategorieNames();
                        }
                    }

                    if (AppModel.Instance.Lang.lang != AppModel.Instance.AppControll.lang)
                    {
                        AppModel.Instance.Lang.lang = AppModel.Instance.AppControll.lang;
                        Lang.Save(AppModel.Instance.Lang);
                    }


                    popupContainer.IsVisible = false;
                    await Task.Delay(1);

                    //********* Update Plandaten
                    __isFirstInit = false;
                    Load_PlanTabs(((int)DateTime.Now.DayOfWeek));
                    var dts = String.IsNullOrEmpty(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) ?
                        DateTime.Now.AddDays(-2) : new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
                    box_buildingInformation.Children.Clear();
                    box_buildingInformation.Children.Add(BuildingWSO.GetBuildingInformation(AppModel.Instance, dts));
                }
            }
            else
            {
                __isFirstInit = false;
                Load_PlanTabs(((int)DateTime.Now.DayOfWeek));
                var dtss = String.IsNullOrEmpty(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks) ?
                    DateTime.Now.AddDays(-2) : new DateTime(long.Parse(AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks));
                box_buildingInformation.Children.Clear();
                box_buildingInformation.Children.Add(BuildingWSO.GetBuildingInformation(AppModel.Instance, dtss));
            }
        }
        private void FastSyncUpdate(IpmBuildingResponse fastSyncResponse, bool saveBuildingByNotTranslation)
        {
            if (fastSyncResponse.builgings != null)
            {
                fastSyncResponse.builgings.ForEach(b =>
                {
                    if (b.del == 0 && b.ArrayOfAuftrag != null && b.ArrayOfAuftrag.Count > 0)
                    {
                        bool isKategories = false;
                        bool isLeistungen = false;
                        foreach (var auf in b.ArrayOfAuftrag)
                        {
                            if (auf.kategorien != null && auf.kategorien.Count > 0)
                            {
                                isKategories = true;
                                auf.kategorien.ForEach(k =>
                                {
                                    if (k.leistungen != null && k.leistungen.Count > 0)
                                    {
                                        isLeistungen = true;
                                    }
                                });
                            }
                        }
                        if (isLeistungen)
                        {
                            if (saveBuildingByNotTranslation) { BuildingWSO.Save(AppModel.Instance, b); }
                            var i = AppModel.Instance.AllBuildings.FindIndex(f => f.id == b.id);
                            if (i > -1)
                            {
                                AppModel.Instance.AllBuildings[i] = b;
                            }
                            else
                            {
                                AppModel.Instance.AllBuildings.Add(b);
                            }
                        }
                        else
                        {
                            if (isKategories)
                            {
                                AppModel.Logger.Warn("WARN: FastSync - Aufträge ohne Leistungen: Objekt:" + b.id + " " +
                                    b.plz + " " + b.ort + " - " + b.strasse + " " + b.hsnr);
                            }
                            else
                            {
                                AppModel.Logger.Warn("WARN: FastSync - Aufträge ohne Kategorien: Objekt: " + b.id + " " +
                                    b.plz + " " + b.ort + " - " + b.strasse + " " + b.hsnr);
                            }
                        }
                    }
                    else
                    {
                        AppModel.Logger.Warn("WARN: FastSync - Objekt gelöscht oder keine Aufträge vorhanden: " + b.id + " " +
                            b.plz + " " + b.ort + " - " + b.strasse + " " + b.hsnr);
                        BuildingWSO.DeleteBuilding(b.id);
                        AppModel.Instance.AllBuildings.Remove(b);
                    }
                });
                //AppModel.Instance.AllBuildings.ForEach(b =>
                //{
                //    if (b.del > 0 || b.ArrayOfAuftrag.Count == 0)
                //    {
                //        BuildingWSO.DeleteBuilding(b.id);
                //    }
                //});
                //AppModel.Instance.AllBuildings.Remove All(b => b.del > 0 || b.ArrayOfAuftrag.Count == 0);
                AppModel.Instance.AllBuildings = AppModel.Instance.AllBuildings.OrderBy(o => o.id).ToList();
                AppModel.Instance.InitBuildingsAgain();
                SetLastBuilding();
            }

        }


        public async void FastSyncAfterTicketReload(List<Int32> auftragids)
        {
            popupContainer.IsVisible = true;
            await Task.Delay(1);

            IpmBuildingResponse fastSyncResponse = await AppModel.Instance.Connections.IpmFastSyncTicket(auftragids); 
            if (fastSyncResponse == null || !fastSyncResponse.success)
            {
                // Synchronisierung FAILED
                AppModel.Logger.Warn("WARN: iPM.Mobile Error (0): Auftrag für Ticket laden - FEHLGESCHLAGEN  => FastSyncAfterTicketReload" +
                    (fastSyncResponse != null ? fastSyncResponse.message : ""));
                popupContainer.IsVisible = false;
                await Task.Delay(1);

                await DisplayAlertAsync(Services.LocalizationResourceManager.Instance["MainPage_TicketOrder_Title"],
                    Services.LocalizationResourceManager.Instance["MainPage_TicketOrderLoadFailed_Message"], Services.LocalizationResourceManager.Instance["Common_OK"]);
            }
            else
            {
                AppModel.Instance.SettingModel.SettingDTO.LastBuildingSyncedDateTimeTicks = DateTime.Now.Ticks.ToString();
                AppModel.Instance.SettingModel.SaveSettings();
                if (AppModel.Instance.AppControll.lang != "de" && AppModel.Instance.AppControll.translation)
                {
                    var _ = await translateAfterSyncedBuildings(AppModel.Instance.AppControll.lang, fastSyncResponse.builgings, AppModel.Instance.Lang.lang != AppModel.Instance.AppControll.lang);
                }
                FastSyncUpdateAfterTicketReload(fastSyncResponse);
                AppModel.Instance.SetAllKategorieNames();

                popupContainer.IsVisible = false;
                await Task.Delay(1);
            }
        }
        private void FastSyncUpdateAfterTicketReload(IpmBuildingResponse fastSyncResponse)
        {
            bool hasChanged = false;
            if (fastSyncResponse.builgings != null && fastSyncResponse.builgings.Count > 0)
            {
                fastSyncResponse.builgings.ForEach(b =>
                {
                    if (b.del == 0 && b.ArrayOfAuftrag != null && b.ArrayOfAuftrag.Count > 0)
                    {
                        bool isKategories = false;
                        bool isLeistungen = false;
                        foreach (var auf in b.ArrayOfAuftrag)
                        {
                            if (auf.kategorien != null && auf.kategorien.Count > 0)
                            {
                                isKategories = true;
                                auf.kategorien.ForEach(k =>
                                {
                                    if (k.leistungen != null && k.leistungen.Count > 0)
                                    {
                                        isLeistungen = true;
                                    }
                                });
                            }
                        }
                        if (isLeistungen)
                        {
                            var i = AppModel.Instance.AllBuildings.FindIndex(f => f.id == b.id);
                            if (i > -1)
                            {
                                if (AppModel.Instance.AllBuildings[i].ArrayOfAuftrag == null)
                                {
                                    AppModel.Instance.AllBuildings[i].ArrayOfAuftrag = new List<AuftragWSO>();
                                }
                                var list = AppModel.Instance.AllBuildings[i].ArrayOfAuftrag;
                                foreach (var auftrag in b.ArrayOfAuftrag)
                                {
                                    int index = list.FindIndex(x => x.id == auftrag.id);

                                    if (index >= 0)
                                        list[index] = auftrag; // Überschreiben
                                    else
                                        list.Add(auftrag);     // Hinzufügen
                                }
                                BuildingWSO.Save(AppModel.Instance, AppModel.Instance.AllBuildings[i]);
                            }
                            else
                            {
                                AppModel.Instance.AllBuildings.Add(b);
                                BuildingWSO.Save(AppModel.Instance, b);
                            }
                            hasChanged = true;
                        }
                        else
                        {
                            if (isKategories)
                            {
                                AppModel.Logger.Warn("WARN: FastSyncTicket - Aufträge ohne Leistungen: Objekt:" + b.id + " " +
                                    b.plz + " " + b.ort + " - " + b.strasse + " " + b.hsnr);
                            }
                            else
                            {
                                AppModel.Logger.Warn("WARN: FastSyncTicket - Aufträge ohne Kategorien: Objekt: " + b.id + " " +
                                    b.plz + " " + b.ort + " - " + b.strasse + " " + b.hsnr);
                            }
                        }
                    }
                    //else
                    //{
                    //    AppModel.Logger.Warn("WARN: FastSyncTicket - Objekt gelöscht oder keine Aufträge vorhanden: " + b.id + " " +
                    //        b.plz + " " + b.ort + " - " + b.strasse + " " + b.hsnr);
                    //    BuildingWSO.DeleteBuilding(b.id);
                    //    AppModel.Instance.AllBuildings.Remove(b);
                    //}
                });
                if (hasChanged)
                {
                    AppModel.Instance.AllBuildings.Sort((a, b) => a.id.CompareTo(b.id));
                    AppModel.Instance.InitBuildingsAgain();
                }
                SetLastBuilding();
            }

        }




        private bool __isFirstInit = false;
        public async void CheckAllSyncFromUpload(bool isFirstInit = false)
        {
            __isFirstInit = isFirstInit;
            var pendingUploads = AppModel.Instance.GetOpenUploadsCount();
            if (pendingUploads <= 0 && !__isFirstInit)
            {
                ReloadPlanData(0);
                return;
            }

            if (pendingUploads > 0)
            {
                iPMCloud.Mobile.Services.UploadCoordinator.ProgressChanged -= OnUploadProgress;
                iPMCloud.Mobile.Services.UploadCoordinator.UploadCompleted -= OnUploadCompleted;
                iPMCloud.Mobile.Services.UploadCoordinator.ProgressChanged += OnUploadProgress;
                iPMCloud.Mobile.Services.UploadCoordinator.UploadCompleted += OnUploadCompleted;

                if (_uploadService == null)
                {
                    try
                    {
                        _uploadService = IPlatformApplication.Current?.Services
                            ?.GetService<iPMCloud.Mobile.Services.IUploadService>();
                    }
                    catch (Exception ex)
                    {
                        AppModel.Logger.Warn("IUploadService DI lookup: " + ex.Message);
                    }

                    if (_uploadService == null)
                    {
#if ANDROID
                        _uploadService = new iPMCloud.Mobile.Platforms.Android.AndroidUploadService();
#elif IOS
                    _uploadService = new iPMCloud.Mobile.Platforms.iOS.iOSUploadService();
#endif
                    }
                }

#if IOS
            DeviceDisplay.Current.KeepScreenOn = true;
#endif
                if (!await EnsureNotificationPermissionForForegroundWorkAsync())
                {
                    //overlay.IsVisible = false;
                    return;
                }

                _uploadService?.StartUploads();
            }
        }

        private async Task<bool> EnsureNotificationPermissionForForegroundWorkAsync()
        {
#if ANDROID
            if (DeviceInfo.Version.Major >= 13)
            {
                var status = await MainThread.InvokeOnMainThreadAsync(() =>
                    Permissions.CheckStatusAsync<Permissions.PostNotifications>());

                if (status != PermissionStatus.Granted)
                {
                    status = await MainThread.InvokeOnMainThreadAsync(() =>
                        Permissions.RequestAsync<Permissions.PostNotifications>());
                }

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlertAsync(
                        "Berechtigungsproblem!",
                        "Für Synchronisation und Upload im Hintergrund wird die Benachrichtigungsberechtigung benötigt.",
                        "OK");
                    return false;
                }
            }
#endif
            return true;
        }

        private void OnUploadProgress(object sender, iPMCloud.Mobile.Services.UploadProgressEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    //overlay.IsVisible = true;
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Warn("OnUploadProgress UI: " + ex.Message);
                }
            });
        }

        private void OnUploadCompleted(object sender, iPMCloud.Mobile.Services.UploadCompletedEventArgs e)
        {
            iPMCloud.Mobile.Services.UploadCoordinator.ProgressChanged -= OnUploadProgress;
            iPMCloud.Mobile.Services.UploadCoordinator.UploadCompleted -= OnUploadCompleted;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    overlay.IsVisible = false;
                    int c = SetAllSyncInViewState();

                    if (!e.Success && !string.IsNullOrWhiteSpace(e.ErrorMessage))
                    {
                        AppModel.Logger.Warn("Uploads fehlgeschlagen: " + e.ErrorMessage);

                        // WICHTIG: Bei fehlgeschlagenen Uploads NICHT sofort wieder versuchen!
                        // Der WorkManager kümmert sich um automatische Wiederholungen
                        // Sofortige Wiederholungen führen zu Endlos-Schleifen bei Netzwerkproblemen
                        return;
                    }

                    await Task.Delay(1);

                    // Nur bei ERFOLGREICHEN Uploads prüfen ob noch mehr vorhanden sind
                    // Bei Fehlern wartet WorkManager bis Netzwerk wieder verfügbar ist
                    CheckAllSyncFromUpload(__isFirstInit);
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Warn("OnUploadCompleted UI: " + ex.Message);
                }
                finally
                {
                    //__isFirstInit = false;
                    overlay.IsVisible = false;
#if IOS
                    DeviceDisplay.Current.KeepScreenOn = false;
#endif
                }
            });
        }




        // SYNC CHECKLIST (auch in Background)
        /*private async void SyncChecks()
        {
            var checklist = CheckClass.LoadAllFromUploadStack();
            List<string> guidsList = new List<string>();
            checklist.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var ch = checklist.Find(b => b.guid == guid);
                    if (ch != null)
                    {
                        checklist.Remove(ch);
                        CheckClass.DeleteFromUploadStack(ch);
                    }
                });
            }

            if (resGuidsList != null && checklist.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Checkliste hochladen => SyncChecks");
                }
                foreach (var check in checklist)
                {
                    try
                    {
                        var result = await SyncChecks_Done(check);
                        if (result != null && result.success)
                        {
                            CheckClass.DeleteFromUploadStack(check);
                        }
                    }
                    catch (Exception ex)
                    {
                        AppModel.Logger.Warn("ERROR: Checkliste hochladen FEHLGESCHLAGEN => SyncChecks : " + ex.Message);
                    }
                }

                SetAllSyncInViewState();
                await Task.Delay(100);
                BuildChecksInfoList();
                await Task.Delay(100);

                if (CheckLeistungAntwortBemImg.CountFromStack() > 0)
                {
                    SyncChecksBemImg();
                    await Task.Delay(100);
                }
            }
            ;
        }
        private async Task<ChecksResponse> SyncChecks_Done(Check check)
        {
            ChecksResponse checkResponse = await Task.Run(() => { return AppModel.Instance.Connections.SetCheckANonePic(check); });
            if (checkResponse != null && checkResponse.success)
            {
                checkResponse.checkA.antworten.ForEach(ant =>
                {
                    if (ant.bem != null && ant.bem.imgs != null && ant.bem.imgs.Count > 0)
                    {
                        ant.bem.imgs.ForEach(bemImg =>
                        {
                            var clabis = CheckLeistungAntwortBemImg.LoadFromGuid(bemImg.guid);
                            clabis.ForEach(clabi =>
                            {
                                clabi.bem_id = bemImg.bem_id;
                                CheckLeistungAntwortBemImg.SaveToStack(clabi);
                                CheckLeistungAntwortBemImg.Delete(clabi);
                            });
                        });
                    }
                });
                await Task.Delay(1);
                return checkResponse;
            }
            if (checkResponse == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Checkliste hochladen FEHLGESCHLAGEN => SyncChecks_Done : CheckResponse == null ");
                return null;
            }
            if (checkResponse != null && !checkResponse.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Checkliste hochladen FEHLGESCHLAGEN => SyncChecks_Done : " + checkResponse.message);
                return null;
            }
            return checkResponse;
        }

        // SYNC Check BemImg
        private async void SyncChecksBemImg()
        {
            var pics = CheckLeistungAntwortBemImg.LoadAllFromStack();
            List<string> guidsList = new List<string>();
            pics.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var p = pics.Find(b => b.guid == guid);
                    if (p != null)
                    {
                        CheckLeistungAntwortBemImg.DeleteFromStack(p);
                        pics.Remove(p);
                    }
                });
            }
            if (resGuidsList != null && pics.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Checkliste Bild(er)(Anzahl:" + pics.Count + ") => SyncChecksBemImg");
                }
                for (int i = 0; i < pics.Count; i++)
                {
                    var result = await SyncChecksBemImg_Done(pics[i]);
                    if (result != null && result.success)
                    {
                        CheckLeistungAntwortBemImg.DeleteFromStack(pics[i]);
                    }
                }
            }
        }
        private async Task<ChecksResponse> SyncChecksBemImg_Done(CheckLeistungAntwortBemImg pic)
        {
            ChecksResponse response = await Task.Run(() => { return AppModel.Instance.Connections.SetCheckABemImg(pic); });
            if (response == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Checkliste Bild(er) FEHLGESCHLAGEN => SyncChecksBemImg_Done : response == null ");
                return null;
            }
            if (response != null && !response.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Checkliste Bild(er) FEHLGESCHLAGEN => SyncChecksBemImg_Done : " + response.message);
                return null;
            }
            // Erfolgreich 
            //AppModel.Logger.Info("Info: Bild(er) erfolgreich hochgeladen => SyncChecksBemImg_Done");
            return response;
        }
        */



        // SYNC ObjectValues (auch in Background)
        /*private async void SyncObjectValues()
        {
            var objectValues = ObjektDataWSO.LoadAllFromUploadStack(AppModel.Instance);
            List<string> guidsList = new List<string>();
            objectValues.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var da = objectValues.Find(b => b.guid == guid);
                    if (da != null)
                    {
                        objectValues.Remove(da);
                        ObjektDataWSO.DeleteFromUploadStack(AppModel.Instance, da);
                    }
                });
            }

            if (resGuidsList != null && objectValues.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Zaehlerstaende hochladen => SyncObjectValues");
                }
                var result = await SyncObjectValues_Done(objectValues);
                if (result != null && result.success)
                {
                    objectValues.ForEach(d =>
                    {
                        ObjektDataWSO.DeleteFromUploadStack(AppModel.Instance, d);
                    });
                }
            }
            ;
        }
        private async Task<ObjectValuesResponse> SyncObjectValues_Done(List<ObjektDataWSO> objectValues)
        {
            ObjectValuesResponse objectValuesResponse = (await Task.Run(() => { return AppModel.Instance.Connections.ObjectValuesSync(objectValues); }));
            if (objectValuesResponse == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Zaehlerstaende FEHLGESCHLAGEN => SyncObjectValues_Done : objectValuesResponse == null");
                return null;
            }
            if (objectValuesResponse != null && !objectValuesResponse.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Zaehlerstaende FEHLGESCHLAGEN => SyncObjectValues_Done : " + objectValuesResponse.message);
                return null;
            }
            //AppModel.Logger.Info("Info: Zaehlerstaende erfolgreich hochgeladen => SyncObjectValues_Done");
            return objectValuesResponse;
        }
        */



        // SYNC ObjectValueBild (auch in Background)
        /*
        private async void SyncObjectValueBild()
        {
            var objectValueBilds = ObjektDatenBildWSO.LoadAllFromUploadStack(AppModel.Instance);
            List<string> guidsList = new List<string>();
            objectValueBilds.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var da = objectValueBilds.Find(b => b.guid == guid);
                    if (da != null)
                    {
                        objectValueBilds.Remove(da);
                        ObjektDatenBildWSO.DeleteFromUploadStack(AppModel.Instance, da);
                    }
                });
            }

            if (resGuidsList != null && objectValueBilds.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Zaehlerbilder hochladen => SyncObjectValues");
                }
                objectValueBilds.ForEach(async value =>
                {
                    var result = await SyncObjectValueBild_Done(value);
                    if (result != null && result.success)
                    {
                        ObjektDatenBildWSO.DeleteFromUploadStack(AppModel.Instance, value);
                    }
                });
            }
            ;
        }
        private async Task<ObjectValueBildResponse> SyncObjectValueBild_Done(ObjektDatenBildWSO value)
        {
            ObjectValueBildResponse response = (await Task.Run(() => { return AppModel.Instance.Connections.ObjectValueBildSync(value); }));
            if (response == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Zaehlerbilder FEHLGESCHLAGEN => SyncObjectValueBild_Done : response == null");
                return null;
            }
            if (response != null && !response.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Zaehlerbilder FEHLGESCHLAGEN => SyncObjectValueBild_Done : " + response.message);
                return null;
            }
            //AppModel.Logger.Info("Info: Zaehlerbilder erfolgreich hochgeladen => SyncObjectValueBild_Done");
            return response;
        }
        */




        // SYNC DAYOVER (auch in Background)
        /*
        public async void SyncDayOver()
        {
            var dayOvers = DayOverWSO.LoadAllFromUploadStack(AppModel.Instance);
            List<string> guidsList = new List<string>();
            dayOvers.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var da = dayOvers.Find(b => b.guid == guid);
                    if (da != null)
                    {
                        dayOvers.Remove(da);
                        DayOverWSO.DeleteFromUploadStack(AppModel.Instance, da);
                    }
                });
            }

            if (resGuidsList != null && dayOvers.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Feierabend hochladen => SyncDayOver");
                }
                var result = await SyncDayOver_Done(dayOvers);
                if (result != null && result.success)
                {
                    dayOvers.ForEach(d =>
                    {
                        DayOverWSO.DeleteFromUploadStack(AppModel.Instance, d);
                    });
                }
            }
            ;
        }
        private async Task<DayOverResponse> SyncDayOver_Done(List<DayOverWSO> dayOvers)
        {
            DayOverResponse dayOverResponse = (await Task.Run(() => { return AppModel.Instance.Connections.DayOverSync(dayOvers); }));
            if (dayOverResponse == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Feierabend FEHLGESCHLAGEN => SyncDayOver_Done : dayOverResponse == null ");
                return null;
            }
            if (dayOverResponse != null && !dayOverResponse.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Feierabend FEHLGESCHLAGEN => SyncDayOver_Done : " + dayOverResponse.message);
                return null;
            }
            //AppModel.Logger.Info("Info: Feierabend erfolgreich hochgeladen => SyncDayOver_Done");
            return dayOverResponse;
        }
        */


        // SYNC TransSigns (auch in Background)
        /*
        private async void SyncTransSigns()
        {
            var transSigns = AllTransSign.LoadAllFromUploadStack();
            List<string> guidsList = new List<string>();
            transSigns.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var da = transSigns.Find(b => b.guid == guid);
                    if (da != null)
                    {
                        transSigns.Remove(da);
                        AllTransSign.DeleteFromUploadStack(da);
                    }
                });
            }

            if (resGuidsList != null && transSigns.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Feierabend hochladen => SyncDayOver");
                }
                transSigns.ForEach(async transS =>
                {
                    var result = await SyncTransSigns_Done(transS);
                    if (result != null && result.success)
                    {
                        transSigns.ForEach(d =>
                        {
                            AllTransSign.DeleteFromUploadStack(d);
                        });
                    }
                });
            }
            ;
        }
        private async Task<AllTransSignResponse> SyncTransSigns_Done(AllTransSignRequest transSign)
        {
            AllTransSignResponse res = (await Task.Run(() => { return AppModel.Instance.Connections.AllTransSignSync(transSign); }));
            if (res == null)
            {
                // FAILED
                _allCountFromUploadFalied = true;
                AppModel.Logger.Warn("WARN:  (0): AllTransSignSync FEHLGESCHLAGEN => SyncTransSigns_Done : response == null ");
                return null;
            }
            if (res != null && !res.success)
            {
                // FAILED
                _allCountFromUploadFalied = true;
                AppModel.Logger.Warn("WARN:  (0): AllTransSignSync FEHLGESCHLAGEN => SyncTransSigns_Done : " + res.message);
                return null;
            }
            return res;
        }*/



        // SYNC NOTICE (auch in Background)
        /*
        private async Task SyncSingleNotice()
        {
            var bemerkungen = BemerkungWSO.LoadAllFromUploadStack(AppModel.Instance);
            List<string> guidsList = new List<string>();
            bemerkungen.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var bem = bemerkungen.Find(b => b.guid == guid);
                    if (bem != null)
                    {
                        bemerkungen.Remove(bem);
                        BemerkungWSO.DeleteFromUploadStack(AppModel.Instance, bem);
                    }
                });
            }
            if (resGuidsList != null && bemerkungen.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Bemerkung => SyncNotice");
                }
                for (int i = 0; i < bemerkungen.Count; i++)
                {
                    if (!String.IsNullOrWhiteSpace(bemerkungen[i].text.Trim()) || (bemerkungen[i].photos != null && bemerkungen[i].photos.Count > 0))
                    {
                        var result = await SyncSingleNotice_Done(bemerkungen[i]);
                        if (result != null && result.success)
                        {
                            bemerkungen[i].hasSend = true;    
                            BemerkungWSO.DeleteFromUploadStack(AppModel.Instance, bemerkungen[i]);
                        }
                    }
                    else
                    {
                        bemerkungen[i].hasSend = true;
                        BemerkungWSO.DeleteFromUploadStack(AppModel.Instance, bemerkungen[i]);
                    }
                }

                SetAllSyncInViewState();
                await Task.Delay(100);

            }
        }
        
        private async Task<SingleNoticeResponse> SyncSingleNotice_Done(BemerkungWSO bem)
        {
            SingleNoticeResponse noticeResponse = (await Task.Run(() => { return AppModel.Instance.Connections.SingleNoticeSync(bem); }));
            if (noticeResponse == null)
            {
                AppModel.Logger.Warn("WARN:  (0): Bemerkungen FEHLGESCHLAGEN => SyncNotice_Done : noticeResponse == null ");
                return null;
            }
            if (noticeResponse != null && !noticeResponse.success)
            {
                AppModel.Logger.Warn("WARN:  (0): Bemerkungen FEHLGESCHLAGEN => SyncNotice_Done : " + noticeResponse.message);
                return null;
            }
            return noticeResponse;
        }*/




        // SYNC NOTICE (auch in Background)
        /*
        private async void SyncNoticeBild()
        {
            var pics = BildWSO.LoadAllFromStack();
            List<string> guidsList = new List<string>();
            pics.ForEach(v => { guidsList.Add(v.guid); });
            var resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
            if (resGuidsList != null && resGuidsList.Length > 0)
            {
                resGuidsList.ToList().ForEach(guid =>
                {
                    var p = pics.Find(b => b.guid == guid);
                    if (p != null)
                    {
                        BildWSO.DeleteFromStack(p);
                        pics.Remove(p);
                    }
                });
            }
            if (resGuidsList != null && pics.Count > 0)
            {
                if (!AppModel.Instance.IsInternet)
                {
                    AppModel.Logger.Warn("Warn: Internet/Online -OFF- ... Bild(er)(Anzahl:" + pics.Count + ") => SyncNoticeBild");
                }
                for (int i = 0; i < pics.Count; i++)
                {
                    var result = await SyncNoticeBild_Done(pics[i]);
                    if (result != null && result.success)
                    {
                        BildWSO.DeleteFromStack(pics[i]);
                    }
                }
            }
        }
        private async Task<NoticeBildResponse> SyncNoticeBild_Done(BildWSO pic)
        {
            NoticeBildResponse response = await Task.Run(() => { return AppModel.Instance.Connections.NoticeBildSync(pic); });
            if (response == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Bild(er) FEHLGESCHLAGEN => SyncNoticeBild_Done : response == null ");
                return null;
            }
            if (response != null && !response.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Bild(er) FEHLGESCHLAGEN => SyncNoticeBild_Done : " + response.message);
                return null;
            }
            // Erfolgreich 
            //AppModel.Logger.Info("Info: Bild(er) erfolgreich hochgeladen => SyncNoticeBild_Done");
            return response;
        }*/


        // SYNC PN (auch in Background)
        private void SyncPN()
        {
            var pn = PNWSO.LoadFromUploadStack();
            if (pn == null)
            {
                return;
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    pn.personid = AppModel.Instance.Person.id;
                    var resPN = await AppModel.Instance.Connections.PNSync(pn);
                    if (resPN.success)
                    {
                        PNWSO.DeleteFromUploadStack();
                        AppModel.Instance.SettingModel.SettingDTO.PNToken = pn.token;
                        AppModel.Instance.SettingModel.SaveSettings();
                    }
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Warn($"SyncPN failed: {ex.Message}");
                }
            });
        }



        // SYNC Ticket POSITION  (auch in Background)
        private async Task SyncTicketPosition(bool preview = false)
        {
            string[] resGuidsList = null;

            List<LeistungPackWSO> packs = null;
            if (preview)
            {
                // Vorschau - nur die aktuelle Position in Arbeit
                packs = new List<LeistungPackWSO> { AppModel.Instance.allPositionInWork };
            }
            /*else
            {
                // Fertig Upload der Positionen aus dem UploadStack
                packs = LeistungPackWSO.LoadAllFromUploadStack(AppModel.Instance);
            }*/
            if (!AppModel.Instance.IsInternet)
            {
                //AppModel.Logger.Warn("WARN: Internet/Online -OFF- ... " + (preview ? "VORSCHAU-" : "") + "Ticket Leistungspakete(" + packs.Count + ") => SyncTicketPosition");
            }
            /*if (!preview)
            {
                List<string> guidsList = new List<string>();
                packs.ForEach(v => { guidsList.Add(v.guid); });
                resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
                if (resGuidsList != null && resGuidsList.Length > 0)
                {
                    resGuidsList.ToList().ForEach(guid =>
                    {
                        var pa = packs.Find(b => b.guid == guid);
                        if (pa != null)
                        {
                            packs.Remove(pa);
                            LeistungPackWSO.DeleteFromUploadStack(AppModel.Instance, pa);
                        }
                    });
                }
            }*/
            if ((preview && packs.Count > 0) || (resGuidsList != null && packs.Count > 0))
            {
                for (int i = 0; i < packs.Count; i++)
                {
                    SyncTicketPosition_Done(packs[i]);
                    /*var result = await SyncTicketPosition_Done(packs[i]);
                    if (result != null)
                    {
                        if (!preview)
                        {
                            var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(result.endticks), -2);
                            BuildingWSO building = null;
                            if (AppModel.Instance.LastBuilding == null && result.leistungen != null && result.leistungen.Count > 0)
                            {
                                building = BuildingWSO.LoadBuilding(AppModel.Instance, result.leistungen[0].objektid);
                            }
                            if (AppModel.Instance.LastBuilding != null)
                            {
                                building = AppModel.Instance.LastBuilding;
                            }
                            if (building != null && result.leistungen != null && result.leistungen.Count > 0)
                            {
                                building.ArrayOfAuftrag.ForEach(o =>
                                {
                                    o.kategorien.ForEach(c =>
                                    {
                                        c.leistungen.ForEach(p =>
                                        {
                                            var foundPos = result.leistungen.Find(lei => lei.id == p.id);
                                            if (foundPos != null)
                                            {
                                                p.workat = "";
                                            }
                                        });
                                    });
                                });
                                BuildingWSO.Save(AppModel.Instance, building);
                            }
                            LeistungPackWSO.DeleteFromUploadStack(AppModel.Instance, packs[i]);
                        }
                    }*/

                }
                // Gui Updaten
                SetAllSyncInViewState();
                await Task.Delay(1);
            }
        }
        private void SyncTicketPosition_Done(LeistungPackWSO pack)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    PositionResponse positionResponse = await AppModel.Instance.Connections.TicketPositionSync(pack); 
                    if (positionResponse == null)
                    {
                        AppModel.Logger.Warn("WARN:  (0): Ticket Leistungspakete FEHLGESCHLAGEN => SyncTicketPosition_Done AS PREVIEW : positionResponse == null");
                    }
                    else if (positionResponse != null && !positionResponse.success)
                    {
                        AppModel.Logger.Warn("WARN:  (0): Ticket Leistungspakete FEHLGESCHLAGEN => SyncTicketPosition_Done AS PREVIEW : " + positionResponse.message);
                    }
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Warn($"SyncTicketPosition_Done failed: {ex.Message}");
                }
            });
        }



        // SYNC POSITION  (auch in Background)
        private async Task SyncPosition(bool preview = false)
        {
            string[] resGuidsList = null;


            List<LeistungPackWSO> packs = null;
            if (preview)
            {
                packs = new List<LeistungPackWSO> { AppModel.Instance.allPositionInWork };
            }
            /*else
            {
                packs = LeistungPackWSO.LoadAllFromUploadStack(AppModel.Instance);
                packs.ForEach(lp =>
                {
                    if (lp.leistungen != null && lp.leistungen.Count > 0)
                    {
                        lp.leistungen.ForEach(l =>
                        {
                            if (l.bemerkungen != null && l.bemerkungen.Count > 0)
                            {
                                l.bemerkungen = l.bemerkungen.Where(b => !String.IsNullOrWhiteSpace(b.text.Trim()) || (b.photos != null && b.photos.Count > 0)).ToList();
                            }
                            if (l.bemerkungen != null && l.bemerkungen.Count == 0)
                            {
                                l.bemerkungen = null;
                            }

                        });
                    }
                });
            }*/
            if (!AppModel.Instance.IsInternet)
            {
                AppModel.Logger.Warn("WARN: Internet/Online -OFF- ... " + (preview ? "VORSCHAU-" : "") + "Leistungspakete(" + packs.Count + ") => SyncPosition");
            }
            /*
            if (!preview)
            {
                List<string> guidsList = new List<string>();
                packs.ForEach(v => { guidsList.Add(v.guid); });
                resGuidsList = await Task.Run(() => { return AppModel.Instance.Connections.GuidsCheck(guidsList.ToArray()); });
                if (resGuidsList != null && resGuidsList.Length > 0)
                {
                    resGuidsList.ToList().ForEach(guid =>
                    {
                        var pa = packs.Find(b => b.guid == guid);
                        if (pa != null)
                        {
                            packs.Remove(pa);
                            LeistungPackWSO.DeleteFromUploadStack(AppModel.Instance, pa);
                        }
                    });
                }
            }
            */
            if ((preview && packs.Count > 0) || (resGuidsList != null && packs.Count > 0))
            {
                for (int i = 0; i < packs.Count; i++)
                {
                    SyncPosition_Done(packs[i]);
                    /*
                    var result = await SyncPosition_Done(packs[i]);
                    if (result != null)
                    {
                        if (!preview)
                        {
                            // workat von result aktuell setzten
                            var lastWorkTicks = "" + JavaScriptDateConverter.Convert(new DateTime(result.endticks), -2);
                            BuildingWSO building = null;
                            if (AppModel.Instance.LastBuilding == null && result.leistungen != null && result.leistungen.Count > 0)
                            {
                                building = BuildingWSO.LoadBuilding(AppModel.Instance, result.leistungen[0].objektid);
                            }
                            if (AppModel.Instance.LastBuilding != null)
                            {
                                building = AppModel.Instance.LastBuilding;
                            }
                            if (building != null && result.leistungen != null && result.leistungen.Count > 0)
                            {
                                building.ArrayOfAuftrag.ForEach(o =>
                                {
                                    o.kategorien.ForEach(c =>
                                    {
                                        c.leistungen.ForEach(p =>
                                        {
                                            var foundPos = result.leistungen.Find(lei => lei.id == p.id);
                                            if (foundPos != null)
                                            {
                                                if (double.Parse(p.lastwork) > 0 && p.timevaldays > 0)
                                                {
                                                    if (String.IsNullOrWhiteSpace(foundPos.workat) || foundPos.workat == "0")
                                                    {
                                                        foundPos.workat = "" + (double.Parse(p.lastwork) + (double.Parse("" + p.timevaldays) * 24 * 60 * 60 * 1000));
                                                    }
                                                    p.workat = foundPos.workat;
                                                }
                                            }
                                        });
                                    });
                                });
                                BuildingWSO.Save(AppModel.Instance, building);
                            }
                            LeistungPackWSO.DeleteFromUploadStack(AppModel.Instance, packs[i]);
                        }
                    }
                    */
                }

                SetAllSyncInViewState();
                await Task.Delay(100);
            }
        }
        private async void SyncPosition_Done(LeistungPackWSO pack)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    PositionResponse positionResponse = await AppModel.Instance.Connections.PositionSync(pack);
                    if (positionResponse == null)
                    {
                        AppModel.Logger.Warn("WARN:  (0): Leistungspakete FEHLGESCHLAGEN => SyncPosition_Done AS PREVIEW : positionResponse == null");
                    }
                    else if (positionResponse != null && !positionResponse.success)
                    {
                        AppModel.Logger.Warn("WARN:  (0): Leistungspakete FEHLGESCHLAGEN => SyncPosition_Done AS PREVIEW : " + positionResponse.message);
                    }
                    else
                    {
                        if (AppModel.Instance.AppControll.showObjektPlans)
                        {
                            if (positionResponse.planweek != null && AppModel.Instance.PlanResponse.selectedPerson == null)
                            {
                                AppModel.Instance.PlanResponse.planweek = positionResponse.planweek;
                                ObjektPlanWeekMobile.Save(AppModel.Instance, AppModel.Instance.PlanResponse);
                                Update_PlanTabs((int)DateTime.Now.DayOfWeek);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppModel.Logger.Warn($"SyncPosition_Done AS PREVIEW failed: {ex.Message}");
                }
            });
        }


        
        // SYNC POSITION AGAIN AS Preview
        /*
        private async void SyncPositionAgain()
        {
            var packs = new List<LeistungPackWSO> { AppModel.Instance.allPositionInWork };
            if (packs.Count > 0)
            {
                packs.ForEach(async pack =>
                {
                    var result = await SyncPositionAgain_Done(pack);
                    AppModel.Instance.allPositionInWork.leistungen.ForEach(l => { l.again = 0; });
                });
            }
        }
        private async Task<LeistungPackWSO> SyncPositionAgain_Done(LeistungPackWSO pack)
        {
            PositionResponse positionResponse = await Task.Run(() => { return AppModel.Instance.Connections.PositionAgainSync(pack); });
            if (positionResponse == null)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Leistungspakete(Nachbuchen) FEHLGESCHLAGEN => SyncPositionAgain_Done : positionResponse == null");
                return null;
            }
            if (positionResponse != null && !positionResponse.success)
            {
                // FAILED
                AppModel.Logger.Warn("WARN:  (0): Leistungspakete(Nachbuchen) FEHLGESCHLAGEN => SyncPositionAgain_Done : " + positionResponse.message);
                return null;
            }
            // Erfolgreich 
            //AppModel.Logger.Info("Info: Leistungspakete(Nachbuchen) erfolgreich hochgeladen => SyncPositionAgain_Done");
            return positionResponse.pack;
        }
        */


        public async void SetAppControll()
        {
            if (AppModel.Instance.AppControll != null)
            {
                frame_PersonTimes.IsVisible = AppModel.Instance.AppControll.showPersonTimes;

                // beide NICHT zeigen (Plans und Ticktes)
                if (!AppModel.Instance.AppControll.showObjektPlans && !AppModel.Instance.AppControll.showTickets && !AppModel.Instance.AppControll.showChecks)
                {
                    ObjektPlanWeekMobil_Stack_A.IsVisible = false;
                    ObjektPlanWeekMobil_Stack_B.IsVisible = false;
                    ObjektPlanWeekMobil_Stack_C.IsVisible = true; // Space wenn beide nichts gezeigt werden
                    ObjektPlanWeekMobil_Stack_ABC.IsVisible = false;
                }
                // Ticket NICHT zeigen (Plans und Ticktes)
                if (AppModel.Instance.AppControll.showObjektPlans && !AppModel.Instance.AppControll.showTickets)
                {
                    ObjektPlanWeekMobil_Stack_A.IsVisible = true;
                    ObjektPlanWeekMobil_Stack_B.IsVisible = true;
                    ObjektPlanWeekMobil_Stack_C.IsVisible = false; // Space wenn beide nichts gezeigt werden
                    ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;

                    frame_plantabA.IsVisible = true;
                    frame_plantabB.IsVisible = true;
                    frame_plantabC.IsVisible = false;
                    frame_plantabCe.IsVisible = AppModel.Instance.AppControll.showChecks;
                    frame_planConA.IsVisible = true;
                    frame_planConB.IsVisible = false;
                    frame_planConCe.IsVisible = false;
                    frame_planConC.IsVisible = false;
                }
                // Plan NICHT zeigen (nur Ticktes)
                if (!AppModel.Instance.AppControll.showObjektPlans && AppModel.Instance.AppControll.showTickets)
                {
                    ObjektPlanWeekMobil_Stack_A.IsVisible = true;
                    ObjektPlanWeekMobil_Stack_B.IsVisible = true;
                    ObjektPlanWeekMobil_Stack_C.IsVisible = false; // Space wenn beide nichts gezeigt werden
                    ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;

                    frame_plantabA.IsVisible = false;
                    frame_plantabB.IsVisible = false;
                    frame_plantabCe.IsVisible = AppModel.Instance.AppControll.showChecks;
                    frame_plantabC.IsVisible = true;
                    frame_planConA.IsVisible = false;
                    frame_planConB.IsVisible = false;
                    frame_planConCe.IsVisible = false;
                    frame_planConC.IsVisible = true;
                    frame_plantabC.Margin = new Thickness(0, -3, 2, 0);// Tab hochstellen
                }
                // beide zeigen (Plans und Ticktes)
                if (AppModel.Instance.AppControll.showObjektPlans && AppModel.Instance.AppControll.showTickets)
                {
                    ObjektPlanWeekMobil_Stack_A.IsVisible = true;
                    ObjektPlanWeekMobil_Stack_B.IsVisible = true;
                    ObjektPlanWeekMobil_Stack_C.IsVisible = false; // Space wenn beide nicht gezeigt werden
                    ObjektPlanWeekMobil_Stack_ABC.IsVisible = true;

                    frame_plantabA.IsVisible = true;
                    frame_plantabB.IsVisible = true;
                    frame_plantabCe.IsVisible = AppModel.Instance.AppControll.showChecks;
                    frame_plantabC.IsVisible = true;

                    frame_planConA.IsVisible = true;
                    frame_planConB.IsVisible = false;
                    frame_planConCe.IsVisible = false;
                    frame_planConC.IsVisible = false;
                }
            }
        }

        public async void HidePlaningView()
        {
            ObjektPlanWeekMobil_Stack_A.IsVisible = false;
            ObjektPlanWeekMobil_Stack_B.IsVisible = false;
            ObjektPlanWeekMobil_Stack_C.IsVisible = true;
            ObjektPlanWeekMobil_Stack_ABC.IsVisible = false;

            frame_plantabA.IsVisible = false;
            frame_plantabB.IsVisible = false;
            frame_plantabCe.IsVisible = false;
            frame_plantabC.IsVisible = false;

            frame_planConA.IsVisible = false;
            frame_planConB.IsVisible = false;
            frame_planConCe.IsVisible = false;
            frame_planConC.IsVisible = false;
        }

        public Page GetPage(string subPage = "")
        {
            return this;
        }

        public void ShowDisconnected()
        {
            img_onlinestate.Source = AppModel.Instance.IsInternet ? "isonline_b.png" : "isoffline_b.png";
            string statetext = "";
            int l = AppModel.Instance.connectionProfiles.Count;
            AppModel.Instance.connectionProfiles.ForEach(profile =>
            {
                var s = profile;
                if (s.ToLower() == "cellular") { s = "G|LTE"; }
                if (s.ToLower() == "desktop") { s = "Ethernet"; }
                if (!statetext.Contains(s))
                {
                    statetext = statetext + (statetext.Length > 0 ? "/" : "") + s;
                }
            });
            lb_onlinestate.Text = statetext;
        }
        public void ShowDisGPS()
        {
            if (!AppModel.Instance.gpsAlertHasSend)
            {
                img_gpsstate.Source = !AppModel.Instance.gpsPermissionReady ? "gpsoff.png" : "gpson.png";
            }
            else
            {
                img_gpsstate.Source = "gpsoff2_img.png";
            }
            //string vor = "--:--";
            //if (AppModel.Instance.lastServerPing > 0)
            //{
            //    var ts = DateTime.Now - (new DateTime(AppModel.Instance.lastServerPing));
            //    vor = new DateTime(AppModel.Instance.lastServerPing).ToString("HH:mm:ss");
            //}
            //lb_pingstate.Text = "ServerPing:" + vor;
        }






        public async void ShowAlertMessage(string titel, string message, bool enableBtn = false)
        {
            await DisplayAlertAsync(titel, message, "OK");
        }
        
        private void OnOverlayTapped(object sender, EventArgs e)
        {
            // Implementierung hier - z.B. das Overlay ausblenden
            //if (popupContainer_infodialog != null)
            //{
            //    popupContainer_infodialog.IsVisible = false;
            //}
        }

        private static string GetMuellInOutXImageName(int viewOnlyMuell) => viewOnlyMuell switch
        {
            0 => "muell_in_out_x0_img.png",
            1 => "muell_in_out_x1_img.png",
            2 => "muell_in_out_x2_img.png",
            _ => "muell_in_out_x.png"
        };


    }


    public class GestTappedBuildingTreeItemObject
    {
        public BuildingWSO building = null;
        public StackLayout stacklayout = null;
        public object sfButton = null;
        public int index = 0;
    }






}
