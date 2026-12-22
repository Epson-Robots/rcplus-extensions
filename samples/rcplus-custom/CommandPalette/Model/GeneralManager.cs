// -----------------------------------------------------------------------
// <copyright file="GeneralManager.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using Epson.RoboticsShared.ExtensionsAPI;
using Reactive.Bindings.Extensions;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using static CommandPalette.Constants;
using static Epson.RoboticsShared.ExtensionsAPI.IRCXRobotManagerAPI;
using V2 = Epson.RoboticsShared.ExtensionsAPI.V2;
using V3 = Epson.RoboticsShared.ExtensionsAPI.V3;

namespace CommandPalette.Model
{
    /// <summary>
    /// General manager.
    /// </summary>
    class GeneralManager
    {
        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static GeneralManager Instance { get; } = new GeneralManager();

        /// <summary>
        /// Configuration.
        /// </summary>
        public GeneralConf Conf { get; } = new GeneralConf();

        /// <summary>
        /// Is controller connected.
        /// </summary>
        public bool IsConnected => _controllerConnectionAPI.IsOnline == true;

        /// <summary>
        /// Controller connection state changed Action.
        /// </summary>
        public Func<Task>? ConnectionStateChangedAction { get; set; }

        /// <summary>
        /// Controller state.
        /// </summary>
        public class ControllerState
        {
            public bool IsEStopOn { get; set; }

            public bool IsSafeguardOn { get; set; }

            public int SystemErrorCode { get; set; }

            public bool SystemErrorOccurred { get; set; }

            public int SystemWarningCode { get; set; }

            public bool IsMotorOn { get; set; }

            public bool IsPowerHigh { get; set; }
        };

        /// <summary>
        /// Controller state.
        /// </summary>
        public ControllerState State { get; } = new ControllerState();

        /// <summary>
        /// Controller state changed Action.
        /// </summary>
        public Action? ControllerStateChangedAction { get; set; }

        private IRCXWindowAPI? _windowAPI;
        private V3.IRCXWindowAPI? _windowAPI_V3;
        private IRCXGeneralAPI _generalAPI;
        private IRCXControllerAPI _controllerAPI;
        private V2.IRCXControllerAPI _controllerAPI_V2;
        private IRCXProgramExecutionAPI _programExecutionAPI;
        private V2.IRCXProgramExecutionAPI _programExecutionAPI_V2;
        private IRCXControllerConnectionAPI _controllerConnectionAPI;
        private IRCXRobotManagerAPI _robotManagerAPI;
        private IRCXJogger? _jogger;

        private class ContJogType
        {
            public RCXJogMode JogMode { get; set; }
            public RCXJogJointAxis JointAxis { get; set; }
            public RCXJogCartesianAxis CartesianAxis { get; set; }
            public bool Plus { get; set; }

            public string Txt
            {
                get
                {
                    var ret = JogMode switch
                    {
                        RCXJogMode.Joint => "Joint",
                        RCXJogMode.World => "World",
                        RCXJogMode.Local => "Local",
                        RCXJogMode.Tool => "Tool",
                        _ => null, // Impossible
                    };

                    if (JogMode == RCXJogMode.Joint)
                    {
                        ret += $"{(int)JointAxis + 1}";
                    }
                    else
                    {
                        ret += CartesianAxis switch
                        {
                            RCXJogCartesianAxis.X => "X",
                            RCXJogCartesianAxis.Y => "Y",
                            RCXJogCartesianAxis.Z => "Z",
                            RCXJogCartesianAxis.U => "U",
                            RCXJogCartesianAxis.V => "V",
                            RCXJogCartesianAxis.W => "W",
                            _ => null, // Impossible
                        };
                    }

                    ret += Plus ? "Plus" : "Minus";

                    return ret;
                }
            }
        }

        private List<ContJogType> _contJogTypes = new List<ContJogType>();

