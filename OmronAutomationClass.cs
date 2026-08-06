#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using libplctag;
using libplctag.DataTypes;
using ShortPlcMapper = libplctag.DataTypes.IntPlcMapper;

namespace Automation_Class
{
    public sealed class OmronConnectionSettings
    {
        public string Gateway { get; set; } = string.Empty;
        public string Path { get; set; } = "1,0";
        public int PollingIntervalMs { get; set; } = 200;
        public int TimeoutMs { get; set; } = 5000;
        public Protocol Protocol { get; set; } = Protocol.ab_eip;
        public PlcType PlcType { get; set; } = PlcType.Omron;
    }

    public sealed class OmronAutomationClass : IDisposable
    {
        private enum TagKind
        {
            Bool,
            Real,
            Dint,
            Short,
            String
        }

        private enum AlertFormat
        {
            ToString,
            RawString,
            Round,
            TrimNull
        }

        private sealed class TagRegistration
        {
            public TagRegistration(string tagName, TagKind kind, string propertyName, string eventName, AlertFormat format, int decimals, int stringLength, bool inferredType)
            {
                TagName = tagName;
                Kind = kind;
                PropertyName = propertyName;
                EventName = eventName;
                Format = format;
                Decimals = decimals;
                StringLength = stringLength;
                InferredType = inferredType;
            }

            public string TagName { get; }
            public TagKind Kind { get; }
            public string PropertyName { get; }
            public string EventName { get; }
            public AlertFormat Format { get; }
            public int Decimals { get; }
            public int StringLength { get; }
            public bool InferredType { get; }
        }

