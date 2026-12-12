using iPMCloud.Mobile.vo;

namespace iPMCloud.Mobile
{
    public partial class NoticeDirektPosModalPage : ContentPage
    {
        private static readonly SemaphoreSlim _modalSemaphore = new(1, 1);
        private readonly TaskCompletionSource<NoticeDirektPosResult?> _tcs = new();
        private readonly LeistungWSO _selectedPosForNotice;
        private readonly string _backToFromNotice;
        private readonly BemerkungWSO _selectedBemerkungForNotice;
        private bool _completed;

        private NoticeDirektPosModalPage(
            LeistungWSO pos,
            string backTo,
            bool isPrio,
            View posCard,
            BemerkungWSO existingBemerkung)
        {
            InitializeComponent();

            _selectedPosForNotice = pos;
            _backToFromNotice = backTo;
            _selectedBemerkungForNotice = existingBemerkung ?? new BemerkungWSO();

            if (posCard != null)
            {
                noticeFor.IsVisible = true;
                noticeFor_Pos.Children.Add(posCard);
            }
            else
            {
                noticeFor.IsVisible = false;
            }

            btn_alertmessage_tit.Text = isPrio ? Services.LocalizationResourceManager.Instance["NoticeModalPage_Stoermeldung_Title"] : Services.LocalizationResourceManager.Instance["MainPage_Comment_Title"];
            sw_alertmessage.IsToggled = isPrio;
            btn_alertmessage_img2.IsVisible = isPrio;
            sw_internmessage.IsToggled = false;
            btn_internmessage_img2.IsVisible = false;

            if (existingBemerkung != null)
            {
                entry_notice.Text = existingBemerkung.text?.Trim() ?? "";
                sw_internmessage.IsToggled = existingBemerkung.prio == 1 || existingBemerkung.prio == 3;
                sw_alertmessage.IsToggled = existingBemerkung.prio == 2 || existingBemerkung.prio == 3;
                existingBemerkung.photos.ForEach(p => noticePhotoStack.Children.Add(p.stack));
            }

            CheckNoticeFalid();

            btn_back_notice.GestureRecognizers.Clear();
            var tgrBack = new TapGestureRecognizer();
            tgrBack.Tapped += OnBackTapped;
            btn_back_notice.GestureRecognizers.Add(tgrBack);

            btn_notice_save.GestureRecognizers.Clear();
            var tgrSave = new TapGestureRecognizer();
            tgrSave.Tapped += OnSaveTapped;
            btn_notice_save.GestureRecognizers.Add(tgrSave);

            btn_notice_del.GestureRecognizers.Clear();
            var tgrDelete = new TapGestureRecognizer();
            tgrDelete.Tapped += OnDeleteTapped;
            btn_notice_del.GestureRecognizers.Add(tgrDelete);

            btn_takePhoto_frame.GestureRecognizers.Clear();
            var tgrPhoto = new TapGestureRecognizer();
            tgrPhoto.Tapped += async (s, e) => await btn_takePhoto(s, e);
            btn_takePhoto_frame.GestureRecognizers.Add(tgrPhoto);

            btn_takePhotoAttachment_frame.GestureRecognizers.Clear();
            var tgrAttach = new TapGestureRecognizer();
            tgrAttach.Tapped += async (s, e) => await btn_pickPhotos(s, e);
            btn_takePhotoAttachment_frame.GestureRecognizers.Add(tgrAttach);
        }