        /// <summary>
        /// Constructor.
        /// </summary>
        private GeneralManager()
        {
            for (var i = 0; i < 6; i++)
            {
                for (var j = 0; j < 2; j++)
                {
                    _contJogTypes.Add(new ContJogType()
                    {
                        JogMode = RCXJogMode.Joint,
                        JointAxis = (RCXJogJointAxis)i,
                        Plus = j == 1,
                    });
                }
            }

            var cas = new List<RCXJogCartesianAxis>()
            {
                RCXJogCartesianAxis.X,
                RCXJogCartesianAxis.Y,
                RCXJogCartesianAxis.Z,
                RCXJogCartesianAxis.U,
                RCXJogCartesianAxis.V,
                RCXJogCartesianAxis.W,
            };
            
            new List<RCXJogMode>()
            {
                RCXJogMode.World,
                RCXJogMode.Local,
                RCXJogMode.Tool,
            }.ForEach(jm =>
            {
                cas.ForEach(ca =>
                {
                    for (var j = 0; j < 2; j++)
                    {
                        _contJogTypes.Add(new ContJogType()
                        {
                            JogMode = jm,
                            CartesianAxis = ca,
                            Plus = j == 1,
                        });
                    }
                });
            });

            _windowAPI = Main.GetAPI<IRCXWindowAPI>();
            _windowAPI_V3 = Main.GetAPI<V3.IRCXWindowAPI>();
            _generalAPI = Main.GetAPI<IRCXGeneralAPI>();
            _controllerAPI = Main.GetAPI<IRCXControllerAPI>();
            _controllerAPI_V2 = Main.GetAPI<V2.IRCXControllerAPI>();
            _programExecutionAPI = Main.GetAPI<IRCXProgramExecutionAPI>();
            _programExecutionAPI_V2 = Main.GetAPI<V2.IRCXProgramExecutionAPI>();
            _controllerConnectionAPI = Main.GetAPI<IRCXControllerConnectionAPI>();
            _robotManagerAPI = Main.GetAPI<IRCXRobotManagerAPI>();

            AddDataToCollect(Conf.Set.GetCollectDatTxt());

            _controllerConnectionAPI.ObserveProperty(x => x.IsOnline).Subscribe(isOn => ConnectionStateChangedAction?.Invoke());
            _controllerAPI.ObserveProperty(x => x.IsEmergencyStopped).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
            _controllerAPI.ObserveProperty(x => x.IsSafeguardOpened).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
            _controllerAPI.ObserveProperty(x => x.IsSystemErrorOccurred).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
            _controllerAPI.ObserveProperty(x => x.IsMotorOn).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
            _controllerAPI.ObserveProperty(x => x.IsPowerHigh).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
            _controllerAPI_V2.ObserveProperty(x => x.SystemErrorCode).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
            _controllerAPI_V2.ObserveProperty(x => x.SystemWarningCode).Subscribe(isOn => ControllerStateChangedAction?.Invoke());
        }

        /// <summary>
        /// Add data to collection.
        /// </summary>
        /// <param name="dat">Data.</param>
        public void AddDataToCollect(string dat)
        {
            _generalAPI.AddDataToCollect(dat);
        }

        /// <summary>
        /// Close docking window.
        /// </summary>
        /// <param name="viewModel">ViewModel.</param>
        public void CloseDockingWindow(IRCXUserControlViewModel viewModel)
        {
            _windowAPI_V3?.CloseDockingWindowAsync(viewModel);
        }

        /// <summary>
        /// Show message box.
        /// </summary>
        /// <param name="msg">Message.</param>
        public void ShowMsg(string msg)
        {
            _windowAPI?.ShowMessageBox(
                new(Main.CommonId, Caption.ExtensionName), new(msg),
                IRCXWindowAPI.ButtonType.OK, IRCXWindowAPI.IconType.None);
        }

        /// <summary>
        /// Show confirmation message box.
        /// </summary>
        /// <param name="msg">Message.</param>
        /// <returns>Returns Yes when value is True.</returns>
        public bool ShowConfirmMsg(string msg)
        {
            return _windowAPI?.ShowMessageBox(
                new(Main.CommonId, Caption.ExtensionName), new(msg),
                IRCXWindowAPI.ButtonType.Yes_No, IRCXWindowAPI.IconType.Question) == IRCXWindowAPI.ResponseType.Yes;
        }