        // Omron tag names are assumed to match the legacy Beckhoff ADS symbol names unless the
        // original source omitted the registration and the tag had to be inferred from the handler name.
        private static readonly TagRegistration[] Registrations = new TagRegistration[]
        {
            new TagRegistration("gAg_SensorReadOut.Compressor_Pressure_Level", TagKind.Real, "Compressor_Pressure_LevelAlert", "Compressor_Pressure_LevelAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Filt_O2_Level", TagKind.Real, "Filt_O2_LevelAlert", "Filt_O2_LevelAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Inertgas_Pressure", TagKind.Real, "Inertgas_PressureAlert", "Inertgas_PressureAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Inertgas_Airflow", TagKind.Real, "Inertgas_AirflowAlert", "Inertgas_AirflowAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.PC_Oxygen_Level", TagKind.Real, "PC_Oxygen_LevelAlert", "PC_Oxygen_LevelAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Thermocouple_Reading", TagKind.Real, "Thermocouple_ReadingAlert", "Thermocouple_ReadingAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Thermocouple_Reading_2", TagKind.Real, "Thermocouple_Reading_2Alert", "Thermocouple_Reading_2Alert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.ScannerTemperature", TagKind.Real, "ScannerTemperatureAlert", "ScannerTemperatureAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Blower_Airflow", TagKind.Real, "Blower_AirflowAlert", "Blower_AirflowAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.Blower_Pressure", TagKind.Real, "Blower_PressureAlert", "Blower_PressureAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.PC_Pressure", TagKind.Real, "PC_PressureAlert", "PC_PressureAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.DiffPressure_F1", TagKind.Real, "DiffPressure_F1Alert", "DiffPressure_F1Alert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.DiffPressure_F2", TagKind.Real, "DiffPressure_F2Alert", "DiffPressure_F2Alert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAg_SensorReadOut.PC_Temperature", TagKind.Real, "PC_TemperatureAlert", "PC_TemperatureAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gAxisFeedback.Axes_Powered", TagKind.Bool, "Axes_PoweredAlert", "Axes_PoweredAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.AxisInError", TagKind.Bool, "AxisInErrorAlert", "AxisInErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.DispaxisErrID", TagKind.Dint, "DispaxisErrIDAlert", "DispaxisErrIDAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.DispenableError", TagKind.Bool, "DispenableErrorAlert", "DispenableErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Disp_BottomHomed", TagKind.Bool, "Disp_BottomHomedAlert", "Disp_BottomHomedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Disp_Homed", TagKind.Bool, "Disp_HomedAlert", "Disp_HomedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Motor_Temperature[2]", TagKind.Short, "D_Motor_TemperatureAlert", "D_Motor_TemperatureAlert", AlertFormat.Round, 1, 0, false),
            new TagRegistration("gAxisFeedback.ReadPosition[2]", TagKind.Real, "D_ReadPositionAlert", "D_ReadPositionAlert", AlertFormat.Round, 3, 0, false),
            new TagRegistration("gAxisFeedback.ReadTorque[2]", TagKind.Real, "D_ReadTorqueAlert", "D_ReadTorqueAlert", AlertFormat.Round, 1, 0, false),
            new TagRegistration("gAxisFeedback.Error_Ack_Done", TagKind.Bool, "Error_Ack_DoneAlert", "Error_Ack_DoneAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Error_Reset_Done", TagKind.Bool, "Error_Reset_DoneAlert", "Error_Reset_DoneAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.RecoaterRight_Homing_Done", TagKind.Bool, "RecoaterRight_Homing_DoneAlert", "RecoaterRight_Homing_DoneAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Recoater_Homing_Done", TagKind.Bool, "Recoater_Homing_DoneAlert", "Recoater_Homing_DoneAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.RecoaxisErrID", TagKind.Dint, "RecoaxisErrIDAlert", "RecoaxisErrIDAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.RecoenableError", TagKind.Bool, "RecoenableErrorAlert", "RecoenableErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Reset_Done", TagKind.Bool, "Reset_DoneAlert", "Reset_DoneAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.Motor_Temperature[3]", TagKind.Short, "R_Motor_TemperatureAlert", "R_Motor_TemperatureAlert", AlertFormat.Round, 1, 0, false),
            new TagRegistration("gAxisFeedback.ReadPosition[3]", TagKind.Real, "R_ReadPositionAlert", "R_ReadPositionAlert", AlertFormat.Round, 3, 0, false),
            new TagRegistration("gAxisFeedback.ReadTorque[3]", TagKind.Real, "R_ReadTorqueAlert", "R_ReadTorqueAlert", AlertFormat.Round, 1, 0, false),
            new TagRegistration("gAxisFeedback.ZaxisErrID", TagKind.Dint, "ZaxisErrIDAlert", "ZaxisErrIDAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.ZenableError", TagKind.Bool, "ZenableErrorAlert", "ZenableErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Z_BottomHomed", TagKind.Bool, "Z_BottomHomedAlert", "Z_BottomHomedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Z_Homing_Done", TagKind.Bool, "Z_Homing_DoneAlert", "Z_Homing_DoneAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Motor_Temperature[1]", TagKind.Short, "Z_Motor_TemperatureAlert", "Z_Motor_TemperatureAlert", AlertFormat.Round, 1, 0, false),
            new TagRegistration("gAxisFeedback.ReadPosition[1]", TagKind.Real, "Z_ReadPositionAlert", "Z_ReadPositionAlert", AlertFormat.Round, 3, 0, false),
            new TagRegistration("gAxisFeedback.ReadTorque[1]", TagKind.Real, "Z_ReadTorqueAlert", "Z_ReadTorqueAlert", AlertFormat.Round, 3, 0, false),
            new TagRegistration("gAxisFeedback.Z_NcAxisError", TagKind.Bool, "Z_NcAxisErrorAlert", "Z_NcAxisErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.R_NcAxisError", TagKind.Bool, "R_NcAxisErrorAlert", "R_NcAxisErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.D_NcAxisError", TagKind.Bool, "D_NcAxisErrorAlert", "D_NcAxisErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Z_AxisStatus", TagKind.Bool, "Z_AxisStatusAlert", "Z_AxisStatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.D_AxisStatus", TagKind.Bool, "D_AxisStatusAlert", "D_AxisStatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.R_AxisStatus", TagKind.Bool, "R_AxisStatusAlert", "R_AxisStatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Z_BB_Triggered", TagKind.Bool, "Z_BB_TriggeredAlert", "Z_BB_TriggeredAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.D_BB_Triggered", TagKind.Bool, "D_BB_TriggeredAlert", "D_BB_TriggeredAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.R_RH_Triggered", TagKind.Bool, "R_RH_TriggeredAlert", "R_RH_TriggeredAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.Z_TB_Triggered", TagKind.Bool, "Z_TB_TriggeredAlert", "Z_TB_TriggeredAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.D_TB_Triggered", TagKind.Bool, "D_TB_TriggeredAlert", "D_TB_TriggeredAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.R_LH_Triggered", TagKind.Bool, "R_LH_TriggeredAlert", "R_LH_TriggeredAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.All_Error_OK", TagKind.Bool, "All_Error_OKAlert", "All_Error_OKAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.All_Filtration_Valvs_OK", TagKind.Bool, "All_Filtration_Valvs_OKAlert", "All_Filtration_Valvs_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Filter_1_Clogged", TagKind.Bool, "Filter_1_CloggedAlert", "Filter_1_CloggedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Filter_2_Clogged", TagKind.Bool, "Filter_2_CloggedAlert", "Filter_2_CloggedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.PowderEmpty", TagKind.Bool, "PowderEmptyAlert", "PowderEmptyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.RFS_Flooding_ON", TagKind.Bool, "RFS_Flooding_ONAlert", "RFS_Flooding_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.PC_FloodingHP_ON", TagKind.Bool, "PC_FloodingHP_ONAlert", "PC_FloodingHP_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.PC_FloodingLP_ON", TagKind.Bool, "PC_FloodingLP_ONAlert", "PC_FloodingLP_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.ScannerCoolingFan_ON", TagKind.Bool, "ScannerCoolingFan_ONAlert", "ScannerCoolingFan_ONAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.InflatableSeal_ON", TagKind.Bool, "InflatableSeal_ONAlert", "InflatableSeal_ONAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.PC_O2Exhaust_ON", TagKind.Bool, "PC_O2_exhaustONAlert", "PC_O2_exhaustONAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.PC_PressureExhaust_ON", TagKind.Bool, "PC_PressureExhaust_ONAlert", "PC_PressureExhaust_ONAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.O2_Below_2", TagKind.Bool, "O2_Below_2Alert", "O2_Below_2Alert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gAxisFeedback.Z_In_ReadyMode", TagKind.Bool, "Z_In_ReadyModeAlert", "Z_In_ReadyModeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Disp_In_ReadyMode", TagKind.Bool, "Disp_In_ReadyModeAlert", "Disp_In_ReadyModeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Reco_In_ReadyMode", TagKind.Bool, "Reco_In_ReadyModeAlert", "Reco_In_ReadyModeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Pc_Depressurized", TagKind.Bool, "Pc_DepressurizedAlert", "Pc_DepressurizedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Filter_1_Clogging_Alert", TagKind.Bool, "Filter_1_Clogging_Alert_Alert", "Filter_1_Clogging_Alert_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Filter_2_Clogging_Alert", TagKind.Bool, "Filter_2_Clogging_Alert_Alert", "Filter_2_Clogging_Alert_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.PC_Glove_Door_Closed", TagKind.Bool, "PC_Glove_Door_Closed_Alert", "PC_Glove_DoorClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.PC_Main_Door_Closed", TagKind.Bool, "PC_Main_Door_Closed_Alert", "PC_Main_Door_ClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.start_sintering", TagKind.Bool, "start_sintering_Alert", "start_sintering_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.Inert_gas_selection_not_done", TagKind.Bool, "Inert_gas_selection_not_done_Alert", "Inert_gas_selection_not_done_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gAxisFeedback.filter_selection_not_done", TagKind.Bool, "filter_selection_not_done_Alert", "filter_selection_not_done_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.AckAxisError", TagKind.Bool, "AckAxisErrorAlert", "AckAxisErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.All_Flooding_On", TagKind.Bool, "All_Flooding_OnAlert", "All_Flooding_OnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ArgonBottleOn", TagKind.Bool, "ArgonBottleOnAlert", "ArgonBottleOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.AxisRelease", TagKind.Bool, "AxisReleaseAlert", "AxisReleaseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.BlowerOn", TagKind.Bool, "BlowerOnAlert", "BlowerOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Bypass_OxySafety", TagKind.Bool, "Bypass_OxySafetyAlert", "Bypass_OxySafetyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.CancelStart", TagKind.Bool, "CancelStartAlert", "CancelStartAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ControlVoltageOn", TagKind.Bool, "ControlVoltageOnAlert", "ControlVoltageOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispHalt", TagKind.Bool, "DispHaltAlert", "DispHaltAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispHome", TagKind.Bool, "DispHomeAlert", "DispHomeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispJogNeg", TagKind.Bool, "DispJogNegAlert", "DispJogNegAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispJogPos", TagKind.Bool, "DispJogPosAlert", "DispJogPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispNJog_by_Pos", TagKind.Bool, "DispNJog_by_PosAlert", "DispNJog_by_PosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispPJog_by_Pos", TagKind.Bool, "DispPJog_by_PosAlert", "DispPJog_by_PosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DispStop", TagKind.Bool, "DispStopAlert", "DispStopAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.DoorLock", TagKind.Bool, "DoorLockAlert", "DoorLockAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Drive_Reset", TagKind.Bool, "Drive_ResetAlert", "Drive_ResetAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Hard_Stop", TagKind.Bool, "Hard_StopAlert", "Hard_StopAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.HeaterOn", TagKind.Bool, "HeaterOnAlert", "HeaterOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.InertGasFlood", TagKind.Bool, "InertGasFloodAlert", "InertGasFloodAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ManualLaserOn", TagKind.Bool, "ManualLaserOnAlert", "ManualLaserOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Pause_Print", TagKind.Bool, "Pause_PrintAlert", "Pause_PrintAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.PCIllumination", TagKind.Bool, "PCIlluminationAlert", "PCIlluminationAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.PC_CoolingFan", TagKind.Bool, "PC_CoolingFanAlert", "PC_CoolingFanAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Platform_Leveling", TagKind.Bool, "Platform_LevelingAlert", "Platform_LevelingAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoHalt", TagKind.Bool, "RecoHaltAlert", "RecoHaltAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoLeftHome", TagKind.Bool, "RecoLeftHomeAlert", "RecoLeftHomeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoRightHome", TagKind.Bool, "RecoRightHomeAlert", "RecoRightHomeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoJogNeg", TagKind.Bool, "RecoJogNegAlert", "RecoJogNegAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoJogPos", TagKind.Bool, "RecoJogPosAlert", "RecoJogPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoNJog_by_Pos", TagKind.Bool, "RecoNJog_by_PosAlert", "RecoNJog_by_PosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoPJog_by_Pos", TagKind.Bool, "RecoPJog_by_PosAlert", "RecoPJog_by_PosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RecoStop", TagKind.Bool, "StopAxisRecoAlert", "StopAxisRecoAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Reset_All", TagKind.Bool, "Reset_AllAlert", "Reset_AllAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Resume_Print", TagKind.Bool, "Resume_PrintAlert", "Resume_PrintAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.RFS_Flooding_On", TagKind.Bool, "RFS_FloodingAlert", "RFS_FloodingAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ServAll_Flooding_OFF", TagKind.Bool, "ServAll_Flooding_OFFAlert", "ServAll_Flooding_OFFAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ServAxisRelease", TagKind.Bool, "ServAxisReleaseAlert", "ServAxisReleaseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.SievingUnit_InertGasFlood", TagKind.Bool, "SievingUnit_InertGasFloodAlert", "SievingUnit_InertGasFloodAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Start_Print", TagKind.Bool, "StartPrintAlert", "StartPrintAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.StopAxisDisp", TagKind.Bool, "StopAxisDispAlert", "StopAxisDispAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.StopAxisReco", TagKind.Bool, "StopAxisRecoAlert", "StopAxisRecoAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.StopAxis", TagKind.Bool, "StopAxisAlert", "StopAxisAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.StopPrint", TagKind.Bool, "StopPrintAlert", "StopPrintAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ZaxisHome", TagKind.Bool, "ZaxisHomeAlert", "ZaxisHomeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_BB_To_BH", TagKind.Bool, "Z_BB_To_BHAlert", "Z_BB_To_BHAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_Halt", TagKind.Bool, "Z_HaltAlert", "Z_HaltAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_JogNeg", TagKind.Bool, "Z_JogNegAlert", "Z_JogNegAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_JogPos", TagKind.Bool, "Z_JogPosAlert", "Z_JogPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_NJogbyPos", TagKind.Bool, "Z_NJogbyPosAlert", "Z_NJogbyPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_PJogbyPos", TagKind.Bool, "Z_PJogbyPosAlert", "Z_PJogbyPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_Stop", TagKind.Bool, "Z_StopAlert", "Z_StopAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Z_TB_To_TH", TagKind.Bool, "Z_TB_To_THAlert", "Z_TB_To_THAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.HomeAll", TagKind.Bool, "HomeAllAlert", "HomeAllAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.GloveDoorLock", TagKind.Bool, "GloveDoorLockAlert", "GloveDoorLockAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.PCflooding_At_HP", TagKind.Bool, "PCflooding_At_HPAlert", "PCflooding_At_HPAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.PCflooding_At_LP", TagKind.Bool, "PCflooding_At_LPAlert", "PCflooding_At_LPAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ScannerAirSupplay", TagKind.Bool, "ScannerAirSupplayAlert", "ScannerAirSupplayAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gHmiControl.PC_O2_exhaustON", TagKind.Bool, "PC_O2_exhaustONAlert", "PC_O2_exhaustONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.PC_Pressure_exhaustON", TagKind.Bool, "PC_Pressure_exhaustONAlert", "PC_Pressure_exhaustONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.InflatableSealAirON", TagKind.Bool, "InflatableSealAirONAlert", "InflatableSealAirONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.JobPreparation", TagKind.Bool, "JobPreparationAlert", "JobPreparationAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.OxLt2", TagKind.Bool, "OxLt2Alert", "OxLt2Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.OxLt5", TagKind.Bool, "OxLt5Alert", "OxLt5Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.OxLt17", TagKind.Bool, "OxLt17Alert", "OxLt17Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.OxLt19", TagKind.Bool, "OxLt19Alert", "OxLt19Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Heater_ON_AfterBuild", TagKind.Bool, "Heater_ON_AfterBuildAlert", "Heater_ON_AfterBuildAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Blower_ON_AfterBuild", TagKind.Bool, "Blower_ON_AfterBuildAlert", "Blower_ON_AfterBuildAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Flooding_ON_AfterBuild", TagKind.Bool, "Flooding_ON_AfterBuildAlert", "Flooding_ON_AfterBuildAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Auto_Blower_Control", TagKind.Bool, "Auto_Blower_ControlAlert", "Auto_Blower_ControlAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ADS_Build_TopLim", TagKind.Bool, "ADS_Build_TopLimAlert", "ADS_Build_TopLimAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ADS_Build_BottomLim", TagKind.Bool, "ADS_Build_BottomLimAlert", "ADS_Build_BottomLimAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ADS_Dispenser_TopLim", TagKind.Bool, "ADS_Dispenser_TopLimAlert", "ADS_Dispenser_TopLimAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ADS_Dispenser_BottomLim", TagKind.Bool, "ADS_Dispenser_BottomLimAlert", "ADS_Dispenser_BottomLimAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ADS_Recoater_LeftLim", TagKind.Bool, "ADS_Recoater_LeftLimAlert", "ADS_Recoater_LeftLimAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ADS_Recoater_RightLim", TagKind.Bool, "ADS_Recoater_RightLimAlert", "ADS_Recoater_RightLimAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Pc_Depressurize", TagKind.Bool, "PC_DedepressurizeAlert", "PC_De_DepressurizeAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.PowderCleaningValve", TagKind.Bool, "PowderCleaningAlert", "PowderCleaningAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Single_Filter_Select", TagKind.Bool, "SingleFilterAlert", "SingleFilterAlertAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.Dual_Filter_Select", TagKind.Bool, "DualFilterAlert", "Dual_Filter_Selection", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.N2GasSelected", TagKind.Bool, "N2GasSelectedAlert", "N2GasSelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ArgonGasSelected", TagKind.Bool, "ArgonGasSelectedAlert", "ArgonGasSelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.layer_execution_ended", TagKind.Bool, "layer_execution_ended", "layer_execution_ended_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.layer_execution_started", TagKind.Bool, "layer_execution_started", "layer_execution_started_Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiControl.ActiveConfiguration", TagKind.Bool, "ActivateConfigurationAlert", "ActiveConfigurationAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.BlowerSpeed", TagKind.Real, "BlowerSpeedAlert", "BlowerSpeedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.DispJogPos", TagKind.Real, "DispJogPosparamAlert", "DispJogPosparamAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.DispVelocity", TagKind.Real, "DispVelocityAlert", "DispVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Heater_Temp", TagKind.Real, "Heater_TempAlert", "Heater_TempAlert", AlertFormat.Round, 2, 0, false),
            new TagRegistration("gHmiParam.PCoxyThresholdValue", TagKind.Real, "PCoxyThresholdValueAlert", "PCoxyThresholdValueAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.PCpressureValue", TagKind.Real, "PCpressureValueAlert", "PCpressureValueAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.RecoJogPos", TagKind.Real, "RecoJogPosparamAlert", "RecoJogPosparamAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.RecoVelocity", TagKind.Real, "RecoVelocityAlert", "RecoVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.SetOxygen", TagKind.Real, "SetOxygenAlert", "SetOxygenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.TimeDelay", TagKind.Real, "TimeDelayAlert", "TimeDelayAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.ZaxJogPos", TagKind.Real, "ZaxJogPosparamAlert", "ZaxJogPosparamAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.ZaxVelocity", TagKind.Real, "ZaxVelocityAlert", "ZaxVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Z_TorqueLimit", TagKind.Real, "Z_TorqueLimitAlert", "Z_TorqueLimitAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.R_TorqueLimit", TagKind.Real, "R_TorqueLimitAlert", "R_TorqueLimitAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.D_TorqueLimit", TagKind.Real, "D_TorqueLimitAlert", "D_TorqueLimitAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.PC_DoorThresholdValue", TagKind.Real, "PC_DoorThresholdValueAlert", "PC_DoorThresholdValueAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gHmiParam.Ads_Build_TopLimPos", TagKind.Real, "Ads_Build_TopLimPosAlert", "Ads_Build_TopLimPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Ads_Build_BottomLimPos", TagKind.Real, "Ads_Build_BottomLimPosAlert", "Ads_Build_BottomLimPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Ads_Dispenser_TopLimPos", TagKind.Real, "Ads_Dispenser_TopLimPosAlert", "Ads_Dispenser_TopLimPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Ads_Dispenser_BottomLimPos", TagKind.Real, "Ads_Dispenser_BottomLimPosAlert", "Ads_Dispenser_BottomLimPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Ads_Recoater_LeftLimPos", TagKind.Real, "Ads_Recoater_LeftLimPosAlert", "Ads_Recoater_LeftLimPosAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Ads_Recoater_RightLimPos", TagKind.Real, "Ads_Recoater_RightLimPosAlert", "Ads_Recoater_RightLimPosAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("gHmiParam.SetPowderEmptyWarning", TagKind.Real, "SetPowderEmptyWarningAlert", "SetPowderEmptyWarningAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Z_BL_Compensation", TagKind.Real, "Z_BL_CompensationAlert", "Z_BL_CompensationAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Disp_BL_Compensation", TagKind.Real, "Disp_BL_CompensationAlert", "Disp_BL_CompensationAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Reco_BL_Compensation", TagKind.Real, "Reco_BL_CompensationAlert", "Reco_BL_CompensationAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Filter_Clogging_Pressure", TagKind.Real, "Filter_Clogging_PressureAlert", "Filter_Clogging_PressureAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Filter_Clogged_Pressure", TagKind.Real, "Filter_Clogged_PressureAlert", "Filter_Clogged_PressureAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Safe_DoorOpen_temp", TagKind.Real, "Safe_DoorOpen_tempAlert", "Safe_DoorOpen_tempAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Safe_DoorOpen_Oxy", TagKind.Real, "Safe_DoorOpen_OxyAlert", "Safe_DoorOpen_OxyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.PC_Temp_ThresholdValue", TagKind.Real, "PC_Temp_ThresholdValueAlert", "PC_Temp_ThresholdValueAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.BlowerONlimit", TagKind.Real, "BlowerONlimitAlert", "BlowerONlimitAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.BlowerOFFlimit", TagKind.Real, "BlowerOFFlimitAlert", "BlowerOFFlimitAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.MaxVelocity", TagKind.Real, "MaxVelocityAlert", "MaxVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.MinVelocity", TagKind.Real, "MinVelocityAlert", "MinVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.RecoMaxVelocity", TagKind.Real, "RecoMaxVelocityAlert", "RecoMaxVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.RecoSafeVelocity", TagKind.Real, "RecoSafeVelocityAlert", "RecoSafeVelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.Z_axisDev", TagKind.Real, "Z_axisDevAlert", "Z_axisDevAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.D_axisDev", TagKind.Real, "D_axisDevAlert", "D_axisDevAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("gHmiParam.R_axisDev", TagKind.Real, "R_axisDevAlert", "R_axisDevAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.CountDownValue", TagKind.Real, "CountDownValueAlert", "CountDownValueAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.D_Velocity", TagKind.Real, "D_VelocityAlert", "D_VelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.LayerEnd", TagKind.Bool, "LayerEndAlert", "LayerEndAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Loop_Conditions_Ok", TagKind.Bool, "Loop_Conditions_OkAlert", "Loop_Conditions_OkAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.LayerStart", TagKind.Bool, "LayerStartAlert", "LayerStartAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Layer_Thickness", TagKind.Real, "Layer_ThicknessAlert", "Layer_ThicknessAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Leveling_Done", TagKind.Bool, "Leveling_DoneAlert", "Leveling_DoneAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.LogData", TagKind.Bool, "LogDataAlert", "LogDataAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.PowderDosage", TagKind.Real, "PowderDosageAlert", "PowderDosageAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Process_Aborted", TagKind.Bool, "Process_AbortedAlert", "Process_AbortedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Process_Paused", TagKind.Bool, "Process_PausedAlert", "Process_PausedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Reco_LevelingVel", TagKind.Real, "Reco_LevelingVelAlert", "Reco_LevelingVelAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Reset_Done", TagKind.Bool, "Reset_DoneLoopAlert", "Reset_DoneLoopAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("Loop_Parameters.RR_Velocity", TagKind.Real, "RR_VelocityAlert", "RR_VelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.R_Velocity", TagKind.Real, "R_VelocityAlert", "R_VelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.TimeUp", TagKind.Bool, "TimeUpAlert", "TimeUpAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Z_Velocity", TagKind.Real, "Z_VelocityAlert", "Z_VelocityAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.R_LoopDistance", TagKind.Real, "R_LoopDistanceAlert", "R_LoopDistanceAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Print_Stopped", TagKind.Bool, "Print_StoppedAlert", "Print_StoppedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Z_bufferDistance", TagKind.Real, "Z_bufferDistanceAlert", "Z_bufferDistanceAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.D_bufferDistance", TagKind.Real, "D_bufferDistanceAlert", "D_bufferDistanceAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.Selected_Powder", TagKind.Real, "Selected_PowderAlert", "Selected_PowderAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Loop_Parameters.HMI_Closed", TagKind.Bool, "HMI_ClosedAlert", "HMI_ClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.AxesFuseSupply_OK", TagKind.Bool, "AxesFuseSupply_OKAlert", "AxesFuseSupply_OKAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.AxesMainSupply_OK", TagKind.Bool, "AxesMainSupply_OKAlert", "AxesMainSupply_OKAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.ChillerSupply_OK", TagKind.Bool, "ChillerSupply_OKAlert", "ChillerSupply_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.DCsupply_OK", TagKind.Bool, "DCsupply_OKAlert", "DCsupply_OKAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.Dc_48vSupply_OK", TagKind.Bool, "Dc_48vSupply_OKAlert", "Dc_48vSupply_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Disp_BottomBackupLS", TagKind.Bool, "Disp_BottomBackupLSAlert", "Disp_BottomBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Disp_BottomLS", TagKind.Bool, "Disp_BottomLSAlert", "Disp_BottomLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Disp_TopBackupLS", TagKind.Bool, "Disp_TopBackupLSAlert", "Disp_TopBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Disp_TopLS", TagKind.Bool, "Disp_TopLSAlert", "Disp_TopLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_2_OutletOpen", TagKind.Bool, "Filter_2_OutletOpenAlert", "Filter_2_OutletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_1_InletOpen", TagKind.Bool, "Filter_1_InletOpenAlert", "Filter_1_InletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_1_OutletOpen", TagKind.Bool, "Filter_1_OutletOpenAlert", "Filter_1_OutletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_2_InletOpen", TagKind.Bool, "Filter_2_InletOpenAlert", "Filter_2_InletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.FiltrationSupply_OK", TagKind.Bool, "FiltrationSupply_OKAlert", "FiltrationSupply_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.LaserSupply_OK", TagKind.Bool, "LaserSupply_OKAlert", "LaserSupply_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.R_LeftBackUpLS", TagKind.Bool, "R_LeftBackUpLSAlert", "R_LeftBackUpLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.R_LeftLS", TagKind.Bool, "R_LeftLSAlert", "R_LeftLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.R_RightBackUpLS", TagKind.Bool, "R_RightBackUpLSAlert", "R_RightBackUpLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.R_RightLS", TagKind.Bool, "R_RightLSAlert", "R_RightLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.ScannerSupply_OK", TagKind.Bool, "ScannerSupply_OKAlert", "ScannerSupply_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.SievingUnitSupply_OK", TagKind.Bool, "SievingUnitSupply_OKAlert", "SievingUnitSupply_OKAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.Z_BottomBackupLS", TagKind.Bool, "Z_BottomBackupLSAlert", "Z_BottomBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Z_BottomLS", TagKind.Bool, "Z_BottomLSAlert", "Z_BottomLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Z_TopBackupLS", TagKind.Bool, "Z_TopBackupLSAlert", "Z_TopBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Z_TopLS", TagKind.Bool, "Z_TopLSAlert", "Z_TopLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.GloveDoor_M_Feedback", TagKind.Bool, "GloveDoorOpen_M_feedbackAlert", "GloveDoorOpen_M_feedbackAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.GloveDoor_Closed", TagKind.Bool, "GloveDoorClosedAlert", "GloveDoorClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.gDo_ScannerCompressedAir", TagKind.Bool, "ScannerCompressedAirAlert", "ScannerCompressedAirAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.gDo_EP_coolingFan", TagKind.Bool, "EP_coolingFanAlert", "EP_coolingFanAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.PC_Monito_Scanner_PS_Fuse", TagKind.Bool, "PC_Monitor_PS_FuseAlert", "PC_Monitor_PS_FuseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PnematicValves_PS_Fuse", TagKind.Bool, "PneumaticValves_PS_FuseAlert", "PneumaticValves_PS_FuseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Sensors_PS_Fuse", TagKind.Bool, "Sensors_PS_FuseAlert", "Sensors_PS_FuseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.LaserIs_Ready", TagKind.Bool, "LaserPSReadyAlert", "LaserPSReadyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.LaserEmissionON", TagKind.Bool, "LaserEmissionONAlert", "LaserEmissionONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.LaserIsInError", TagKind.Bool, "LaserIsInErrorAlert", "LaserIsInErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_1_InletClosed", TagKind.Bool, "Filter_1_InletClosedAlert", "Filter_1_InletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_1_OutletClosed", TagKind.Bool, "Filter_1_OutletClosedAlert", "Filter_1_OutletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_2_InletClosed", TagKind.Bool, "Filter_2_InletClosedAlert", "Filter_2_InletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_2_OutletClosed", TagKind.Bool, "Filter_2_OutletClosedAlert", "Filter_2_OutletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter1Selected", TagKind.Bool, "Filter1SelectedAlert", "Filter1SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter2Selected", TagKind.Bool, "Filter2SelectedAlert", "Filter2SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.CollectorTank_1_Placed", TagKind.Bool, "CollectorTank_1_PlacedAlert", "CollectorTank_1_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.CollectorTank_2_Placed", TagKind.Bool, "CollectorTank_2_PlacedAlert", "CollectorTank_2_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PowerSupply_15VDC_1_ON", TagKind.Bool, "PowerSupply_15VDC_1_ONAlert", "PowerSupply_15VDC_1_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PowerSupply_15VDC_2_ON", TagKind.Bool, "PowerSupply_15VDC_2_ONAlert", "PowerSupply_15VDC_2_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_1_Placed", TagKind.Bool, "Filter_1_PlacedAlert", "Filter_1_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Filter_2_Placed", TagKind.Bool, "Filter_2_PlacedAlert", "Filter_2_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.ControlVoltageIsOn", TagKind.Bool, "ControlVoltageOnStatusAlert", "ControlVoltageOnStatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.CollectorTankfull", TagKind.Bool, "CollectorTankfullAlert", "CollectorTankfullAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.AirOutletFixed", TagKind.Bool, "AirOutletFixedAlert", "AirOutletFixedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.LaserIs_Ready", TagKind.Bool, "LaserIs_ReadyAlert", "LaserIs_ReadyAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.LaserIsInError", TagKind.Bool, "LaserIsInErrorAlert", "LaserEmissionONAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.PC_Monito_Scanner_PS_Fuse", TagKind.Bool, "PC_Monito_Scanner_PS_FuseAlert", "PC_Monito_Scanner_PS_FuseAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.PnematicValves_PS_Fuse", TagKind.Bool, "PnematicValves_PS_FuseAlert", "PnematicValves_PS_FuseAlert", AlertFormat.ToString, 0, 0, true),
            new TagRegistration("IO_Feedback.E_stop_Ch1_SIG", TagKind.Bool, "E_stop_Ch1_SIGAlert", "E_stop_Ch1_SIGAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.E_stop_Ch2_SIG", TagKind.Bool, "E_stop_Ch2_SIGAlert", "E_stop_Ch2_SIGAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Control_Voltage_OFF", TagKind.Bool, "Control_Voltage_OFFAlert", "Control_Voltage_OFFAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.E_DoorLock_Ch1", TagKind.Bool, "E_DoorLock_Ch1Alert", "E_DoorLock_Ch1Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.E_DoorLock_Ch2", TagKind.Bool, "E_DoorLock_Ch2Alert", "E_DoorLock_Ch2Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Door_RFID_Ch1", TagKind.Bool, "Door_RFID_Ch1Alert", "Door_RFID_Ch1Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Door_RFID_Ch2", TagKind.Bool, "Door_RFID_Ch2Alert", "Door_RFID_Ch2Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Laser_RFID_Ch1", TagKind.Bool, "Laser_RFID_Ch1Alert", "Laser_RFID_Ch1Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.Laser_RFID_Ch2", TagKind.Bool, "Laser_RFID_Ch2Alert", "Laser_RFID_Ch2Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.EDM_Control_Voltage_Out_OK", TagKind.Bool, "EDM_Control_Voltage_Out_OKAlert", "EDM_Control_Voltage_Out_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.EDM_DoorLock_Out_OK_Status", TagKind.Bool, "EDM_DoorLock_Out_OK_StatusAlert", "EDM_DoorLock_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.EDM_Oxygen_Out_OK_Status", TagKind.Bool, "EDM_Oxygen_Out_OK_StatusAlert", "EDM_Oxygen_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.EDM_Laser_Out_OK_Status", TagKind.Bool, "EDM_Laser_Out_OK_StatusAlert", "EDM_Laser_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.EDM_Heater_Out_OK_Status", TagKind.Bool, "EDM_Heater_Out_OK_StatusAlert", "EDM_Heater_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_PC_Light", TagKind.Bool, "PLC_SIG_to_PC_LightAlert", "PLC_SIG_to_PC_LightAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_PLC_Ready", TagKind.Bool, "PLC_SIG_to_PLC_ReadyAlert", "PLC_SIG_to_PLC_ReadyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_HeaterON", TagKind.Bool, "PLC_SIG_to_HeaterONAlert", "PLC_SIG_to_HeaterONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_GloveDoorOpen", TagKind.Bool, "PLC_SIG_to_GloveDoorOpenAlert", "PLC_SIG_to_GloveDoorOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_PC_DoorClose", TagKind.Bool, "PLC_SIG_to_PC_DoorCloseAlert", "PLC_SIG_to_PC_DoorCloseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_JobStart", TagKind.Bool, "PLC_SIG_to_JobStartAlert", "PLC_SIG_to_JobStartAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Safe_BlowerON", TagKind.Bool, "PLC_SIG_to_Safe_BlowerONAlert", "PLC_SIG_to_Safe_BlowerONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_ServiceAccessSwitchON", TagKind.Bool, "PLC_SIG_to_ServiceAccessSwitchONAlert", "PLC_SIG_to_ServiceAccessSwitchONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_HighFloodingValveON", TagKind.Bool, "PLC_SIG_to_HighFloodingValveONAlert", "PLC_SIG_to_HighFloodingValveONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_RFS_ValveON", TagKind.Bool, "PLC_SIG_to_RFS_ValveONAlert", "PLC_SIG_to_RFS_ValveONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_LowFloodingValveON", TagKind.Bool, "PLC_SIG_to_LowFloodingValveONAlert", "PLC_SIG_to_LowFloodingValveONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_PCo2ExhaustON", TagKind.Bool, "PLC_SIG_to_PCo2ExhaustONAlert", "PLC_SIG_to_PCo2ExhaustONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_PC_PressureExhaustON", TagKind.Bool, "PLC_SIG_to_PC_PressureExhaustONAlert", "PLC_SIG_to_PC_PressureExhaustONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_ScannerComAirON", TagKind.Bool, "PLC_SIG_to_ScannerComAirONAlert", "PLC_SIG_to_ScannerComAirONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_N2_External_SupplyON", TagKind.Bool, "PLC_SIG_to_N2_External_SupplyONAlert", "PLC_SIG_to_N2_External_SupplyONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_GreenLED_ON", TagKind.Bool, "PLC_SIG_to_GreenLED_ONAlert", "PLC_SIG_to_GreenLED_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_YellowLED_ON", TagKind.Bool, "PLC_SIG_to_YellowLED_ONAlert", "PLC_SIG_to_YellowLED_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_RedLED_ON", TagKind.Bool, "PLC_SIG_to_RedLED_ONAlert", "PLC_SIG_to_RedLED_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Buzzer_ON", TagKind.Bool, "PLC_SIG_to_Buzzer_ONAlert", "PLC_SIG_to_Buzzer_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Single_Filter_Selected", TagKind.Bool, "PLC_SIG_to_Single_Filter_SelectedAlert", "PLC_SIG_to_Single_Filter_SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Dual_Filter_Selected", TagKind.Bool, "PLC_SIG_to_Dual_Filter_SelectedAlert", "PLC_SIG_to_Dual_Filter_SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Filter_1_Inlet_Open", TagKind.Bool, "PLC_SIG_to_Filter_1_Inlet_OpenAlert", "PLC_SIG_to_Filter_1_Inlet_OpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Filter_1_Outlet_Open", TagKind.Bool, "PLC_SIG_to_Filter_1_Outlet_OpenAlert", "PLC_SIG_to_Filter_1_Outlet_OpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Filter_2_Inlet_Open", TagKind.Bool, "PLC_SIG_to_Filter_2_Inlet_OpenAlert", "PLC_SIG_to_Filter_2_Inlet_OpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Filter_2_Outlet_Open", TagKind.Bool, "PLC_SIG_to_Filter_2_Outlet_OpenAlert", "PLC_SIG_to_Filter_2_Outlet_OpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Single_Filter_Select", TagKind.Bool, "PLC_SIG_to_Single_Filter_SelectAlert", "PLC_SIG_to_Single_Filter_SelectAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Control_Voltage_Out_OK", TagKind.Bool, "PLC_SIG_to_Control_Voltage_Out_OKAlert", "PLC_SIG_to_Control_Voltage_Out_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_DoorLock_Out_OK", TagKind.Bool, "PLC_SIG_to_DoorLock_Out_OKAlert", "PLC_SIG_to_DoorLock_Out_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Heater_Out_OK", TagKind.Bool, "PLC_SIG_to_Heater_Out_OKAlert", "PLC_SIG_to_Heater_Out_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Laser_Out_OK", TagKind.Bool, "PLC_SIG_to_Laser_Out_OKAlert", "PLC_SIG_to_Laser_Out_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_Oxygen_Out_OK", TagKind.Bool, "PLC_SIG_to_Oxygen_Out_OKAlert", "PLC_SIG_to_Oxygen_Out_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.PLC_SIG_to_InrtGas_Select", TagKind.Bool, "PLC_SIG_to_InrtGas_SelectAlert", "PLC_SIG_to_InrtGas_SelectAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.EP_DoorClosed", TagKind.Bool, "EP_DoorClosedAlert", "EP_DoorClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IO_Feedback.SafetyIsIN_Run", TagKind.Bool, "SafetyIsIN_RunAlert", "SafetyIsIN_RunAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_ScannerSupply_Ok", TagKind.Bool, "gDi_ScannerSupply_OkAlert", "gDi_ScannerSupply_OkAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_ControlVoltageIsOn", TagKind.Bool, "gDi_ControlVoltageIsOnAlert", "gDi_ControlVoltageIsOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_48vSupply_OK", TagKind.Bool, "gDi_48vSupply_OKAlert", "gDi_48vSupply_OKAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Machine_Reboot", TagKind.Bool, "gDi_Machine_RebootAlert", "gDi_Machine_RebootAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_R_LeftLS", TagKind.Bool, "gDi_R_LeftLSAlert", "gDi_R_LeftLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_R_RightLS", TagKind.Bool, "gDi_R_RightLSAlert", "gDi_R_RightLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_R_LeftBackUp", TagKind.Bool, "gDi_R_LeftBackUpAlert", "gDi_R_LeftBackUpAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_R_RightBackUp", TagKind.Bool, "gDi_R_RightBackUpAlert", "gDi_R_RightBackUpAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Disp_TopLS", TagKind.Bool, "gDi_Disp_TopLSAlert", "gDi_Disp_TopLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Disp_BottomLS", TagKind.Bool, "gDi_Disp_BottomLSAlert", "gDi_Disp_BottomLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Disp_BottomBackupLS", TagKind.Bool, "gDi_Disp_BottomBackupLSAlert", "gDi_Disp_BottomBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Disp_TopBackupLS", TagKind.Bool, "gDi_Disp_TopBackupLSAlert", "gDi_Disp_TopBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Z_TopLS", TagKind.Bool, "gDi_Z_TopLSAlert", "gDi_Z_TopLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Z_BottomLS", TagKind.Bool, "gDi_Z_BottomLSAlert", "gDi_Z_BottomLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Z_BottomBackupLS", TagKind.Bool, "gDi_Z_BottomBackupLSAlert", "gDi_Z_BottomBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Z_TopBackupLS", TagKind.Bool, "gDi_Z_TopBackupLSAlert", "gDi_Z_TopBackupLSAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_1_InletOpen", TagKind.Bool, "gDi_Filter_1_InletOpenAlert", "gDi_Filter_1_InletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_1_OutletOpen", TagKind.Bool, "gDi_Filter_1_OutletOpenAlert", "gDi_Filter_1_OutletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_2_InletOpen", TagKind.Bool, "gDi_Filter_2_InletOpenAlert", "gDi_Filter_2_InletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_2_OutletOpen", TagKind.Bool, "gDi_Filter_2_OutletOpenAlert", "gDi_Filter_2_OutletOpenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter1Selected", TagKind.Bool, "gDi_Filter1SelectedAlert", "gDi_Filter1SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_CollectorTankfull", TagKind.Bool, "gDi_CollectorTankfullAlert", "gDi_CollectorTankfullAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_AirOutletFixed", TagKind.Bool, "gDi_AirOutletFixedAlert", "gDi_AirOutletFixedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_FiltrationSupply_ok", TagKind.Bool, "gDi_FiltrationSupply_okAlert", "gDi_FiltrationSupply_okAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_LaserSupply_ok", TagKind.Bool, "gDi_LaserSupply_okAlert", "gDi_LaserSupply_okAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_LaserPSReady", TagKind.Bool, "gDi_LaserPSReadyAlert", "gDi_LaserPSReadyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_LaserEmissionON", TagKind.Bool, "gDi_LaserEmissionONAlert", "gDi_LaserEmissionONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_LaserIsInError", TagKind.Bool, "gDi_LaserIsInErrorAlert", "gDi_LaserIsInErrorAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_PC_Monitor_PS_Fuse", TagKind.Bool, "gDi_PC_Monitor_PS_FuseAlert", "gDi_PC_Monitor_PS_FuseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_PneumaticValves_PS_Fuse", TagKind.Bool, "gDi_PneumaticValves_PS_FuseAlert", "gDi_PneumaticValves_PS_FuseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Sensors_PS_Fuse", TagKind.Bool, "gDi_Sensors_PS_FuseAlert", "gDi_Sensors_PS_FuseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_ChillerSupply_ok", TagKind.Bool, "gDi_ChillerSupply_okAlert", "gDi_ChillerSupply_okAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_1_InletClosed", TagKind.Bool, "gDi_Filter_1_InletClosedAlert", "gDi_Filter_1_InletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_1_OutletClosed", TagKind.Bool, "gDi_Filter_1_OutletClosedAlert", "gDi_Filter_1_OutletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_2_InletClosed", TagKind.Bool, "gDi_Filter_2_InletClosedAlert", "gDi_Filter_2_InletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_2_OutletClosed", TagKind.Bool, "gDi_Filter_2_OutletClosedAlert", "gDi_Filter_2_OutletClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Dual_Filter_Selected", TagKind.Bool, "gDi_Dual_Filter_SelectedAlert", "gDi_Dual_Filter_SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Collector_Tank_1_Placed", TagKind.Bool, "gDi_Collector_Tank_1_PlacedAlert", "gDi_Collector_Tank_1_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Collector_Tank_2_Placed", TagKind.Bool, "gDi_Collector_Tank_2_PlacedAlert", "gDi_Collector_Tank_2_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_15VDC_PowerSupply_1_ON", TagKind.Bool, "gDi_15VDC_PowerSupply_1_ONAlert", "gDi_15VDC_PowerSupply_1_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_15VDC_PowerSupply_2_ON", TagKind.Bool, "gDi_15VDC_PowerSupply_2_ONAlert", "gDi_15VDC_PowerSupply_2_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_1_Placed", TagKind.Bool, "gDi_Filter_1_PlacedAlert", "gDi_Filter_1_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_Filter_2_Placed", TagKind.Bool, "gDi_Filter_2_PlacedAlert", "gDi_Filter_2_PlacedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDi_EP_DoorClosed", TagKind.Bool, "gDi_EP_DoorClosedAlert", "gDi_EP_DoorClosedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_IlluminationOn", TagKind.Bool, "gDo_IlluminationOnAlert", "gDo_IlluminationOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_PLC_Ready", TagKind.Bool, "gDo_PLC_ReadyAlert", "gDo_PLC_ReadyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Laser_in_Ready", TagKind.Bool, "gDo_Laser_in_ReadyAlert", "gDo_Laser_in_ReadyAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_HeaterOn", TagKind.Bool, "gDo_HeaterOnAlert", "gDo_HeaterOnAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_ProgramResetted", TagKind.Bool, "gDo_ProgramResettedAlert", "gDo_ProgramResettedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_PCDoor_Close", TagKind.Bool, "gDo_PCDoor_CloseAlert", "gDo_PCDoor_CloseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_GloveDoor_Close", TagKind.Bool, "gDo_GloveDoor_CloseAlert", "gDo_GloveDoor_CloseAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_JobStart", TagKind.Bool, "gDo_JobStartAlert", "gDo_JobStartAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Safe_Blower_ON", TagKind.Bool, "gDo_Safe_Blower_ONAlert", "gDo_Safe_Blower_ONAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_ServiceAxisSwitch", TagKind.Bool, "gDo_ServiceAxisSwitchAlert", "gDo_ServiceAxisSwitchAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_PCfloodingValve1HP", TagKind.Bool, "gDo_PCfloodingValve1HPAlert", "gDo_PCfloodingValve1HPAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_RFSFlooding", TagKind.Bool, "gDo_RFSFloodingAlert", "gDo_RFSFloodingAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_PCfloodingValve1LP", TagKind.Bool, "gDo_PCfloodingValve1LPAlert", "gDo_PCfloodingValve1LPAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_InertGasSelection", TagKind.Bool, "gDo_InertGasSelectionAlert", "gDo_InertGasSelectionAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_PCpressureExhaust", TagKind.Bool, "gDo_PCpressureExhaustAlert", "gDo_PCpressureExhaustAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_ScannerCompressedAir", TagKind.Bool, "gDo_ScannerCompressedAirAlert", "gDo_ScannerCompressedAirAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_InertGasFlooding", TagKind.Bool, "gDo_InertGasFloodingAlert", "gDo_InertGasFloodingAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_LaserErrorReset", TagKind.Bool, "gDo_LaserErrorResetAlert", "gDo_LaserErrorResetAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_LED_Green", TagKind.Bool, "gDo_LED_GreenAlert", "gDo_LED_GreenAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_LED_Yellow", TagKind.Bool, "gDo_LED_YellowAlert", "gDo_LED_YellowAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_LED_Red", TagKind.Bool, "gDo_LED_RedAlert", "gDo_LED_RedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_TL_Buzzer", TagKind.Bool, "gDo_TL_BuzzerAlert", "gDo_TL_BuzzerAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Single_Filter_Selected", TagKind.Bool, "gDo_Single_Filter_SelectedAlert", "gDo_Single_Filter_SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Dual_Filter_Selected", TagKind.Bool, "gDo_Dual_Filter_SelectedAlert", "gDo_Dual_Filter_SelectedAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Filter_1_Inlet_Valve", TagKind.Bool, "gDo_Filter_1_Inlet_ValveAlert", "gDo_Filter_1_Inlet_ValveAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Filter_1_Outlet_Valve", TagKind.Bool, "gDo_Filter_1_Outlet_ValveAlert", "gDo_Filter_1_Outlet_ValveAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Filter_2_Inlet_Valve", TagKind.Bool, "gDo_Filter_2_Inlet_ValveAlert", "gDo_Filter_2_Inlet_ValveAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Filter_2_Outlet_Valve", TagKind.Bool, "gDo_Filter_2_Outlet_ValveAlert", "gDo_Filter_2_Outlet_ValveAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("IOs.gDo_Single_Filter_Selection_Valve", TagKind.Bool, "gDo_Single_Filter_Selection_ValveAlert", "gDo_Single_Filter_Selection_ValveAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_E_stop_Ch2_Status", TagKind.Bool, "sDi_E_stop_Ch2_StatusAlert", "sDi_E_stop_Ch2_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Control_Voltage_ON_Status", TagKind.Bool, "sDi_Control_Voltage_ON_StatusAlert", "sDi_Control_Voltage_ON_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Control_Voltage_OFF_Status", TagKind.Bool, "sDi_Control_Voltage_OFF_StatusAlert", "sDi_Control_Voltage_OFF_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_bE_Reset_Status", TagKind.Bool, "sDi_bE_Reset_StatusAlert", "sDi_bE_Reset_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_M_DoorLock_Ch2_Status", TagKind.Bool, "sDi_M_DoorLock_Ch2_StatusAlert", "sDi_M_DoorLock_Ch2_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Door_RFID_Ch1_Status", TagKind.Bool, "sDi_Door_RFID_Ch1_StatusAlert", "sDi_Door_RFID_Ch1_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Door_RFID_Ch2_Status", TagKind.Bool, "sDi_Door_RFID_Ch2_StatusAlert", "sDi_Door_RFID_Ch2_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Laser_RFID_ch1_Status", TagKind.Bool, "sDi_Laser_RFID_ch1_StatusAlert", "sDi_Laser_RFID_ch1_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Laser_RFID_ch2_Status", TagKind.Bool, "sDi_Laser_RFID_ch2_StatusAlert", "sDi_Laser_RFID_ch2_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_Heart_Thermo_Safety_Switch_Status", TagKind.Bool, "sDi_Heart_Thermo_Safety_Switch_StatusAlert", "sDi_Heart_Thermo_Safety_Switch_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.EL3022_Oxygen_Sensor_1", TagKind.Real, "EL3022_Oxygen_Sensor_1Alert", "EL3022_Oxygen_Sensor_1Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.EL3022_Oxygen_Sensor_2", TagKind.Real, "EL3022_Oxygen_Sensor_2Alert", "EL3022_Oxygen_Sensor_2Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.EL3312_Heater_Thermocouple_1", TagKind.Real, "EL3312_Heater_Thermocouple_1Alert", "EL3312_Heater_Thermocouple_1Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.EL3312_Heater_Thermocouple_2", TagKind.Real, "EL3312_Heater_Thermocouple_2Alert", "EL3312_Heater_Thermocouple_2Alert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_EDM_Control_Voltage_Out_OK_Status", TagKind.Bool, "sDi_EDM_Control_Voltage_Out_OK_StatusAlert", "sDi_EDM_Control_Voltage_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_EDM_DoorLock_Out_OK_Status", TagKind.Bool, "sDi_EDM_DoorLock_Out_OK_StatusAlert", "sDi_EDM_DoorLock_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_EDM_Oxygen_Out_OK_Status", TagKind.Bool, "sDi_EDM_Oxygen_Out_OK_StatusAlert", "sDi_EDM_Oxygen_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_EDM_Laser_Out_OK_Status", TagKind.Bool, "sDi_EDM_Laser_Out_OK_StatusAlert", "sDi_EDM_Laser_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDi_EDM_Heater_Out_OK_Status", TagKind.Bool, "sDi_EDM_Heater_Out_OK_StatusAlert", "sDi_EDM_Heater_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDo_Control_Voltage_Out_OK_Status", TagKind.Bool, "sDo_Control_Voltage_Out_OK_StatusAlert", "sDo_Control_Voltage_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDo_DoorLock_Out_OK_Status", TagKind.Bool, "sDo_DoorLock_Out_OK_StatusAlert", "sDo_DoorLock_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDo_Heater_Out_OK_Status", TagKind.Bool, "sDo_Heater_Out_OK_StatusAlert", "sDo_Heater_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDo_Laser_Out_OK_Status", TagKind.Bool, "sDo_Laser_Out_OK_StatusAlert", "sDo_Laser_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("SafetyVariables.sDo_Oxygen_Out_OK_Status", TagKind.Bool, "sDo_Oxygen_Out_OK_StatusAlert", "sDo_Oxygen_Out_OK_StatusAlert", AlertFormat.ToString, 0, 0, false),
            new TagRegistration("Error_Code_Variables.Error[1]", TagKind.String, "Error1Alert", "Error1Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[2]", TagKind.String, "Error2Alert", "Error2Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[3]", TagKind.String, "Error3Alert", "Error3Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[4]", TagKind.String, "Error4Alert", "Error4Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[5]", TagKind.String, "Error5Alert", "Error5Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[6]", TagKind.String, "Error6Alert", "Error6Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[7]", TagKind.String, "Error7Alert", "Error7Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[8]", TagKind.String, "Error8Alert", "Error8Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[9]", TagKind.String, "Error9Alert", "Error9Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[10]", TagKind.String, "Error10Alert", "Error10Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[11]", TagKind.String, "Error11Alert", "Error11Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[12]", TagKind.String, "Error12Alert", "Error12Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[13]", TagKind.String, "Error13Alert", "Error13Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[14]", TagKind.String, "Error14Alert", "Error14Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[15]", TagKind.String, "Error15Alert", "Error15Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[16]", TagKind.String, "Error16Alert", "Error16Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[17]", TagKind.String, "Error17Alert", "Error17Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[18]", TagKind.String, "Error18Alert", "Error18Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[19]", TagKind.String, "Error19Alert", "Error19Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[20]", TagKind.String, "Error20Alert", "Error20Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[21]", TagKind.String, "Error21Alert", "Error21Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[22]", TagKind.String, "Error22Alert", "Error22Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[23]", TagKind.String, "Error23Alert", "Error23Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[24]", TagKind.String, "Error24Alert", "Error24Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[25]", TagKind.String, "Error25Alert", "Error25Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[26]", TagKind.String, "Error26Alert", "Error26Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[27]", TagKind.String, "Error27Alert", "Error27Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[28]", TagKind.String, "Error28Alert", "Error28Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[29]", TagKind.String, "Error29Alert", "Error29Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[30]", TagKind.String, "Error30Alert", "Error30Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[31]", TagKind.String, "Error31Alert", "Error31Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[32]", TagKind.String, "Error32Alert", "Error32Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[33]", TagKind.String, "Error33Alert", "Error33Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[34]", TagKind.String, "Error34Alert", "Error34Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[35]", TagKind.String, "Error35Alert", "Error35Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[36]", TagKind.String, "Error36Alert", "Error36Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[37]", TagKind.String, "Error37Alert", "Error37Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[38]", TagKind.String, "Error38Alert", "Error38Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[39]", TagKind.String, "Error39Alert", "Error39Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[40]", TagKind.String, "Error40Alert", "Error40Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[41]", TagKind.String, "Error41Alert", "Error41Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[42]", TagKind.String, "Error42Alert", "Error42Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[43]", TagKind.String, "Error43Alert", "Error43Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[44]", TagKind.String, "Error44Alert", "Error44Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[45]", TagKind.String, "Error45Alert", "Error45Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[46]", TagKind.String, "Error46Alert", "Error46Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[47]", TagKind.String, "Error47Alert", "Error47Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[48]", TagKind.String, "Error48Alert", "Error48Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[49]", TagKind.String, "Error49Alert", "Error49Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[50]", TagKind.String, "Error50Alert", "Error50Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[51]", TagKind.String, "Error51Alert", "Error51Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[52]", TagKind.String, "Error52Alert", "Error52Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[53]", TagKind.String, "Error53Alert", "Error53Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[54]", TagKind.String, "Error54Alert", "Error54Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[55]", TagKind.String, "Error55Alert", "Error55Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[56]", TagKind.String, "Error56Alert", "Error56Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[57]", TagKind.String, "Error57Alert", "Error57Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[58]", TagKind.String, "Error58Alert", "Error58Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[59]", TagKind.String, "Error59Alert", "Error59Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[60]", TagKind.String, "Error60Alert", "Error60Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[61]", TagKind.String, "Error61Alert", "Error61Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[62]", TagKind.String, "Error62Alert", "Error62Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[63]", TagKind.String, "Error63Alert", "Error63Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[64]", TagKind.String, "Error64Alert", "Error64Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[65]", TagKind.String, "Error65Alert", "Error65Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[66]", TagKind.String, "Error66Alert", "Error66Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[67]", TagKind.String, "Error67Alert", "Error67Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[68]", TagKind.String, "Error68Alert", "Error68Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[69]", TagKind.String, "Error69Alert", "Error69Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[70]", TagKind.String, "Error70Alert", "Error70Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[71]", TagKind.String, "Error71Alert", "Error71Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[72]", TagKind.String, "Error72Alert", "Error72Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[73]", TagKind.String, "Error73Alert", "Error73Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[74]", TagKind.String, "Error74Alert", "Error74Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[75]", TagKind.String, "Error75Alert", "Error75Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[76]", TagKind.String, "Error76Alert", "Error76Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[77]", TagKind.String, "Error77Alert", "Error77Alert", AlertFormat.TrimNull, 0, 5, true),
            new TagRegistration("Error_Code_Variables.Error[78]", TagKind.String, "Error78Alert", "Error78Alert", AlertFormat.TrimNull, 0, 5, true),
            new TagRegistration("Error_Code_Variables.Error[79]", TagKind.String, "Error79Alert", "Error79Alert", AlertFormat.TrimNull, 0, 5, true),
            new TagRegistration("Error_Code_Variables.Error[80]", TagKind.String, "Error80Alert", "Error80Alert", AlertFormat.TrimNull, 0, 5, true),
            new TagRegistration("Error_Code_Variables.Error[81]", TagKind.String, "Error81Alert", "Error81Alert", AlertFormat.TrimNull, 0, 5, true),
            new TagRegistration("Error_Code_Variables.Error[82]", TagKind.String, "Error82Alert", "Error82Alert", AlertFormat.TrimNull, 0, 5, true),
            new TagRegistration("Error_Code_Variables.Error[83]", TagKind.String, "Error83Alert", "Error83Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[84]", TagKind.String, "Error84Alert", "Error84Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[85]", TagKind.String, "Error85Alert", "Error85Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[86]", TagKind.String, "Error86Alert", "Error86Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[87]", TagKind.String, "Error87Alert", "Error87Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[88]", TagKind.String, "Error88Alert", "Error88Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Error[89]", TagKind.String, "Error89Alert", "Error89Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[1]", TagKind.String, "Warning1Alert", "Warning1Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[2]", TagKind.String, "Warning2Alert", "Warning2Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[3]", TagKind.String, "Warning3Alert", "Warning3Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[4]", TagKind.String, "Warning4Alert", "Warning4Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[5]", TagKind.String, "Warning5Alert", "Warning5Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[6]", TagKind.String, "Warning6Alert", "Warning6Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[7]", TagKind.String, "Warning7Alert", "Warning7Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[8]", TagKind.String, "Warning8Alert", "Warning8Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[9]", TagKind.String, "Warning9Alert", "Warning9Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[10]", TagKind.String, "Warning10Alert", "Warning10Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[11]", TagKind.String, "Warning11Alert", "Warning11Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[12]", TagKind.String, "Warning12Alert", "Warning12Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[13]", TagKind.String, "Warning13Alert", "Warning13Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[14]", TagKind.String, "Warning14Alert", "Warning14Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[15]", TagKind.String, "Warning15Alert", "Warning15Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[16]", TagKind.String, "Warning16Alert", "Warning16Alert", AlertFormat.TrimNull, 0, 5, false),
            new TagRegistration("Error_Code_Variables.Warning[17]", TagKind.String, "Warning17Alert", "Warning17Alert", AlertFormat.TrimNull, 0, 5, false),
        };

        private readonly Dictionary<string, Tag<BoolPlcMapper, bool>> _boolTags = new Dictionary<string, Tag<BoolPlcMapper, bool>>(StringComparer.Ordinal);
        private readonly Dictionary<string, Tag<RealPlcMapper, float>> _realTags = new Dictionary<string, Tag<RealPlcMapper, float>>(StringComparer.Ordinal);
        private readonly Dictionary<string, Tag<DintPlcMapper, int>> _dintTags = new Dictionary<string, Tag<DintPlcMapper, int>>(StringComparer.Ordinal);
        private readonly Dictionary<string, Tag<ShortPlcMapper, short>> _shortTags = new Dictionary<string, Tag<ShortPlcMapper, short>>(StringComparer.Ordinal);
        private readonly Dictionary<string, Tag> _stringTags = new Dictionary<string, Tag>(StringComparer.Ordinal);
        private readonly Dictionary<string, Action<object>> _dispatchTable = new Dictionary<string, Action<object>>(StringComparer.Ordinal);
        private readonly Dictionary<string, PropertyInfo> _alertProperties;
        private readonly Dictionary<string, FieldInfo> _eventFields;
        private readonly Dictionary<string, bool> _lastBool = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly Dictionary<string, float> _lastReal = new Dictionary<string, float>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _lastDint = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, short> _lastShort = new Dictionary<string, short>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _lastString = new Dictionary<string, string>(StringComparer.Ordinal);
        private CancellationTokenSource _pollingCancellation;
        private Task _pollingTask;
        private OmronConnectionSettings _settings = new OmronConnectionSettings();

        public OmronAutomationClass()
        {
            _alertProperties = typeof(AlertEventArgs).GetProperties(BindingFlags.Instance | BindingFlags.Public).ToDictionary(property => property.Name, StringComparer.Ordinal);
            _eventFields = typeof(OmronAutomationClass).GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Where(field => typeof(MulticastDelegate).IsAssignableFrom(field.FieldType)).ToDictionary(field => field.Name, StringComparer.Ordinal);
            BuildDispatchTable();
        }

        public bool IsConnected { get; private set; }

        public OmronConnectionSettings ConnectionSettings
        {
            get { return _settings; }
            set { _settings = value ?? new OmronConnectionSettings(); }
        }

        // These event names and the nested delegate type must stay identical to the Beckhoff class so
        // existing Viewmodel subscriptions can switch driver implementations without editing handler code.
        public event SF1AutomationClass.AlertEventHandler PC_PressureAlert;
        public event SF1AutomationClass.AlertEventHandler Inertgas_PressureAlert;
        public event SF1AutomationClass.AlertEventHandler PC_Oxygen_LevelAlert;
        public event SF1AutomationClass.AlertEventHandler Filt_O2_LevelAlert;
        public event SF1AutomationClass.AlertEventHandler Thermocouple_ReadingAlert;
        public event SF1AutomationClass.AlertEventHandler Thermocouple_Reading_2Alert;
        public event SF1AutomationClass.AlertEventHandler Compressor_Pressure_LevelAlert;
        public event SF1AutomationClass.AlertEventHandler ScannerTemperatureAlert;
        public event SF1AutomationClass.AlertEventHandler Blower_PressureAlert;
        public event SF1AutomationClass.AlertEventHandler Blower_AirflowAlert;
        public event SF1AutomationClass.AlertEventHandler DiffPressure_F1Alert;
        public event SF1AutomationClass.AlertEventHandler DiffPressure_F2Alert;
        public event SF1AutomationClass.AlertEventHandler PC_TemperatureAlert;
        public event SF1AutomationClass.AlertEventHandler Inertgas_AirflowAlert;
        public event SF1AutomationClass.AlertEventHandler Axes_PoweredAlert;
        public event SF1AutomationClass.AlertEventHandler Recoater_Homing_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler RecoaterRight_Homing_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler Z_Homing_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler Z_BottomHomedAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_HomedAlert;
        public event SF1AutomationClass.AlertEventHandler Reset_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler AxisInErrorAlert;
        public event SF1AutomationClass.AlertEventHandler ZenableErrorAlert;
        public event SF1AutomationClass.AlertEventHandler RecoenableErrorAlert;
        public event SF1AutomationClass.AlertEventHandler DispenableErrorAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_BottomHomedAlert;
        public event SF1AutomationClass.AlertEventHandler Error_Ack_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler Error_Reset_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler Z_ReadPositionAlert;
        public event SF1AutomationClass.AlertEventHandler R_ReadPositionAlert;
        public event SF1AutomationClass.AlertEventHandler D_ReadPositionAlert;
        public event SF1AutomationClass.AlertEventHandler Z_ReadTorqueAlert;
        public event SF1AutomationClass.AlertEventHandler R_ReadTorqueAlert;
        public event SF1AutomationClass.AlertEventHandler D_ReadTorqueAlert;
        public event SF1AutomationClass.AlertEventHandler Z_Motor_TemperatureAlert;
        public event SF1AutomationClass.AlertEventHandler R_Motor_TemperatureAlert;
        public event SF1AutomationClass.AlertEventHandler D_Motor_TemperatureAlert;
        public event SF1AutomationClass.AlertEventHandler ZaxisErrIDAlert;
        public event SF1AutomationClass.AlertEventHandler DispaxisErrIDAlert;
        public event SF1AutomationClass.AlertEventHandler RecoaxisErrIDAlert;
        public event SF1AutomationClass.AlertEventHandler Z_BB_TriggeredAlert;
        public event SF1AutomationClass.AlertEventHandler D_BB_TriggeredAlert;
        public event SF1AutomationClass.AlertEventHandler R_RH_TriggeredAlert;
        public event SF1AutomationClass.AlertEventHandler Z_TB_TriggeredAlert;
        public event SF1AutomationClass.AlertEventHandler D_TB_TriggeredAlert;
        public event SF1AutomationClass.AlertEventHandler R_LH_TriggeredAlert;
        public event SF1AutomationClass.AlertEventHandler ControlVoltageOnStatusAlert;
        public event SF1AutomationClass.AlertEventHandler Z_NcAxisErrorAlert;
        public event SF1AutomationClass.AlertEventHandler R_NcAxisErrorAlert;
        public event SF1AutomationClass.AlertEventHandler D_NcAxisErrorAlert;
        public event SF1AutomationClass.AlertEventHandler Z_AxisStatusAlert;
        public event SF1AutomationClass.AlertEventHandler D_AxisStatusAlert;
        public event SF1AutomationClass.AlertEventHandler R_AxisStatusAlert;
        public event SF1AutomationClass.AlertEventHandler All_Error_OKAlert;
        public event SF1AutomationClass.AlertEventHandler All_Filtration_Valvs_OKAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_CloggedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_CloggedAlert;
        public event SF1AutomationClass.AlertEventHandler PowderEmptyAlert;
        public event SF1AutomationClass.AlertEventHandler RFS_Flooding_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PC_FloodingHP_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PC_FloodingLP_ONAlert;
        public event SF1AutomationClass.AlertEventHandler ScannerAirSupply_ONAlert;
        public event SF1AutomationClass.AlertEventHandler ScannerCoolingFan_ONAlert;
        public event SF1AutomationClass.AlertEventHandler InflatableSeal_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PC_O2Exhaust_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PC_PressureExhaust_ONAlert;
        public event SF1AutomationClass.AlertEventHandler O2_Below_2Alert;
        public event SF1AutomationClass.AlertEventHandler Z_In_ReadyModeAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_In_ReadyModeAlert;
        public event SF1AutomationClass.AlertEventHandler Reco_In_ReadyModeAlert;
        public event SF1AutomationClass.AlertEventHandler Pc_DepressurizedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_Clogging_Alert_Alert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_Clogging_Alert_Alert;
        public event SF1AutomationClass.AlertEventHandler PC_Glove_DoorClosedAlert;
        public event SF1AutomationClass.AlertEventHandler PC_Main_Door_ClosedAlert;
        public event SF1AutomationClass.AlertEventHandler start_sintering_Alert;
        public event SF1AutomationClass.AlertEventHandler Inert_gas_selection_not_done_Alert;
        public event SF1AutomationClass.AlertEventHandler filter_selection_not_done_Alert;
        public event SF1AutomationClass.AlertEventHandler ZaxisHomeAlert;
        public event SF1AutomationClass.AlertEventHandler Z_JogPosAlert;
        public event SF1AutomationClass.AlertEventHandler Z_JogNegAlert;
        public event SF1AutomationClass.AlertEventHandler Z_PJogbyPosAlert;
        public event SF1AutomationClass.AlertEventHandler Z_NJogbyPosAlert;
        public event SF1AutomationClass.AlertEventHandler StopAxisAlert;
        public event SF1AutomationClass.AlertEventHandler Z_HaltAlert;
        public event SF1AutomationClass.AlertEventHandler Z_StopAlert;
        public event SF1AutomationClass.AlertEventHandler DispHomeAlert;
        public event SF1AutomationClass.AlertEventHandler DispJogPosAlert;
        public event SF1AutomationClass.AlertEventHandler DispJogNegAlert;
        public event SF1AutomationClass.AlertEventHandler DispPJog_by_PosAlert;
        public event SF1AutomationClass.AlertEventHandler DispNJog_by_PosAlert;
        public event SF1AutomationClass.AlertEventHandler StopAxisDispAlert;
        public event SF1AutomationClass.AlertEventHandler DispHaltAlert;
        public event SF1AutomationClass.AlertEventHandler DispStopAlert;
        public event SF1AutomationClass.AlertEventHandler RecoLeftHomeAlert;
        public event SF1AutomationClass.AlertEventHandler RecoRightHomeAlert;
        public event SF1AutomationClass.AlertEventHandler RecoJogPosAlert;
        public event SF1AutomationClass.AlertEventHandler RecoJogNegAlert;
        public event SF1AutomationClass.AlertEventHandler RecoPJog_by_PosAlert;
        public event SF1AutomationClass.AlertEventHandler RecoNJog_by_PosAlert;
        public event SF1AutomationClass.AlertEventHandler StopAxisRecoAlert;
        public event SF1AutomationClass.AlertEventHandler RecoHaltAlert;
        public event SF1AutomationClass.AlertEventHandler PCIlluminationAlert;
        public event SF1AutomationClass.AlertEventHandler PC_CoolingFanAlert;
        public event SF1AutomationClass.AlertEventHandler ControlVoltageOnAlert;
        public event SF1AutomationClass.AlertEventHandler HeaterOnAlert;
        public event SF1AutomationClass.AlertEventHandler AxisReleaseAlert;
        public event SF1AutomationClass.AlertEventHandler ServAxisReleaseAlert;
        public event SF1AutomationClass.AlertEventHandler ArgonBottleOnAlert;
        public event SF1AutomationClass.AlertEventHandler InertGasFloodAlert;
        public event SF1AutomationClass.AlertEventHandler SievingUnit_InertGasFloodAlert;
        public event SF1AutomationClass.AlertEventHandler Platform_LevelingAlert;
        public event SF1AutomationClass.AlertEventHandler RFS_FloodingAlert;
        public event SF1AutomationClass.AlertEventHandler All_Flooding_OnAlert;
        public event SF1AutomationClass.AlertEventHandler ServAll_Flooding_OFFAlert;
        public event SF1AutomationClass.AlertEventHandler AckAxisErrorAlert;
        public event SF1AutomationClass.AlertEventHandler DoorLockAlert;
        public event SF1AutomationClass.AlertEventHandler StartPrintAlert;
        public event SF1AutomationClass.AlertEventHandler StopPrintAlert;
        public event SF1AutomationClass.AlertEventHandler Reset_AllAlert;
        public event SF1AutomationClass.AlertEventHandler Pause_PrintAlert;
        public event SF1AutomationClass.AlertEventHandler Resume_PrintAlert;
        public event SF1AutomationClass.AlertEventHandler Hard_StopAlert;
        public event SF1AutomationClass.AlertEventHandler CancelStartAlert;
        public event SF1AutomationClass.AlertEventHandler Z_BB_To_BHAlert;
        public event SF1AutomationClass.AlertEventHandler Z_TB_To_THAlert;
        public event SF1AutomationClass.AlertEventHandler Bypass_OxySafetyAlert;
        public event SF1AutomationClass.AlertEventHandler Drive_ResetAlert;
        public event SF1AutomationClass.AlertEventHandler ManualLaserOnAlert;
        public event SF1AutomationClass.AlertEventHandler BlowerOnAlert;
        public event SF1AutomationClass.AlertEventHandler HomeAllAlert;
        public event SF1AutomationClass.AlertEventHandler GloveDoorLockAlert;
        public event SF1AutomationClass.AlertEventHandler R_RB_To_RHAlert;
        public event SF1AutomationClass.AlertEventHandler R_LB_To_LHAlert;
        public event SF1AutomationClass.AlertEventHandler D_BB_To_BHAlert;
        public event SF1AutomationClass.AlertEventHandler D_TB_To_THAlert;
        public event SF1AutomationClass.AlertEventHandler PCflooding_At_HPAlert;
        public event SF1AutomationClass.AlertEventHandler PCflooding_At_LPAlert;
        public event SF1AutomationClass.AlertEventHandler ScannerAirSupplayAlert;
        public event SF1AutomationClass.AlertEventHandler PC_O2_exhaustONAlert;
        public event SF1AutomationClass.AlertEventHandler PC_Pressure_exhaustONAlert;
        public event SF1AutomationClass.AlertEventHandler InflatableSealAirONAlert;
        public event SF1AutomationClass.AlertEventHandler JobPreparationAlert;
        public event SF1AutomationClass.AlertEventHandler OxLt2Alert;
        public event SF1AutomationClass.AlertEventHandler OxLt5Alert;
        public event SF1AutomationClass.AlertEventHandler OxLt17Alert;
        public event SF1AutomationClass.AlertEventHandler OxLt19Alert;
        public event SF1AutomationClass.AlertEventHandler Heater_ON_AfterBuildAlert;
        public event SF1AutomationClass.AlertEventHandler Blower_ON_AfterBuildAlert;
        public event SF1AutomationClass.AlertEventHandler Auto_Blower_ControlAlert;
        public event SF1AutomationClass.AlertEventHandler Flooding_ON_AfterBuildAlert;
        public event SF1AutomationClass.AlertEventHandler ADS_Build_TopLimAlert;
        public event SF1AutomationClass.AlertEventHandler ADS_Build_BottomLimAlert;
        public event SF1AutomationClass.AlertEventHandler ADS_Dispenser_TopLimAlert;
        public event SF1AutomationClass.AlertEventHandler ADS_Dispenser_BottomLimAlert;
        public event SF1AutomationClass.AlertEventHandler ADS_Recoater_LeftLimAlert;
        public event SF1AutomationClass.AlertEventHandler ADS_Recoater_RightLimAlert;
        public event SF1AutomationClass.AlertEventHandler PC_De_DepressurizeAlert;
        public event SF1AutomationClass.AlertEventHandler PowderCleaningAlert;
        public event SF1AutomationClass.AlertEventHandler SingleFilterAlertAlert;
        public event SF1AutomationClass.AlertEventHandler Dual_Filter_Selection;
        public event SF1AutomationClass.AlertEventHandler N2GasSelectedAlert;
        public event SF1AutomationClass.AlertEventHandler ArgonGasSelectedAlert;
        public event SF1AutomationClass.AlertEventHandler ActiveConfigurationAlert;
        public event SF1AutomationClass.AlertEventHandler ZaxVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler DispVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler RecoVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler ZaxJogPosparamAlert;
        public event SF1AutomationClass.AlertEventHandler DispJogPosparamAlert;
        public event SF1AutomationClass.AlertEventHandler RecoJogPosparamAlert;
        public event SF1AutomationClass.AlertEventHandler Heater_TempAlert;
        public event SF1AutomationClass.AlertEventHandler PCpressureValueAlert;
        public event SF1AutomationClass.AlertEventHandler PCoxyThresholdValueAlert;
        public event SF1AutomationClass.AlertEventHandler TimeDelayAlert;
        public event SF1AutomationClass.AlertEventHandler BlowerSpeedAlert;
        public event SF1AutomationClass.AlertEventHandler SetOxygenAlert;
        public event SF1AutomationClass.AlertEventHandler Z_TorqueLimitAlert;
        public event SF1AutomationClass.AlertEventHandler R_TorqueLimitAlert;
        public event SF1AutomationClass.AlertEventHandler D_TorqueLimitAlert;
        public event SF1AutomationClass.AlertEventHandler PC_DoorThresholdValueAlert;
        public event SF1AutomationClass.AlertEventHandler Ads_Build_TopLimPosAlert;
        public event SF1AutomationClass.AlertEventHandler Ads_Build_BottomLimPosAlert;
        public event SF1AutomationClass.AlertEventHandler Ads_Dispenser_TopLimPosAlert;
        public event SF1AutomationClass.AlertEventHandler Ads_Dispenser_BottomLimPosAlert;
        public event SF1AutomationClass.AlertEventHandler Ads_Recoater_LeftLimPosAlert;
        public event SF1AutomationClass.AlertEventHandler Ads_Recoater_RightLimPosAlert;
        public event SF1AutomationClass.AlertEventHandler SetPowderEmptyWarningAlert;
        public event SF1AutomationClass.AlertEventHandler Z_BL_CompensationAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_BL_CompensationAlert;
        public event SF1AutomationClass.AlertEventHandler Reco_BL_CompensationAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_Clogging_PressureAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_Clogged_PressureAlert;
        public event SF1AutomationClass.AlertEventHandler Safe_DoorOpen_tempAlert;
        public event SF1AutomationClass.AlertEventHandler Safe_DoorOpen_OxyAlert;
        public event SF1AutomationClass.AlertEventHandler PC_Temp_ThresholdValueAlert;
        public event SF1AutomationClass.AlertEventHandler BlowerONlimitAlert;
        public event SF1AutomationClass.AlertEventHandler BlowerOFFlimitAlert;
        public event SF1AutomationClass.AlertEventHandler MaxVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler MinVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler RecoMaxVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler RecoSafeVelocityAlert;
        public event SF1AutomationClass.AlertEventHandler Z_axisDevAlert;
        public event SF1AutomationClass.AlertEventHandler D_axisDevAlert;
        public event SF1AutomationClass.AlertEventHandler R_axisDevAlert;
        public event SF1AutomationClass.AlertEventHandler layer_execution_ended_Alert;
        public event SF1AutomationClass.AlertEventHandler layer_execution_started_Alert;
        public event SF1AutomationClass.AlertEventHandler PowderDosageAlert;
        public event SF1AutomationClass.AlertEventHandler LayerStartAlert;
        public event SF1AutomationClass.AlertEventHandler Leveling_DoneAlert;
        public event SF1AutomationClass.AlertEventHandler Layer_ThicknessAlert;
        public event SF1AutomationClass.AlertEventHandler Z_VelocityAlert;
        public event SF1AutomationClass.AlertEventHandler D_VelocityAlert;
        public event SF1AutomationClass.AlertEventHandler R_VelocityAlert;
        public event SF1AutomationClass.AlertEventHandler RR_VelocityAlert;
        public event SF1AutomationClass.AlertEventHandler Reco_LevelingVelAlert;
        public event SF1AutomationClass.AlertEventHandler Process_AbortedAlert;
        public event SF1AutomationClass.AlertEventHandler Process_PausedAlert;
        public event SF1AutomationClass.AlertEventHandler Reset_DoneLoopAlert;
        public event SF1AutomationClass.AlertEventHandler CountDownValueAlert;
        public event SF1AutomationClass.AlertEventHandler TimeUpAlert;
        public event SF1AutomationClass.AlertEventHandler LogDataAlert;
        public event SF1AutomationClass.AlertEventHandler LayerEndAlert;
        public event SF1AutomationClass.AlertEventHandler R_LoopDistanceAlert;
        public event SF1AutomationClass.AlertEventHandler Print_StoppedAlert;
        public event SF1AutomationClass.AlertEventHandler Z_bufferDistanceAlert;
        public event SF1AutomationClass.AlertEventHandler D_bufferDistanceAlert;
        public event SF1AutomationClass.AlertEventHandler Selected_PowderAlert;
        public event SF1AutomationClass.AlertEventHandler HMI_ClosedAlert;
        public event SF1AutomationClass.AlertEventHandler Loop_Conditions_OkAlert;
        public event SF1AutomationClass.AlertEventHandler DCsupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler Dc_48vSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler ScannerSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler AxesFuseSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler AxesMainSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler SievingUnitSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler R_LeftLSAlert;
        public event SF1AutomationClass.AlertEventHandler R_RightLSAlert;
        public event SF1AutomationClass.AlertEventHandler R_LeftBackUpLSAlert;
        public event SF1AutomationClass.AlertEventHandler R_RightBackUpLSAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_TopLSAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_BottomLSAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_BottomBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler Disp_TopBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler Z_TopLSAlert;
        public event SF1AutomationClass.AlertEventHandler Z_BottomLSAlert;
        public event SF1AutomationClass.AlertEventHandler Z_BottomBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler Z_TopBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler GloveDoorOpen_M_feedbackAlert;
        public event SF1AutomationClass.AlertEventHandler GloveDoorClosedAlert;
        public event SF1AutomationClass.AlertEventHandler ScannerCompressedAirAlert;
        public event SF1AutomationClass.AlertEventHandler EP_coolingFanAlert;
        public event SF1AutomationClass.AlertEventHandler PC_Monitor_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler PneumaticValves_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler LaserPSReadyAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_InletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_OutletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_InletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_OutletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter1SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter2SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler CollectorTank_1_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler CollectorTank_2_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler PowerSupply_15VDC_1_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PowerSupply_15VDC_2_ONAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler CollectorTankfullAlert;
        public event SF1AutomationClass.AlertEventHandler AirOutletFixedAlert;
        public event SF1AutomationClass.AlertEventHandler FiltrationSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler LaserSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler LaserIs_ReadyAlert;
        public event SF1AutomationClass.AlertEventHandler LaserEmissionONAlert;
        public event SF1AutomationClass.AlertEventHandler LaserIsInErrorAlert;
        public event SF1AutomationClass.AlertEventHandler PC_Monito_Scanner_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler PnematicValves_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler Sensors_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler ChillerSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler E_stop_Ch1_SIGAlert;
        public event SF1AutomationClass.AlertEventHandler E_stop_Ch2_SIGAlert;
        public event SF1AutomationClass.AlertEventHandler Control_Voltage_OFFAlert;
        public event SF1AutomationClass.AlertEventHandler E_DoorLock_Ch1Alert;
        public event SF1AutomationClass.AlertEventHandler E_DoorLock_Ch2Alert;
        public event SF1AutomationClass.AlertEventHandler Door_RFID_Ch1Alert;
        public event SF1AutomationClass.AlertEventHandler Door_RFID_Ch2Alert;
        public event SF1AutomationClass.AlertEventHandler Laser_RFID_Ch1Alert;
        public event SF1AutomationClass.AlertEventHandler Laser_RFID_Ch2Alert;
        public event SF1AutomationClass.AlertEventHandler EDM_Control_Voltage_Out_OKAlert;
        public event SF1AutomationClass.AlertEventHandler EDM_DoorLock_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler EDM_Oxygen_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler EDM_Laser_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler EDM_Heater_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_PC_LightAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_PLC_ReadyAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_HeaterONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_PC_DoorCloseAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_GloveDoorOpenAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_JobStartAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Safe_BlowerONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_ServiceAccessSwitchONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_HighFloodingValveONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_RFS_ValveONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_LowFloodingValveONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_PCo2ExhaustONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_PC_PressureExhaustONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_ScannerComAirONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_N2_External_SupplyONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_GreenLED_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_YellowLED_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_RedLED_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Buzzer_ONAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Single_Filter_SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Dual_Filter_SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Filter_1_Inlet_OpenAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Filter_1_Outlet_OpenAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Filter_2_Inlet_OpenAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Filter_2_Outlet_OpenAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Single_Filter_SelectAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Control_Voltage_Out_OKAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_DoorLock_Out_OKAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Heater_Out_OKAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Laser_Out_OKAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_Oxygen_Out_OKAlert;
        public event SF1AutomationClass.AlertEventHandler PLC_SIG_to_InrtGas_SelectAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_InletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_1_OutletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_InletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler Filter_2_OutletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler EP_DoorClosedAlert;
        public event SF1AutomationClass.AlertEventHandler SafetyIsIN_RunAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_ScannerSupply_OkAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_ControlVoltageIsOnAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_48vSupply_OKAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Machine_RebootAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_R_LeftLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_R_RightLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_R_LeftBackUpAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_R_RightBackUpAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Disp_TopLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Disp_BottomLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Disp_BottomBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Disp_TopBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Z_TopLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Z_BottomLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Z_BottomBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Z_TopBackupLSAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_1_InletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_1_OutletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_2_InletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_2_OutletOpenAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter1SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_CollectorTankfullAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_AirOutletFixedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_FiltrationSupply_okAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_LaserSupply_okAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_LaserPSReadyAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_LaserEmissionONAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_LaserIsInErrorAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_PC_Monitor_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_PneumaticValves_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Sensors_PS_FuseAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_ChillerSupply_okAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_1_InletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_1_OutletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_2_InletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_2_OutletClosedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Dual_Filter_SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Collector_Tank_1_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Collector_Tank_2_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_15VDC_PowerSupply_1_ONAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_15VDC_PowerSupply_2_ONAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_1_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_Filter_2_PlacedAlert;
        public event SF1AutomationClass.AlertEventHandler gDi_EP_DoorClosedAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_IlluminationOnAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_PLC_ReadyAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Laser_in_ReadyAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_HeaterOnAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_ProgramResettedAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_PCDoor_CloseAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_GloveDoor_CloseAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_JobStartAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Safe_Blower_ONAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_ServiceAxisSwitchAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_PCfloodingValve1HPAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_RFSFloodingAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_PCfloodingValve1LPAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_InertGasSelectionAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_PCpressureExhaustAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_ScannerCompressedAirAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_InertGasFloodingAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_LaserErrorResetAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_LED_GreenAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_LED_YellowAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_LED_RedAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_TL_BuzzerAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Single_Filter_SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Dual_Filter_SelectedAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Filter_1_Inlet_ValveAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Filter_1_Outlet_ValveAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Filter_2_Inlet_ValveAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Filter_2_Outlet_ValveAlert;
        public event SF1AutomationClass.AlertEventHandler gDo_Single_Filter_Selection_ValveAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_E_stop_Ch1_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_E_stop_Ch2_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Control_Voltage_ON_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Control_Voltage_OFF_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_bE_Reset_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_M_DoorLock_Ch2_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Door_RFID_Ch1_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Door_RFID_Ch2_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Laser_RFID_ch1_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Laser_RFID_ch2_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_Heart_Thermo_Safety_Switch_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler EL3022_Oxygen_Sensor_1Alert;
        public event SF1AutomationClass.AlertEventHandler EL3022_Oxygen_Sensor_2Alert;
        public event SF1AutomationClass.AlertEventHandler EL3312_Heater_Thermocouple_1Alert;
        public event SF1AutomationClass.AlertEventHandler EL3312_Heater_Thermocouple_2Alert;
        public event SF1AutomationClass.AlertEventHandler sDi_EDM_Control_Voltage_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_EDM_DoorLock_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_EDM_Oxygen_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_EDM_Laser_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDi_EDM_Heater_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDo_Control_Voltage_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDo_DoorLock_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDo_Heater_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDo_Laser_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler sDo_Oxygen_Out_OK_StatusAlert;
        public event SF1AutomationClass.AlertEventHandler Error1Alert;
        public event SF1AutomationClass.AlertEventHandler Error2Alert;
        public event SF1AutomationClass.AlertEventHandler Error3Alert;
        public event SF1AutomationClass.AlertEventHandler Error4Alert;
        public event SF1AutomationClass.AlertEventHandler Error5Alert;
        public event SF1AutomationClass.AlertEventHandler Error6Alert;
        public event SF1AutomationClass.AlertEventHandler Error7Alert;
        public event SF1AutomationClass.AlertEventHandler Error8Alert;
        public event SF1AutomationClass.AlertEventHandler Error9Alert;
        public event SF1AutomationClass.AlertEventHandler Error10Alert;
        public event SF1AutomationClass.AlertEventHandler Error11Alert;
        public event SF1AutomationClass.AlertEventHandler Error12Alert;
        public event SF1AutomationClass.AlertEventHandler Error13Alert;
        public event SF1AutomationClass.AlertEventHandler Error14Alert;
        public event SF1AutomationClass.AlertEventHandler Error15Alert;
        public event SF1AutomationClass.AlertEventHandler Error16Alert;
        public event SF1AutomationClass.AlertEventHandler Error17Alert;
        public event SF1AutomationClass.AlertEventHandler Error18Alert;
        public event SF1AutomationClass.AlertEventHandler Error19Alert;
        public event SF1AutomationClass.AlertEventHandler Error20Alert;
        public event SF1AutomationClass.AlertEventHandler Error21Alert;
        public event SF1AutomationClass.AlertEventHandler Error22Alert;
        public event SF1AutomationClass.AlertEventHandler Error23Alert;
        public event SF1AutomationClass.AlertEventHandler Error24Alert;
        public event SF1AutomationClass.AlertEventHandler Error25Alert;
        public event SF1AutomationClass.AlertEventHandler Error26Alert;
        public event SF1AutomationClass.AlertEventHandler Error27Alert;
        public event SF1AutomationClass.AlertEventHandler Error28Alert;
        public event SF1AutomationClass.AlertEventHandler Error29Alert;
        public event SF1AutomationClass.AlertEventHandler Error30Alert;
        public event SF1AutomationClass.AlertEventHandler Error31Alert;
        public event SF1AutomationClass.AlertEventHandler Error32Alert;
        public event SF1AutomationClass.AlertEventHandler Error33Alert;
        public event SF1AutomationClass.AlertEventHandler Error34Alert;
        public event SF1AutomationClass.AlertEventHandler Error35Alert;
        public event SF1AutomationClass.AlertEventHandler Error36Alert;
        public event SF1AutomationClass.AlertEventHandler Error37Alert;
        public event SF1AutomationClass.AlertEventHandler Error38Alert;
        public event SF1AutomationClass.AlertEventHandler Error39Alert;
        public event SF1AutomationClass.AlertEventHandler Error40Alert;
        public event SF1AutomationClass.AlertEventHandler Error41Alert;
        public event SF1AutomationClass.AlertEventHandler Error42Alert;
        public event SF1AutomationClass.AlertEventHandler Error43Alert;
        public event SF1AutomationClass.AlertEventHandler Error44Alert;
        public event SF1AutomationClass.AlertEventHandler Error45Alert;
        public event SF1AutomationClass.AlertEventHandler Error46Alert;
        public event SF1AutomationClass.AlertEventHandler Error47Alert;
        public event SF1AutomationClass.AlertEventHandler Error48Alert;
        public event SF1AutomationClass.AlertEventHandler Error49Alert;
        public event SF1AutomationClass.AlertEventHandler Error50Alert;
        public event SF1AutomationClass.AlertEventHandler Error51Alert;
        public event SF1AutomationClass.AlertEventHandler Error52Alert;
        public event SF1AutomationClass.AlertEventHandler Error53Alert;
        public event SF1AutomationClass.AlertEventHandler Error54Alert;
        public event SF1AutomationClass.AlertEventHandler Error55Alert;
        public event SF1AutomationClass.AlertEventHandler Error56Alert;
        public event SF1AutomationClass.AlertEventHandler Error57Alert;
        public event SF1AutomationClass.AlertEventHandler Error58Alert;
        public event SF1AutomationClass.AlertEventHandler Error59Alert;
        public event SF1AutomationClass.AlertEventHandler Error60Alert;
        public event SF1AutomationClass.AlertEventHandler Error61Alert;
        public event SF1AutomationClass.AlertEventHandler Error62Alert;
        public event SF1AutomationClass.AlertEventHandler Error63Alert;
        public event SF1AutomationClass.AlertEventHandler Error64Alert;
        public event SF1AutomationClass.AlertEventHandler Warning1Alert;
        public event SF1AutomationClass.AlertEventHandler Warning2Alert;
        public event SF1AutomationClass.AlertEventHandler Warning3Alert;
        public event SF1AutomationClass.AlertEventHandler Warning4Alert;
        public event SF1AutomationClass.AlertEventHandler Warning5Alert;
        public event SF1AutomationClass.AlertEventHandler Warning6Alert;
        public event SF1AutomationClass.AlertEventHandler Warning7Alert;
        public event SF1AutomationClass.AlertEventHandler Warning8Alert;
        public event SF1AutomationClass.AlertEventHandler Warning9Alert;
        public event SF1AutomationClass.AlertEventHandler Warning10Alert;
        public event SF1AutomationClass.AlertEventHandler Warning11Alert;
        public event SF1AutomationClass.AlertEventHandler Warning12Alert;
        public event SF1AutomationClass.AlertEventHandler Warning13Alert;
        public event SF1AutomationClass.AlertEventHandler Warning14Alert;
        public event SF1AutomationClass.AlertEventHandler Warning15Alert;
        public event SF1AutomationClass.AlertEventHandler Warning16Alert;
        public event SF1AutomationClass.AlertEventHandler Warning17Alert;
        public event SF1AutomationClass.AlertEventHandler Error65Alert;
        public event SF1AutomationClass.AlertEventHandler Error66Alert;
        public event SF1AutomationClass.AlertEventHandler Error67Alert;
        public event SF1AutomationClass.AlertEventHandler Error68Alert;
        public event SF1AutomationClass.AlertEventHandler Error69Alert;
        public event SF1AutomationClass.AlertEventHandler Error70Alert;
        public event SF1AutomationClass.AlertEventHandler Error71Alert;
        public event SF1AutomationClass.AlertEventHandler Error72Alert;
        public event SF1AutomationClass.AlertEventHandler Error73Alert;
        public event SF1AutomationClass.AlertEventHandler Error74Alert;
        public event SF1AutomationClass.AlertEventHandler Error75Alert;
        public event SF1AutomationClass.AlertEventHandler Error76Alert;
        public event SF1AutomationClass.AlertEventHandler Error77Alert;
        public event SF1AutomationClass.AlertEventHandler Error78Alert;
        public event SF1AutomationClass.AlertEventHandler Error79Alert;
        public event SF1AutomationClass.AlertEventHandler Error80Alert;
        public event SF1AutomationClass.AlertEventHandler Error81Alert;
        public event SF1AutomationClass.AlertEventHandler Error82Alert;
        public event SF1AutomationClass.AlertEventHandler Error83Alert;
        public event SF1AutomationClass.AlertEventHandler Error84Alert;
        public event SF1AutomationClass.AlertEventHandler Error85Alert;
        public event SF1AutomationClass.AlertEventHandler Error86Alert;
        public event SF1AutomationClass.AlertEventHandler Error87Alert;
        public event SF1AutomationClass.AlertEventHandler Error88Alert;
        public event SF1AutomationClass.AlertEventHandler Error89Alert;

        public void CPUConnect()
        {
            CPUConnect(_settings);
        }

        public void CPUConnect(OmronConnectionSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (string.IsNullOrWhiteSpace(settings.Gateway))
            {
                throw new ArgumentException("Gateway must be provided before connecting to the Omron PLC.", nameof(settings));
            }

            disconnect();
            _settings = settings;
            InitializeTags();
            _pollingCancellation = new CancellationTokenSource();
            _pollingTask = Task.Run(() => PollLoop(_pollingCancellation.Token), _pollingCancellation.Token);
            IsConnected = true;
        }

        public void CPUConnect(string gateway, string path = "1,0", int pollingIntervalMs = 200, int timeoutMs = 5000)
        {
            CPUConnect(new OmronConnectionSettings
            {
                Gateway = gateway,
                Path = path,
                PollingIntervalMs = pollingIntervalMs,
                TimeoutMs = timeoutMs,
                Protocol = Protocol.ab_eip,
                PlcType = PlcType.Omron
            });
        }

        public bool ReadBool(string tagName) { return _boolTags[tagName].Read(); }
        public float ReadReal(string tagName) { return _realTags[tagName].Read(); }
        public int ReadDint(string tagName) { return _dintTags[tagName].Read(); }
        public short ReadShort(string tagName) { return _shortTags[tagName].Read(); }
        public string ReadString(string tagName)
        {
            var tag = _stringTags[tagName];
            tag.Read();
            return tag.GetString(0);
        }

        public bool WriteBool(string tagName, bool value) { return TryWrite(_boolTags, tagName, value); }
        public bool WriteReal(string tagName, double value) { return TryWrite(_realTags, tagName, (float)value); }
        public bool WriteDint(string tagName, int value) { return TryWrite(_dintTags, tagName, value); }
        public bool WriteShort(string tagName, short value) { return TryWrite(_shortTags, tagName, value); }
        public bool WriteString(string tagName, string value)
        {
            Tag tag;
            if (!_stringTags.TryGetValue(tagName, out tag))
            {
                return false;
            }

            try
            {
                tag.SetString(0, value ?? string.Empty);
                tag.Write();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool writeHmiControlvalues(string value, bool flag) { return WriteBool(value, flag); }
        public bool writeHmiParamvalues(string value, double flag) { return WriteReal(value, flag); }
        public bool writeLoopControlvalues(string value, bool flag) { return WriteBool(value, flag); }
        public bool writeLoopControlvalues1(string value, short flag) { return WriteShort(value, flag); }
        public bool writeLoopControlvalues(string value, double flag) { return WriteReal(value, flag); }

        public void disconnect()
        {
            if (_pollingCancellation != null)
            {
                _pollingCancellation.Cancel();
                try
                {
                    if (_pollingTask != null)
                    {
                        _pollingTask.Wait(TimeSpan.FromSeconds(2));
                    }
                }
                catch (AggregateException)
                {
                }
                finally
                {
                    _pollingCancellation.Dispose();
                    _pollingCancellation = null;
                    _pollingTask = null;
                }
            }

            DisposeTags(_boolTags.Values);
            DisposeTags(_realTags.Values);
            DisposeTags(_dintTags.Values);
            DisposeTags(_shortTags.Values);
            DisposeTags(_stringTags.Values);

            _boolTags.Clear();
            _realTags.Clear();
            _dintTags.Clear();
            _shortTags.Clear();
            _stringTags.Clear();
            _lastBool.Clear();
            _lastReal.Clear();
            _lastDint.Clear();
            _lastShort.Clear();
            _lastString.Clear();
            IsConnected = false;
        }

        public void Dispose() { disconnect(); }

        private void BuildDispatchTable()
        {
            foreach (var registration in Registrations)
            {
                Action<object> dispatcher = delegate(object rawValue) { RaiseAlert(registration, rawValue); };
                if (_dispatchTable.ContainsKey(registration.TagName))
                {
                    _dispatchTable[registration.TagName] += dispatcher;
                }
                else
                {
                    _dispatchTable.Add(registration.TagName, dispatcher);
                }
            }
        }

        private void InitializeTags()
        {
            foreach (var registration in Registrations)
            {
                switch (registration.Kind)
                {
                    case TagKind.Bool: EnsureBoolTag(registration.TagName); break;
                    case TagKind.Real: EnsureRealTag(registration.TagName); break;
                    case TagKind.Dint: EnsureDintTag(registration.TagName); break;
                    case TagKind.Short: EnsureShortTag(registration.TagName); break;
                    case TagKind.String: EnsureStringTag(registration.TagName, registration.StringLength > 0 ? registration.StringLength : 5); break;
                }
            }
        }

        private void PollLoop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                Poll(_boolTags, _lastBool, delegate(bool previous, bool current) { return previous != current; });
                // The original ADS layer surfaced many numeric values via ReadDouble(). The Omron layer reads those
                // through RealPlcMapper/float by default, so any PLC tags that are actually LREAL should be verified
                // against the Omron symbol table and switched to LrealPlcMapper if higher precision is required.
                Poll(_realTags, _lastReal, delegate(float previous, float current) { return Math.Abs(previous - current) > 0.0001f; });
                Poll(_dintTags, _lastDint, delegate(int previous, int current) { return previous != current; });
                Poll(_shortTags, _lastShort, delegate(short previous, short current) { return previous != current; });
                PollStringTags();
                cancellationToken.WaitHandle.WaitOne(Math.Max(1, _settings.PollingIntervalMs));
            }
        }

        private void Poll<TMapper, TValue>(Dictionary<string, Tag<TMapper, TValue>> tags, Dictionary<string, TValue> cache, Func<TValue, TValue, bool> hasChanged) where TMapper : IPlcMapper<TValue>, new()
        {
            foreach (var pair in tags)
            {
                TValue current;
                try
                {
                    current = pair.Value.Read();
                }
                catch
                {
                    continue;
                }

                TValue previous;
                if (!cache.TryGetValue(pair.Key, out previous) || hasChanged(previous, current))
                {
                    cache[pair.Key] = current;
                    Action<object> dispatcher;
                    if (_dispatchTable.TryGetValue(pair.Key, out dispatcher) && dispatcher != null)
                    {
                        dispatcher(current);
                    }
                }
            }
        }

        private void RaiseAlert(TagRegistration registration, object rawValue)
        {
            PropertyInfo property;
            FieldInfo eventField;
            if (!_alertProperties.TryGetValue(registration.PropertyName, out property) || !_eventFields.TryGetValue(registration.EventName, out eventField))
            {
                return;
            }

            var handler = eventField.GetValue(this) as SF1AutomationClass.AlertEventHandler;
            if (handler == null)
            {
                return;
            }

            var args = new AlertEventArgs();
            property.SetValue(args, FormatAlertValue(rawValue, registration));
            handler(this, args);
        }

        private void PollStringTags()
        {
            foreach (var pair in _stringTags)
            {
                string current;
                try
                {
                    pair.Value.Read();
                    current = pair.Value.GetString(0);
                }
                catch
                {
                    continue;
                }

                string previous;
                if (!_lastString.TryGetValue(pair.Key, out previous) || !string.Equals(previous, current, StringComparison.Ordinal))
                {
                    _lastString[pair.Key] = current;
                    Action<object> dispatcher;
                    if (_dispatchTable.TryGetValue(pair.Key, out dispatcher) && dispatcher != null)
                    {
                        dispatcher(current);
                    }
                }
            }
        }

        private static string FormatAlertValue(object rawValue, TagRegistration registration)
        {
            if (rawValue == null)
            {
                return string.Empty;
            }

            switch (registration.Format)
            {
                case AlertFormat.TrimNull: return (rawValue as string ?? string.Empty).TrimEnd("\0".ToCharArray());
                case AlertFormat.Round: return Math.Round(Convert.ToDouble(rawValue, CultureInfo.InvariantCulture), registration.Decimals).ToString(CultureInfo.InvariantCulture);
                case AlertFormat.ToString:
                case AlertFormat.RawString:
                default: return Convert.ToString(rawValue, CultureInfo.InvariantCulture) ?? string.Empty;
            }
        }

        private void EnsureBoolTag(string tagName)
        {
            if (_boolTags.ContainsKey(tagName)) { return; }
            var tag = new Tag<BoolPlcMapper, bool>
            {
                Name = tagName, Gateway = _settings.Gateway, Path = _settings.Path, PlcType = _settings.PlcType, Protocol = _settings.Protocol, Timeout = TimeSpan.FromMilliseconds(_settings.TimeoutMs)
            };
            tag.Initialize();
            _boolTags.Add(tagName, tag);
        }

        private void EnsureRealTag(string tagName)
        {
            if (_realTags.ContainsKey(tagName)) { return; }
            var tag = new Tag<RealPlcMapper, float>
            {
                Name = tagName, Gateway = _settings.Gateway, Path = _settings.Path, PlcType = _settings.PlcType, Protocol = _settings.Protocol, Timeout = TimeSpan.FromMilliseconds(_settings.TimeoutMs)
            };
            tag.Initialize();
            _realTags.Add(tagName, tag);
        }

        private void EnsureDintTag(string tagName)
        {
            if (_dintTags.ContainsKey(tagName)) { return; }
            var tag = new Tag<DintPlcMapper, int>
            {
                Name = tagName, Gateway = _settings.Gateway, Path = _settings.Path, PlcType = _settings.PlcType, Protocol = _settings.Protocol, Timeout = TimeSpan.FromMilliseconds(_settings.TimeoutMs)
            };
            tag.Initialize();
            _dintTags.Add(tagName, tag);
        }

        private void EnsureShortTag(string tagName)
        {
            if (_shortTags.ContainsKey(tagName)) { return; }
            var tag = new Tag<ShortPlcMapper, short>
            {
                Name = tagName, Gateway = _settings.Gateway, Path = _settings.Path, PlcType = _settings.PlcType, Protocol = _settings.Protocol, Timeout = TimeSpan.FromMilliseconds(_settings.TimeoutMs)
            };
            tag.Initialize();
            _shortTags.Add(tagName, tag);
        }

        private void EnsureStringTag(string tagName, int stringLength)
        {
            if (_stringTags.ContainsKey(tagName)) { return; }
            var tag = new Tag
            {
                Name = tagName, Gateway = _settings.Gateway, Path = _settings.Path, PlcType = _settings.PlcType, Protocol = _settings.Protocol, Timeout = TimeSpan.FromMilliseconds(_settings.TimeoutMs),
                StringIsCounted = false, StringIsFixedLength = true, StringIsZeroTerminated = true, StringMaxCapacity = (uint)stringLength, StringTotalLength = (uint)stringLength
            };
            tag.Initialize();
            _stringTags.Add(tagName, tag);
        }

        private static bool TryWrite<TMapper, TValue>(Dictionary<string, Tag<TMapper, TValue>> tags, string tagName, TValue value) where TMapper : IPlcMapper<TValue>, new()
        {
            Tag<TMapper, TValue> tag;
            if (!tags.TryGetValue(tagName, out tag)) { return false; }
            try { tag.Write(value); return true; } catch { return false; }
        }

        private static void DisposeTags<TTag>(IEnumerable<TTag> tags) where TTag : IDisposable
        {
            foreach (var tag in tags)
            {
                tag.Dispose();
            }
        }

        // Future PLC swaps should only need changes in this file: update the libplctag configuration,
        // the polling metadata, or the type mapper used for a tag while leaving ViewModels untouched.
    }
}