        public static async Task<NoticeDirektPosResult?> ShowAsync(
            Page callerPage,
            LeistungWSO pos,
            string backTo,
            bool isPrio,
            View posCard,
            BemerkungWSO existingBemerkung = null)
        {
            if (!await _modalSemaphore.WaitAsync(0))
            {
                return null;
            }

            try
            {
                var page = new NoticeDirektPosModalPage(pos, backTo, isPrio, posCard, existingBemerkung);
                await MainThread.InvokeOnMainThreadAsync(() =>
                    callerPage.Navigation.PushModalAsync(page, animated: false));
                return await page._tcs.Task;
            }
            finally
            {
                _modalSemaphore.Release();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            Complete(null);
        }

        private async void OnBackTapped(object sender, EventArgs e)
        {
            Focus();
            entry_notice.Text = "";
            noticePhotoStack.Children.Clear();
            Complete(null);

            if (Navigation.ModalStack.Contains(this))
            {
                await Navigation.PopModalAsync(animated: false);
            }
        }

        private async void OnDeleteTapped(object sender, EventArgs e)
        {
            Focus();
            Complete(new NoticeDirektPosResult(
                null,
                _selectedPosForNotice,
                _backToFromNotice,
                true));

            if (Navigation.ModalStack.Contains(this))
            {
                await Navigation.PopModalAsync(animated: false);
            }
        }

        private async void OnSaveTapped(object sender, EventArgs e)
        {
            Focus();
            if (!string.IsNullOrWhiteSpace(entry_notice.Text?.Trim()) ||
                (_selectedBemerkungForNotice.photos != null && _selectedBemerkungForNotice.photos.Count > 0))
            {
                int am = sw_alertmessage.IsToggled ? 2 : 0;
                int im = sw_internmessage.IsToggled ? 1 : 0;
                _selectedBemerkungForNotice.prio = am + im;
                _selectedBemerkungForNotice.text = entry_notice.Text?.Trim() ?? "";

                Complete(new NoticeDirektPosResult(
                    _selectedBemerkungForNotice,
                    _selectedPosForNotice,
                    _backToFromNotice,
                    false));

                entry_notice.Text = "";
                noticePhotoStack.Children.Clear();

                if (Navigation.ModalStack.Contains(this))
                {
                    await Navigation.PopModalAsync(animated: false);
                }
            }
        }

        private void Complete(NoticeDirektPosResult? result)
        {
            if (_completed)
            {
                return;
            }
            _completed = true;
            _tcs.TrySetResult(result);
        }

        private void AlertMessage_Switch_Toggled(object sender, ToggledEventArgs e)
        {
            btn_alertmessage_img2.IsVisible = e.Value;
        }

        private void InternMessage_Switch_Toggled(object sender, ToggledEventArgs e)
        {
            btn_internmessage_img2.IsVisible = e.Value;
        }

        private void entry_notice_TextChanged(object sender, TextChangedEventArgs e)
        {
            CheckNoticeFalid();
        }

        private void CheckNoticeFalid()
        {
            var text = entry_notice.Text?.Trim() ?? "";
            notizSave_stack.IsVisible =
                    !string.IsNullOrWhiteSpace(text) ||
                    _selectedBemerkungForNotice.photos.Count > 0;
            btn_notice_del.IsVisible = notizSave_stack.IsVisible;
        }
       

        public async Task btn_takePhoto(object sender, TappedEventArgs e)
        {
            if (_selectedBemerkungForNotice.photos.Count >= 5)
            {
                await DisplayAlertAsync(
                    Services.LocalizationResourceManager.Instance["MainPage_LimitReached_Title"],
                    string.Format(Services.LocalizationResourceManager.Instance["NoticeModalPage_MaxPhotosAllowed_Format"], 5),
                    "OK");
                return;
            }

            notizSave_stack.IsVisible = false;
            await Task.Delay(1);

            AppModel.Instance.UseExternHardware = true;

            // ✅ Berechtigungen prüfen
            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
                //if (status != PermissionStatus.Granted)
                //{
                //    await DisplayAlertAsync("Berechtigung erforderlich",
                //        "Bitte erlauben Sie Kamera-Zugriff", "OK");
                //    return;
                //}
            }

            try
            {
                overlay.IsVisible = true;
                await Task.Delay(1);
                var photo = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions
                {
                    CompressionQuality = 75,
                    MaximumHeight = 1024,
                    MaximumWidth = 1024,
                    RotateImage = true,
                    SelectionLimit = 1,
                    PreserveMetaData = true,
                });

                if (photo != null)
                {
                    var photoResponse = await PhotoResize.CreatePhotoResponseAsync(photo);
                    var reCo = new Command<BildWSO>(RemoveBildInWork);

                    long bildName = DateTime.Now.Ticks;
                    var bildWSO = new BildWSO(_selectedBemerkungForNotice.guid)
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
                    _selectedBemerkungForNotice.photos.Add(bildWSO);
                    noticePhotoStack.Children.Add(bildWSO.stack);
                    CheckNoticeFalid();
                }
            }
            catch (FeatureNotSupportedException)
            {
                await DisplayAlertAsync(
                    Services.LocalizationResourceManager.Instance["MainPage_Error_Title"],
                    Services.LocalizationResourceManager.Instance["MainPage_CameraNotSupported_Message"],
                    "OK");
            }
            catch (PermissionException exp)
            {
                AppModel.Logger.Error("Keine Kamera-Berechtigung: " + exp.Message + " :: " + exp.StackTrace);
                await DisplayAlertAsync(
                    Services.LocalizationResourceManager.Instance["MainPage_Error_Title"],
                    Services.LocalizationResourceManager.Instance["MainPage_CameraPermissionNeeded_Message"],
                    "OK");
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"Fehler beim Foto aufnehmen: {ex.Message}");
            }
            finally
            {
                CheckNoticeFalid();
                AppModel.Instance.UseExternHardware = false;
                overlay.IsVisible = false;
            }
        }

        public async Task btn_pickPhotos(object sender, TappedEventArgs e)
        {
            if (_selectedBemerkungForNotice.photos.Count >= 5)
            {
                await DisplayAlertAsync(
                    Services.LocalizationResourceManager.Instance["MainPage_LimitReached_Title"],
                    string.Format(Services.LocalizationResourceManager.Instance["NoticeModalPage_MaxPhotosAllowed_Format"], 5),
                    "OK");
                return;
            }

            notizSave_stack.IsVisible = false;
            AppModel.Instance.UseExternHardware = true;

            try
            {
                if (!MediaPicker.IsCaptureSupported)
                {
                    await DisplayAlertAsync(
                        Services.LocalizationResourceManager.Instance["MainPage_Error_Title"],
                        Services.LocalizationResourceManager.Instance["MainPage_CameraNotAvailable_Message"],
                        "OK");
                    return;
                }

                overlay.IsVisible = true;
                await Task.Delay(1);

                var options = new MediaPickerOptions
                {
                    CompressionQuality = 75,
                    MaximumHeight = 1024,
                    MaximumWidth = 1024,
                    SelectionLimit = 5 - _selectedBemerkungForNotice.photos.Count,
                    PreserveMetaData = true,
                    RotateImage = true
                };
#if !IOS
                options.RotateImage = true;
#endif



                var breadcrumbId = $"PhotoPicker_{_selectedBemerkungForNotice.guid}";
                iPMCloud.Mobile.Services.CrashDiagnostics.Begin(
                    breadcrumbId,
                    $"Guid={_selectedBemerkungForNotice.guid}; ExistingPhotos={_selectedBemerkungForNotice.photos.Count}; SelectionLimit={options.SelectionLimit}");

                IList<FileResult> photos = null;
                try
                {
                    photos = await MediaPicker.PickPhotosAsync(options);
                    //photos = await iPMCloud.Mobile.Services.MediaPickerCompat.PickPhotosAsync(options);
                }
                catch (Exception es)
                {
                    await DisplayAlertAsync(
                        Services.LocalizationResourceManager.Instance["MainPage_InfoNote"],
                        $"{es.Message} :: {es.StackTrace} ",
                        "OK");
                }
                finally
                {
                    iPMCloud.Mobile.Services.CrashDiagnostics.End(breadcrumbId);
                }

                //var photos = await MediaPicker.PickPhotosAsync(options);
                ////var photos = await iPMCloud.Mobile.Services.MediaPickerCompat.PickPhotosAsync(options);

                if (photos != null && photos.Count() > 0)
                {
                    foreach (var photo in photos)
                    {
                        var reCo = new Command<BildWSO>(RemoveBildInWork);
                        var photoResponse = await PhotoResize.CreatePhotoResponseAsync(photo);

                        long bildName = DateTime.Now.Ticks;
                        var bildWSO = new BildWSO(_selectedBemerkungForNotice.guid)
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
                        _selectedBemerkungForNotice.photos.Add(bildWSO);
                        noticePhotoStack.Children.Add(bildWSO.stack);
                    }
                    CheckNoticeFalid();
                }
            }
            catch (FeatureNotSupportedException exn)
            {
                AppModel.Logger.Error($"Fehler Kamera wird nicht unterstützt: {exn.Message}");
            }
            catch (PermissionException exp)
            {
                AppModel.Logger.Error($"Fehler Keine Kamera-Berechtigung (3): {exp.Message}" + " ::: " + exp.StackTrace);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                AppModel.Logger.Error($"Fehler beim Foto aufnehmen: {ex.Message}");
            }
            finally
            {
                CheckNoticeFalid();
                AppModel.Instance.UseExternHardware = false;
                overlay.IsVisible = false;
            }
        }

        public async void RemoveBildInWork(BildWSO b)
        {
            overlay.IsVisible = true;
            await Task.Delay(1);

            noticePhotoStack.Children.Remove(b.stack);
            //await Task.Delay(1);
            //BildWSO.Delete(AppModel.Instance, b);
            await Task.Delay(1);
            _selectedBemerkungForNotice.photos.Remove(b);
            CheckNoticeFalid();

            await Task.Delay(1);
            overlay.IsVisible = false;
        }

        private void OnOverlayTapped(object sender, EventArgs e)
        {
        }
    }

    public record NoticeDirektPosResult(
        BemerkungWSO? Bemerkung,
        LeistungWSO Pos,
        string BackTo,
        bool IsDeleted);
}