        /// <summary>
        /// Get controller error message.
        /// </summary>
        /// <param name="errNo">Error number.</param>
        /// <returns>Error message.</returns>
        public string GetControllerErrMsg(int errNo)
        {
            return _controllerAPI_V2.GetMessage(errNo);
        }

        /// <summary>
        /// Connect controller.
        /// </summary>
        /// <returns>Task.</returns>
        public async Task ConnectController()
        {
            await _controllerConnectionAPI.ConnectControllerAsync();
        }

        /// <summary>
        /// Disconnect controller.
        /// </summary>
        /// <returns>Task.</returns>
        public async Task DisconnectController()
        {
            await _controllerConnectionAPI.DisconnectControllerAsync();
        }

        /// <summary>
        /// Get controller state.
        /// </summary>
        public void GetControllerState()
        {
            State.IsEStopOn = _controllerAPI.IsEmergencyStopped ?? false;
            State.IsSafeguardOn = _controllerAPI.IsSafeguardOpened ?? false;
            State.SystemErrorCode = _controllerAPI_V2.SystemErrorCode ?? 0;
            State.SystemErrorOccurred = _controllerAPI.IsSystemErrorOccurred ?? false;
            State.SystemWarningCode = _controllerAPI_V2.SystemWarningCode ?? 0;
            State.IsMotorOn = _controllerAPI.IsMotorOn ?? false;
            State.IsPowerHigh = _controllerAPI.IsPowerHigh ?? false;
        }

