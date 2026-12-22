// -----------------------------------------------------------------------
// <copyright file="ControllerConnectionControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for ControllerConnectionControl.xaml
    /// </summary>
    public partial class ControllerConnectionControl : UserControl
    {
        private class ConnectBtnStat
        {
            public bool Connected
            {
                get => _connected;
                set
                {
                    _connected = value;
                    UpdateCaptions();
                }
            }

            private bool _connected = false;
            private TouchButton? _touchBtn;

            public void Init(TouchButton touchBtn)
            {
                _touchBtn = touchBtn;
            }

            public void UpdateCaptions()
            {
                _touchBtn!.Txt = Main.Captions![_connected ? Constants.Caption.MainPanel_Disconnect : Constants.Caption.MainPanel_Connect];
            }
        }

        private ConnectBtnStat _connectBtnStat = new ConnectBtnStat();

        public ControllerConnectionControl()
        {
            InitializeComponent();

            _connectBtnStat.Init(_btnConnect);

            UpdateDisplay();

            GeneralManager.Instance.ConnectionStateChangedAction = () => UpdateDisplayTask();
            GeneralManager.Instance.ControllerStateChangedAction = () => UpdateDisplayTask();

            _btnConnect.ClickedFunc = async () =>
            {
                if (_connectBtnStat.Connected)
                {
                    await GeneralManager.Instance.DisconnectController();
                }
                else
                {
                    await GeneralManager.Instance.ConnectController();
                }
            };
        }

        public void UpdateCaptions()
        {
            _connectBtnStat.UpdateCaptions();
        }

        public Task UpdateDisplayTask()
        {
            return Task.Run(() =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    UpdateDisplay();
                });
            });
        }

        public void UpdateDisplay()
        {
            var brushDisable = Brushes.Gray;
            Func<bool, Brush> getBrush = on => on ? Brushes.Red : Brushes.Green;

            if (GeneralManager.Instance.IsConnected)
            {
                GeneralManager.Instance.GetControllerState();
                var stat = GeneralManager.Instance.State;
                var errorNo = stat.SystemErrorCode;

                _connectBtnStat.Connected = true;
                _labelEStop.SetBgBrush(getBrush(stat.IsEStopOn));
                _labelSafeguard.SetBgBrush(getBrush(stat.IsSafeguardOn));
                _labelError.SetBgBrush(getBrush(stat.SystemErrorOccurred));
                _labelWarning.SetBgBrush(getBrush(stat.SystemWarningCode != 0));
                _txtBlockMessage.Text = errorNo == 0 ? "" : GeneralManager.Instance.GetControllerErrMsg(errorNo);
            }
            else
            {
                _connectBtnStat.Connected = false;
                _labelEStop.SetBgBrush(brushDisable);
                _labelSafeguard.SetBgBrush(brushDisable);
                _labelError.SetBgBrush(brushDisable);
                _labelWarning.SetBgBrush(brushDisable);
                _txtBlockMessage.Text = "";
            }

            _txtBlockMessage.Visibility = string.IsNullOrEmpty(_txtBlockMessage.Text) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