        /// <summary>
        /// Abort SPEL command Ex.
        /// </summary>
        /// <returns>Task.</returns>
        public async Task AbortSPELCmdEx()
        {
            try
            {
                await _programExecutionAPI_V2.AbortSpelCommandAsync();
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Start task.
        /// </summary>
        /// <param name="functionName">Function name.</param>
        /// <returns>Result.</returns>
        public async Task<RCXCommon.RCXResult> StartTask(string functionName)
        {
            var result = await _programExecutionAPI.StartFunctionAsync(functionName, false, false, Main.CommonId);

            return result;
        }

        /// <summary>
        /// Stop task.
        /// </summary>
        /// <returns>Result.</returns>
        public async Task<RCXCommon.RCXResult> StopTask()
        {
            var result = await _programExecutionAPI.StopAsync(false, Main.CommonId);

            return result;
        }

        public Func<string, string, bool>? ExecAppCommandAction { get; set; }
        public Action<string, bool>? TxtToDisplayAction { get; set; }
        public Func<Task>? CmdEndAction { get; set; }

        public Func<bool>? SpeechOutRequest { get; set; }
        public Func<bool>? SpeechOutReply { get; set; }

        private bool _running;

        /// <summary>
        /// Whether the request command is running.
        /// </summary>
        public bool IsRunning => _running;

        /// <summary>
        /// Request command.
        /// </summary>
        /// <param name="cmd">Command.</param>
        /// <param name="description">Description.</param>
        /// <returns>Result text.</returns>
        public async Task<string> ReqCmd(string cmd, string description)
        {
            if (ExecAppCommandAction?.Invoke(cmd, description) ?? false)
            {
                return "";
            }

            if (_running)
            {
                return "";
            }

            _running = true;

            var historyItem = new CommandHistoryItem();

            var ret = "";
            var txt = "";
            var voc = "";

            if (!string.IsNullOrEmpty(description))
            {
                txt += $"> {description} ({cmd})";
                voc = description;
                historyItem.Request = $"{description} ({cmd})";
            }
            else
            {
                txt += $"> {cmd}";
                voc = cmd;
                historyItem.Request = cmd;
            }

            TxtToDisplayAction?.Invoke(txt, false);

            var error = true;

            try
            {
                if (SpeechOutRequest?.Invoke() ?? false)
                {
                    await Vocalization.Instance.Vocalize($"{voc}{Conf.Set.SpeechRunWord}", true);
                }

                var contJogPrefix = "Extension_CMD_Jog";

                if (cmd.StartsWith(contJogPrefix))
                {
                    var result = await StartContJog(cmd.Substring(contJogPrefix.Length));

                    error = result != RCXCommon.RCXResult.Success;
                    historyItem.Result = result.ToString();
                }
                else
                {
                    var retCmd = await _programExecutionAPI_V2.ExecuteSpelCommandExAsync(cmd, 0);
                    ret = retCmd.Item3;
                    txt += $"\n{retCmd.Item3}";

                    error = retCmd.Item1 != RCXCommon.RCXResult.Success;

                    historyItem.Result = retCmd.Item1.ToString();
                    historyItem.Reply = ret;
                }

                if (SpeechOutReply?.Invoke() ?? false)
                {
                    var replyTxt = "";

                    if (error)
                    {
                        replyTxt += $"{Conf.Set.SpeechErrorOccurredWord}";
                    }

                    replyTxt += ret;

                    await Vocalization.Instance.Vocalize(replyTxt, false);
                }
            }
            catch (Exception ex)
            {
                txt += $"\n{ex.Message}";
            }
            finally
            {
                _running = false;
                TxtToDisplayAction?.Invoke(txt, error);
            }

            if (CommandHistory.Instance.Rec)
            {
                historyItem.EndTime = DateTime.Now;
                CommandHistory.Instance.AddItem(historyItem);
            }
            
            return ret;
        }

        [DllImport("user32")]
        private static extern short GetAsyncKeyState(int vKey);

        private const int VK_LBUTTON = 0x01;

        private static bool IsLeftButtonDownNow()
        {
            return ((GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0);
        }

        /// <summary>
        /// Set jog speed.
        /// </summary>
        /// <param name="fast">True: Fast. / False: Slow.</param>
        public void SetJogSpeed(bool fast)
        {
            _robotManagerAPI.SysJogSpeed = fast ? RCXJogSpeed.Fast : RCXJogSpeed.Slow;
        }

        private async Task InitJogger()
        {
            if (_jogger == null || !_jogger.IsValid)
            {
                _jogger = await _robotManagerAPI.CreateJoggerAsync();
                _jogger.ShouldKeepJogging = () =>
                {
                    return IsLeftButtonDownNow();
                };
            }
        }

        /// <summary>
        /// Start continuous jog.
        /// </summary>
        /// <param name="txt">Jog type text.</param>
        /// <returns>Result.</returns>
        public async Task<RCXCommon.RCXResult> StartContJog(string? txt)
        {
            RCXCommon.RCXResult result = RCXCommon.RCXResult.Failure;

            if (string.IsNullOrEmpty(txt))
            {
                return result;
            }

            var contJogType = _contJogTypes.FirstOrDefault(t => t.Txt == txt);

            if (contJogType == null)
            {
                return result;
            }

            await InitJogger();

            if (_jogger == null)
            {
                return result;
            }

            if (contJogType.JogMode == RCXJogMode.Joint)
            {
                _robotManagerAPI.SysJogMode = RCXJogMode.Joint;

                var ret = await _jogger.StartJointJogAsync(contJogType.JointAxis, contJogType.Plus, true);
                result = ret.Item1;

                if (ret.Item1 != RCXCommon.RCXResult.Success && ret.Item1 != RCXCommon.RCXResult.IsJoggingAlready)
                {
                    if (!string.IsNullOrEmpty(ret.Item2))
                    {
                        ShowMsg(ret.Item2);
                    }
                }
            }
            else
            {
                _robotManagerAPI.SysJogMode = contJogType.JogMode;

                var ret = await _jogger.StartCartesianJogAsync(contJogType.CartesianAxis, contJogType.Plus, true);
                result = ret.Item1;

                if (ret.Item1 != RCXCommon.RCXResult.Success && ret.Item1 != RCXCommon.RCXResult.IsJoggingAlready)
                {
                    if (!string.IsNullOrEmpty(ret.Item2))
                    {
                        ShowMsg(ret.Item2);
                    }
                }
            }

            return result;
        }
    }
}
