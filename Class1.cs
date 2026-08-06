using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TwinCAT.Ads;

namespace Automation_Class
{
    public class SF1AutomationClass
    {


        public TcAdsClient tcClient;

        private int CpuPort = 851;

        private AdsStream datastream;

        public AdsBinaryReader reader;

        public BinaryReader Adsreader;

        #region::Automation_Variable_Declaration

        public struct gAg_SensorReadOut
        {
            public double PC_Pressure, Inertgas_Pressure, PC_Oxygen_Level, Filt_O2_Level, Blower_Pressure, Blower_Airflow;
            public double Thermocouple_Reading, Thermocouple_Reading_2, Compressor_Pressure_Level, ScannerTemperature;
            public double DiffPressure_F1, DiffPressure_F2, PC_Temperature;
            public double Inertgas_Airflow;
        }

        public struct gAxisFeedback
        {
            public string Axes_Powered, Recoater_Homing_Done, RecoaterRight_Homing_Done, Z_Homing_Done;
            public string Z_BottomHomed, Disp_Homed, Reset_Done;
            public string AxisInError, ZenableError, RecoenableError, DispenableError, Disp_BottomHomed;
            public string Error_Ack_Done, Error_Reset_Done;
            public string Z_ReadPosition, R_ReadPosition, D_ReadPosition;
            public string Z_ReadTorque, R_ReadTorque, D_ReadTorque;
            public string Z_Motor_Temperature, R_Motor_Temperature, D_Motor_Temperature;
            public string ZaxisErrID, DispaxisErrID, RecoaxisErrID;
            public string Z_NcAxisError, R_NcAxisError, D_NcAxisError, Z_AxisStatus, D_AxisStatus, R_AxisStatus;
            public string Z_BB_Triggered, D_BB_Triggered, R_RH_Triggered, Z_TB_Triggered, D_TB_Triggered, R_LH_Triggered;
            public string All_Error_OK;
            public string All_Filtration_Valvs_OK;
            public string Filter_1_Clogged, Filter_2_Clogged, PowderEmpty;
            public string RFS_Flooding_ON;
            public string PC_FloodingHP_ON;
            public string PC_FloodingLP_ON;

            public string ScannerCoolingFan_ON;
            public string InflatableSeal_ON;
            public string PC_O2Exhaust_ON;
            public string PC_PressureExhaust_ON;
            public string O2_Below_2;
            public string Z_In_ReadyMode;
            public string Reco_In_ReadyMode;
            public string Disp_In_ReadyMode;
            public string _Powder;
            public string Pc_Depressurized;
            public string Filter_1_Clogging_Alert, Filter_2_Clogging_Alert, PC_Glove_Door_Closed, PC_Main_Door_Closed;
            public string start_sintering, Inert_gas_selection_not_done, filter_selection_not_done;
        }

        public struct gHmiControl
        {
            public string ZaxisHome, ZMoveUp, ZMoveDown, Z_JogPos, Z_JogNeg;
            public string Z_PJogbyPos, Z_NJogbyPos, StopAxis, Z_Halt, Z_Stop;
            public string DispHome, DispForward, DispBackward, DispJogPos, DispJogNeg, DispPJog_by_Pos;
            public string DispNJog_by_Pos, StopAxisDisp, DispHalt, DispStop;
            public string RecoLeftHome, RecoRightHome, RecoForward, RecoBackward, RecoJogPos, RecoJogNeg;
            public string RecoPJog_by_Pos, RecoNJog_by_Pos, StopAxisReco, RecoHalt, RecoStop;
            public string PCIllumination, PC_CoolingFan, ControlVoltageOn, HeaterOn, AxisRelease, ServAxisRelease, HomeAll;
            public string ArgonBottleOn, InertGasFlood, SievingUnit_InertGasFlood;
            public string Platform_Leveling, RFS_Flooding, All_Flooding_On;
            public string ServAll_Flooding_OFF, AckAxisError, DoorLock, StartPrint, StopPrint;
            public string Reset_All, Pause_Print, Resume_Print, Hard_Stop, CancelStart;
            public string Bypass_OxySafety, Drive_Reset, ManualLaserOn, BlowerOn, GloveDoorLock;
            public string Z_BB_To_BH, Z_TB_To_TH, R_RB_To_RH, R_LB_To_LH, D_BB_To_BH, D_TB_To_TH;
            public string PCflooding_At_HP, PCflooding_At_LP, ScannerAirSupplay, PC_O2_exhaustON;
            public string PC_Pressure_exhaustON, InflatableSealAirON, JobPreparation;
            public string OxLt2, OxLt5, OxLt17, OxLt19;
            public string Heater_ON_AfterBuild, Blower_ON_AfterBuild, Auto_Blower_Control;
            public string ADS_Build_TopLim, ADS_Build_BottomLim, ADS_Dispenser_TopLim, ADS_Dispenser_BottomLim, ADS_Recoater_LeftLim, ADS_Recoater_RightLim;
            public string PC_Depressurize, PowderCleaningValve;
            public string Single_Filter_Selection, Dual_Filter_Selection, Flooding_ON_AfterBuild;
            public string N2GasSelected, ArgonGasSelected;
            public string layer_execution_ended, layer_execution_started;
            public string ActiveConfiguration;
        }

        public struct gHmiParam
        {
            public string ZaxVelocity, DispVelocity, RecoVelocity, ZaxJogPos;
            public string DispJogPos, RecoJogPos;
            public string Heater_Temp, PCpressureValue, PCoxyThresholdValue, TimeDelay, BlowerSpeed, SetOxygen;
            public string Z_TorqueLimit, R_TorqueLimit, D_TorqueLimit, PC_DoorThresholdValue;
            public string Ads_Build_TopLimPos, Ads_Build_BottomLimPos, Ads_Dispenser_TopLimPos, Ads_Dispenser_BottomLimPos, Ads_Recoater_LeftLimPos, Ads_Recoater_RightLimPos;
            public string SetPowderEmptyWarning, Z_BL_Compensation, Disp_BL_Compensation, Reco_BL_Compensation;
            public string Filter_Clogging_Pressure, Filter_Clogged_Pressure, Safe_DoorOpen_temp, Safe_DoorOpen_Oxy;
            public string PC_Temp_ThresholdValue, BlowerONlimit, BlowerOFFlimit, MaxVelocity, MinVelocity, RecoMaxVelocity, RecoSafeVelocity;
            public string Z_axisDev, D_axisDev, R_axisDev;
        }

        public struct LoopParameters
        {
            public string PowderDosage, LayerStart, Leveling_Done, Layer_Thickness, Z_Velocity;
            public string D_Velocity, R_Velocity, RR_Velocity, Reco_LevelingVel, R_LoopDistance;
            public string Process_Aborted, Process_Paused, Reset_Done, CountDownValue, TimeUp, LogData, LayerEnd, Print_Stopped;
            public string Z_bufferDistance, D_bufferDistance, Selected_Powder;
            public string HMI_Closed, Loop_Conditions_Ok;

        }

        public struct IO_Feedback
        {
            public string DCsupply_OK, Dc_48vSupply_OK, ScannerSupply_OK, AxesFuseSupply_OK;
            public string AxesMainSupply_OK, SievingUnitSupply_OK;
            public string GloveDoorStatus, GloveDoorlatched, PCdoorClosed, R_LeftLS, R_RightLS, R_LeftBackUpLS;
            public string R_RightBackUpLS, Disp_TopLS, Disp_BottomLS, Disp_BottomBackupLS, Disp_TopBackupLS;
            public string Z_TopLS, Z_BottomLS, Z_BottomBackupLS, Z_TopBackupLS;
            public string Filter_2_InletClosed, Filter2OutletClosed;
            public string gDi_GloveDoorOpen_E_feedback, gDi_GloveDoorOpen_M_feedback, gDi_GloveDoorClosed, gDo_ScannerCompressedAir, gDo_EP_coolingFan;
            public string gDi_PC_Monitor_PS_Fuse, gDi_PneumaticValves_PS_Fuse, gDi_Sensors_PS_Fuse;
            public string gDi_LaserPSReady, gDi_LaserEmissionON, gDi_LaserIsInError;

            public string Filter_1_InletClosed, Filter_1_OutletClosed, Filter_2_InletClosedServicemodel, Filter_2_OutletClosed, Filter1Selected, Filter2Selected, CollectorTank_1_Placed, CollectorTank_2_Placed,
                          PowerSupply_15VDC_1_ON, PowerSupply_15VDC_2_ON, Filter_1_Placed, Filter_2_Placed, CollectorTankfull, AirOutletFixed, FiltrationSupply_OK, LaserSupply_OK, LaserIs_Ready, LaserEmissionON,
                          LaserIsInError, PC_Monito_Scanner_PS_Fuse, PnematicValves_PS_Fuse, Sensors_PS_Fuse, ChillerSupply_OK, E_stop_Ch1_SIG, E_stop_Ch2_SIG, Control_Voltage_OFF, E_DoorLock_Ch1, E_DoorLock_Ch2,
                          Door_RFID_Ch1, Door_RFID_Ch2, Laser_RFID_Ch1, Laser_RFID_Ch2, EDM_Control_Voltage_Out_OK, EDM_DoorLock_Out_OK_Status, EDM_Oxygen_Out_OK_Status, EDM_Laser_Out_OK_Status, EDM_Heater_Out_OK_Status;
            public string PLC_SIG_to_PC_Light, PLC_SIG_to_PLC_Ready, PLC_SIG_to_HeaterON, PLC_SIG_to_PC_DoorClose, PLC_SIG_to_GloveDoorOpen, PLC_SIG_to_JobStart, PLC_SIG_to_Safe_BlowerON, PLC_SIG_to_ServiceAccessSwitchON,
                          PLC_SIG_to_HighFloodingValveON, PLC_SIG_to_RFS_ValveON, PLC_SIG_to_LowFloodingValveON, PLC_SIG_to_PCo2ExhaustON, PLC_SIG_to_PC_PressureExhaustON, PLC_SIG_to_ScannerComAirON, PLC_SIG_to_N2_External_SupplyON, PLC_SIG_to_GreenLED_ON,
                          PLC_SIG_to_YellowLED_ON, PLC_SIG_to_RedLED_ON, PLC_SIG_to_Buzzer_ON, PLC_SIG_to_Single_Filter_Selected, PLC_SIG_to_Dual_Filter_Selected, PLC_SIG_to_Filter_1_Inlet_Open, PLC_SIG_to_Filter_1_Outlet_Open, PLC_SIG_to_Filter_2_Inlet_Open,
                          PLC_SIG_to_Filter_2_Outlet_Open, PLC_SIG_to_Single_Filter_Select, PLC_SIG_to_Control_Voltage_Out_OK, PLC_SIG_to_DoorLock_Out_OK, PLC_SIG_to_Heater_Out_OK, PLC_SIG_to_Laser_Out_OK, PLC_SIG_to_Oxygen_Out_OK, PLC_SIG_to_InrtGas_Select;
            public string Filter_1_InletOpen, Filter_1_OutletOpen, Filter_2_InletOpen, Filter_2_OutletOpen;

            public string ControlVoltageOnStatus, EP_DoorClosed;

            public string SafetyIsIN_Run;
        }


        public struct IOs
        {
            public string gDi_ScannerSupply_Ok, gDi_ControlVoltageIsOn, gDi_48vSupply_OK, gDi_Machine_Reboot, gDi_R_LeftLS, gDi_R_RightLS,
                gDi_R_LeftBackUp, gDi_R_RightBackUp, gDi_Disp_TopLS, gDi_Disp_BottomLS, gDi_Disp_BottomBackupLS, gDi_Disp_TopBackupLS, gDi_Z_TopLS;

            public string gDi_Z_BottomLS, gDi_Z_BottomBackupLS, gDi_Z_TopBackupLS, gDi_Filter_1_InletOpen, gDi_Filter_1_OutletOpen,
                gDi_Filter_2_InletOpen, gDi_Filter_2_OutletOpen, gDi_Filter1Selected, gDi_CollectorTankfull, gDi_AirOutletFixed,
                gDi_FiltrationSupply_ok, gDi_LaserSupply_ok, gDi_LaserPSReady, gDi_LaserEmissionON, gDi_LaserIsInError, gDi_PC_Monitor_PS_Fuse;

            public string gDi_PneumaticValves_PS_Fuse, gDi_Sensors_PS_Fuse, gDi_ChillerSupply_ok, gDi_Filter_1_InletClosed,
                       gDi_Filter_1_OutletClosed, gDi_Filter_2_InletClosed, gDi_Filter_2_OutletClosed, gDi_Dual_Filter_Selected,
                gDi_Collector_Tank_1_Placed, gDi_Collector_Tank_2_Placed, gDi_15VDC_PowerSupply_1_ON, gDi_15VDC_PowerSupply_2_ON,
                gDi_Filter_1_Placed, gDi_Filter_2_Placed, gDi_EP_DoorClosed;

            public string gDo_IlluminationOn, gDo_PLC_Ready, gDo_Laser_in_Ready, gDo_HeaterOn, gDo_ProgramResetted, gDo_PCDoor_Close,
                gDo_GloveDoor_Close, gDo_JobStart, gDo_Safe_Blower_ON, gDo_ServiceAxisSwitch, gDo_PCfloodingValve1HP, gDo_RFSFlooding,
                gDo_PCfloodingValve1LP;

            public string gDo_InertGasSelection, gDo_PCpressureExhaust, gDo_ScannerCompressedAir, gDo_InertGasFlooding,
                     gDo_LaserErrorReset, gDo_LED_Green, gDo_LED_Yellow, gDo_LED_Red, gDo_TL_Buzzer, gDo_Single_Filter_Selected,
                gDo_Dual_Filter_Selected, gDo_Filter_1_Inlet_Valve, gDo_Filter_1_Outlet_Valve, gDo_Filter_2_Inlet_Valve, gDo_Filter_2_Outlet_Valve,
                     gDo_Single_Filter_Selection_Valve;
        }
        public struct SafetyVariables
        {
            public string sDi_E_stop_Ch1_Status, sDi_E_stop_Ch2_Status, sDi_Control_Voltage_ON_Status, sDi_Control_Voltage_OFF_Status,
                sDi_bE_Reset_Status, sDi_M_DoorLock_Ch2_Status, sDi_Door_RFID_Ch1_Status, sDi_Door_RFID_Ch2_Status, sDi_Laser_RFID_ch1_Status,
                sDi_Laser_RFID_ch2_Status, sDi_Heart_Thermo_Safety_Switch_Status;

            public string EL3022_Oxygen_Sensor_1, EL3022_Oxygen_Sensor_2, EL3312_Heater_Thermocouple_1, EL3312_Heater_Thermocouple_2;

            public string sDi_EDM_Control_Voltage_Out_OK_Status, sDi_EDM_DoorLock_Out_OK_Status, sDi_EDM_Oxygen_Out_OK_Status, sDi_EDM_Laser_Out_OK_Status,
                    sDi_EDM_Heater_Out_OK_Status;

            public string sDo_Control_Voltage_Out_OK_Status, sDo_DoorLock_Out_OK_Status, sDo_Heater_Out_OK_Status, sDo_Laser_Out_OK_Status, sDo_Oxygen_Out_OK_Status;
        }

        public struct Error_Code_Variables
        {
            public string[] Error;
            public string[] Warning;
            public string Error1, Error2, Error3, Error4, Error5, Error6, Error7, Error8, Error9, Error10, Error11, Error12, Error13, Error14, Error15,
                          Error16, Error17, Error18, Error19, Error20, Error21, Error22, Error23, Error24, Error25, Error26, Error27, Error28, Error29,
                          Error30, Error31, Error32, Error33, Error34, Error35, Error36, Error37, Error38, Error39, Error40, Error41, Error45, Error59,
                          Error61, Error62, Error63, Error64, Error65, Error66, Error67, Error68, Error69, Error70, Error71, Error72, Error73, Error74,
                          Error75, Error77, Error48, Error60, Error78;
        }

        public struct gHmiControlHandler
        {
            public int ZaxisHomeHandler, Z_JogPosHandler, Z_JogNegHandler;
            public int Z_PJogbyPosHandler, Z_NJogbyPosHandler, StopAxisHandler, Z_HaltHandler, Z_StopHandler;
            public int DispHomeHandler, DispJogPosHandler, DispJogNegHandler, DispPJog_by_PosHandler;
            public int DispNJog_by_PosHandler, StopAxisDispHandler, DispHaltHandler, DispStopHandler;
            public int RecoLeftHomeHandler, RecoRightHomeHandler, RecoJogPosHandler, RecoJogNegHandler;
            public int RecoPJog_by_PosHandler, RecoNJog_by_PosHandler, StopAxisRecoHandler, RecoHaltHandler, RecoStopHandler;
            public int PCIlluminationHandler, PC_CoolingFanHandler, ControlVoltageOnHandler, HeaterOnHandler, AxisReleaseHandler, ServAxisReleaseHandler;
            public int ArgonBottleOnHandler, InertGasFloodHandler, SievingUnit_InertGasFloodHandler, HomeAllHandler;
            public int Platform_LevelingHandler, RFS_Flooding_OnHandler, All_Flooding_OnHandler;
            public int ServAll_Flooding_OFFHandler, AckAxisErrorHandler, DoorLockHandler, StartPrintHandler, StopPrintHandler;
            public int Reset_AllHandler, Pause_PrintHandler, Resume_PrintHandler, Hard_StopHandler, CancelStartHandler;
            public int Bypass_OxySafetyHandler, Drive_ResetHandler, ManualLaserOnHandler, BlowerOnHandler, GloveDoorLockHandler;
            public int Z_BB_To_BHHandler, Z_TB_To_THHandler, R_RB_To_RHHandler, R_LB_To_LHHandler, D_BB_To_BHHandler, D_TB_To_THHandler;
            public int PCflooding_At_HP_Handler, PCflooding_At_LP_Handler, ScannerAirSupplay_Handler, PC_O2_exhaustON_Handler;
            public int PC_Pressure_exhaustON_Handler, InflatableSealAirON_Handler, JobPreparation_Handler;
            public int OxLt2_Handler, OxLt5_Handler, OxLt17_Handler, OxLt19_Handler;
            public int Heater_ON_AfterBuild_Handler, Blower_ON_AfterBuild_Handler, Auto_Blower_Control_Handler;
            public int ADS_Build_TopLim_Handle, ADS_Build_BottomLim_Handle, ADS_Dispenser_TopLim_Handle, ADS_Dispenser_BottomLim_Handle, ADS_Recoater_LeftLim_Handle, ADS_Recoater_RightLim_Handle;
            public int PC_Depressurize_Handle, PowderCleaningValveHandle;
            public int Single_Filter_Selection_Handle, Dual_Filter_Selection_Handle, Flooding_ON_AfterBuild_Handler;
            public int N2GasSelectedHandler, ArgonGasSelectedHandler;
            public int layer_execution_ended_Handler, layer_execution_started_Handler;
            public int Active_Configuration_Handler;

        }

        public struct gHmiParamHandler
        {
            public int ZaxVelocityHandler, DispVelocityHandler, DispDistanceHandler, RecoVelocityHandler, ZaxJogPosHandler;
            public int DispJogPosHandler, RecoJogPosHandler;
            public int Heater_TempHandler, PCpressureValueHandler, PCoxyThresholdValueHandler, TimeDelayHandler, BlowerSpeedHandler, SetOxygenHandler;
            public int Z_TorqueLimitHandler, R_TorqueLimitHandler, D_TorqueLimitHandler, PC_DoorThresholdValueHandler;
            public int Ads_Build_TopLimPosHandler, Ads_Build_BottomLimPosHandler, Ads_Dispenser_TopLimPosHandler, Ads_Dispenser_BottomLimPosHandler, Ads_Recoater_LeftLimPosHandler, Ads_Recoater_RightLimPosHandler;
            public int SetPowderEmptyWarningHandler, Z_BL_CompensationHandler, Disp_BL_CompensationHandler, Reco_BL_CompensationHandler;
            public int Filter_Clogging_PressureHandler, Filter_Clogged_PressureHandler, Safe_DoorOpen_tempHandler, Safe_DoorOpen_OxyHandler;
            public int PC_Temp_ThresholdValueHandler, BlowerONlimitHandler, BlowerOFFlimitHandler, MaxVelocityHandler, MinVelocityHandler, RecoMaxVelocityHandler, RecoSafeVelocityHandler;
            public int Z_axisDevHandler, D_axisDevHandler, R_axisDevHandler;
        }

        public struct LoopParametersHandler
        {
            public int PowderDosageHandler, Leveling_DoneHandler, Layer_ThicknessHandler, Z_VelocityHandler;
            public int D_VelocityHandler, R_VelocityHandler, RR_VelocityHandler, Reco_LevelingVelHandler, R_LoopDistanceHandler;
            public int Process_AbortedHandler, Process_PausedHandler, Reset_DoneHandler, CountDownValueHandler, TimeUpHandler, LogDataHandler, LayerEndHandler, Print_StoppedHandler;
            public int Z_bufferDistanceHandler, D_bufferDistanceHandler, Selected_PowderHAndler;
            public int HMI_ClosedHandler, Loop_Conditions_Ok_Handler;
        }

        public struct gAg_SensorReadOut_Connect
        {
            public int PC_Pressure_Connect, Inertgas_Pressure_Connect, PC_Oxygen_Level_Connect, ScannerTemperature_Connect,
                        Filt_O2_Level_Connect, Thermocouple_Reading_Connect, Thermocouple_Reading_2_Connect, Compressor_Pressure_Level_Connect, Blower_Pressure_Connect, Blower_Airflow_Connect;
            public int DiffPressure_F1_Connect, DiffPressure_F2_Connect, PC_Temperature_Connect;
            public int Inertgas_Airflow_Connect;
        }

        public struct gAxisFeedback_Connect
        {
            public int Axes_Powered_Connect, Recoater_Homing_Done_Connect, RecoaterRight_Homing_Done_Connect, Z_Homing_Done_Connect;
            public int Z_BottomHomed_Connect, Disp_Homed_Connect, Reset_Done_Connect;
            public int AxisInError_Connect, ZenableError_Connect, RecoenableError_Connect, DispenableError_Connect, Disp_BottomHomed_Connect;
            public int Error_Ack_Done_Connect, Error_Reset_Done_Connect;
            public int Z_ReadPosition_Connect, R_ReadPosition_Connect, D_ReadPosition_Connect;
            public int Z_ReadTorque_Connect, R_ReadTorque_Connect, D_ReadTorque_Connect;
            public int Z_Motor_Temperature_Connect, R_Motor_Temperature_Connect, D_Motor_Temperature_Connect;
            public int ZaxisErrID_Connect, DispaxisErrID_Connect, RecoaxisErrID_Connect;
            public int Z_NcAxisError_Connect, R_NcAxisError_Connect, D_NcAxisError_Connect, Z_AxisStatus_Connect, D_AxisStatus_Connect, R_AxisStatus_Connect;
            public int Z_BB_Triggered_Connect, D_BB_Triggered_Connect, R_RH_Triggered_Connect, Z_TB_Triggered_Connect, D_TB_Triggered_Connect, R_LH_Triggered_Connect;
            public int All_Error_OK_Connect;
            public int All_Filtration_Valvs_OK_connect;
            public int Filter_1_Clogged_connect, Filter_2_Clogged_connect, PowderEmpty_connect;
            public int RFS_Flooding_ON_connect;
            public int PC_FloodingHP_ON_connect;
            public int PC_FloodingLP_ON_connect;

            public int ScannerCoolingFan_ON_connect;
            public int InflatableSeal_ON_connect;
            public int PC_O2Exhaust_ON_connect;
            public int PC_PressureExhaust_ON_connect;
            public int O2_Below_2_connect;
            public int Z_In_ReadyMode_connect;
            public int Reco_In_ReadyMode_connect;
            public int Disp_In_ReadyMode_connect;
            public int Selected_Powder_connect;
            public int Pc_Depressurized_connect;
            public int Filter_1_Clogging_Alert_connect, Filter_2_Clogging_Alert_connect, PC_Glove_Door_Closed_connect, PC_Main_Door_Closed_Connect;
            public int start_sintering_connect, Inert_gas_selection_not_done_connect, filter_selection_not_done_connect;
        }

        public struct gHmiControl_Connect
        {
            public int ZaxisHome_Connect, Z_JogPos_Connect, Z_JogNeg_Connect;
            public int Z_PJogbyPos_Connect, Z_NJogbyPos_Connect, StopAxis_Connect, Z_Halt_Connect, Z_Stop_Connect;
            public int DispHome_Connect, DispJogPos_Connect, DispJogNeg_Connect, DispPJog_by_Pos_Connect;
            public int DispNJog_by_Pos_Connect, StopAxisDisp_Connect, DispHalt_Connect, DispStop_Connect;
            public int RecoHome_Connect, RecoJogPos_Connect, RecoJogNeg_Connect, RecoLeftHome_Connect, RecoRightHome_Connect;
            public int RecoPJog_by_Pos_Connect, RecoNJog_by_Pos_Connect, StopAxisReco_Connect, RecoHalt_Connect, RecoStop_Connect;
            public int PCIllumination_Connect, PC_CoolingFan_Connect, ControlVoltageOn_Connect, HeaterOn_Connect, AxisRelease_Connect, ServAxisRelease_Connect, HomeAll_Connect;
            public int ArgonBottleOn_Connect, InertGasFlood_Connect, SievingUnit_InertGasFlood_Connect;
            public int Platform_Leveling_Connect, RFS_Flooding_On_Connect, All_Flooding_On_Connect;
            public int ServAll_Flooding_OFF_Connect, AckAxisError_Connect, DoorLock_Connect, StartPrint_Connect, StopPrint_Connect;
            public int Reset_All_Connect, Pause_Print_Connect, Resume_Print_Connect, Hard_Stop_Connect, CancelStart_Connect;
            public int Bypass_OxySafety_Connect, Drive_Reset_Connect, ManualLaserOn_Connect, BlowerOn_Connect, GloveDoorLock_Connect;
            public int Z_BB_To_BH_Connect, Z_TB_To_TH_Connect, R_RB_To_RH_Connect, R_LB_To_LH_Connect, D_BB_To_BH_Connect, D_TB_To_TH_Connect;
            public int PCflooding_At_HP_Connect, PCflooding_At_LP_Connect, ScannerAirSupplay_Connect, PC_O2_exhaustON_Connect;
            public int PC_Pressure_exhaustON_Connect, InflatableSealAirON_Connect, JobPreparation_Connect;
            public int OxLt2_Connect, OxLt5_Connect, OxLt17_Connect, OxLt19_Connect;
            public int Heater_ON_AfterBuild_Connect, Blower_ON_AfterBuild_Connect, Auto_Blower_Control_Connect;
            public int ADS_Build_TopLim_Connect, ADS_Build_BottomLim_Connect, ADS_Dispenser_TopLim_Connect, ADS_Dispenser_BottomLim_Connect, ADS_Recoater_LeftLim_Connect, ADS_Recoater_RightLim_Connect;
            public int PC_Depressurize_Connect, PowderCleaningValve_Connect;
            public int Single_Filter_Selection_Connect, Dual_Filter_Selection_Connect, Flooding_ON_AfterBuild_Connect;
            public int N2GasSelectedConnect, ArgonGasSelectedConnect;
            public int layer_execution_ended_Connect, layer_execution_started_Connect;
            public int Active_Configuration_Connect;

        }

        public struct gHmiParam_Connect
        {
            public int ZaxVelocity_Connect, DispVelocity_Connect, RecoVelocity_Connect, ZaxJogPos_Connect;
            public int DispJogPos_Connect, RecoJogPos_Connect, R_LoopDistance_Connect;
            public int Heater_Temp_Connect, PCpressureValue_Connect, PCoxyThresholdValue_Connect, TimeDelay_Connect, BlowerSpeed_Connect, SetOxygen_Connect;
            public int Z_TorqueLimit_Connect, R_TorqueLimit_Connect, D_TorqueLimit_Connect, PC_DoorThresholdValue_Connect;
            public int Ads_Build_TopLimPos_Connect, Ads_Build_BottomLimPos_Connect, Ads_Dispenser_TopLimPos_Connect, Ads_Dispenser_BottomLimPos_Connect, Ads_Recoater_LeftLimPos_Connect, Ads_Recoater_RightLimPos_Connect;
            public int SetPowderEmptyWarning_Connect, Z_BL_Compensation_Connect, Disp_BL_Compensation_Connect, Reco_BL_Compensation_Connect;
            public int Filter_Clogging_Pressure_Connect, Filter_Clogged_Pressure_Connect, Safe_DoorOpen_temp_Connect, Safe_DoorOpen_Oxy_Connect;
            public int PC_Temp_ThresholdValue_Connect, BlowerONlimit_Connect, BlowerOFFlimit_Connect, MaxVelocity_Connect, MinVelocity_Connect, RecoMaxVelocity_Connect, RecoSafeVelocity_Connect;
            public int Z_axisDevConnect, D_axisDevConnect, R_axisDevConnect;

        }

        public struct LoopParameters_Connect
        {
            public int PowderDosage_Connect, LayerStart_Connect, Leveling_Done_Connect, Layer_Thickness_Connect, Z_Velocity_Connect;
            public int D_Velocity_Connect, R_Velocity_Connect, RR_Velocity_Connect, Reco_LevelingVel_Connect, R_LoopDistance_Connect;
            public int Process_Aborted_Connect, Process_Paused_Connect, Reset_Done_Connect, CountDownValue_Connect, TimeUp_Connect, LogData_Connect, LayerEnd_Connect, Print_Stopped_Connect;
            public int Z_bufferDistance_Connect, D_bufferDistance_Connect, Selected_Powder_Connect;
            public int HMI_Closed_Connect, Loop_Conditions_Ok_Connect;
        }

        public struct IO_Feedback_Connect
        {
            public int DCsupply_OK_Connect, Dc_48vSupply_OK_Connect, ScannerSupply_OK_Connect, AxesFuseSupply_OK_Connect;
            public int AxesMainSupply_OK_Connect, SievingUnitSupply_OK_Connect;
            public int GloveDoorStatus_Connect, GloveDoorlatched_Connect, R_LeftLS_Connect, R_RightLS_Connect, R_LeftBackUpLS_Connect;
            public int R_RightBackUpLS_Connect, Disp_TopLS_Connect, Disp_BottomLS_Connect, Disp_BottomBackupLS_Connect, Disp_TopBackupLS_Connect;
            public int Z_TopLS_Connect, Z_BottomLS_Connect, Z_BottomBackupLS_Connect, Z_TopBackupLS_Connect;
            public int gDi_GloveDoorOpen_M_feedback_Connect, gDi_GloveDoorClosed_Connect, gDo_ScannerCompressedAir_Connect, gDo_EP_coolingFan_Connect;
            public int gDi_PC_Monitor_PS_Fuse_Connect, gDi_PneumaticValves_PS_Fuse_Connect, gDi_Sensors_PS_Fuse_Connect;
            public int gDi_LaserPSReady_Connect, gDi_LaserEmissionON_Connect, gDi_LaserIsInError_Connect;

            public int PLC_SIG_to_PC_Light_Connect, PLC_SIG_to_PLC_Ready_Connect, PLC_SIG_to_HeaterON_Connect, PLC_SIG_to_PC_DoorClose_Connect, PLC_SIG_to_GloveDoorOpen_Connect,
                       PLC_SIG_to_JobStart_Connect, PLC_SIG_to_Safe_BlowerON_Connect, PLC_SIG_to_ServiceAccessSwitchON_Connect, PLC_SIG_to_HighFloodingValveON_Connect, PLC_SIG_to_RFS_ValveON_Connect,
                       PLC_SIG_to_LowFloodingValveON_Connect, PLC_SIG_to_PCo2ExhaustON_Connect, PLC_SIG_to_PC_PressureExhaustON_Connect, PLC_SIG_to_ScannerComAirON_Connect, PLC_SIG_to_N2_External_SupplyON_Connect,
                       PLC_SIG_to_GreenLED_ON_Connect, PLC_SIG_to_YellowLED_ON_Connect, PLC_SIG_to_RedLED_ON_Connect, PLC_SIG_to_Buzzer_ON_Connect, PLC_SIG_to_Single_Filter_Selected_Connect,
                       PLC_SIG_to_Dual_Filter_Selected_Connect, PLC_SIG_to_Filter_1_Inlet_Open_Connect, PLC_SIG_to_Filter_1_Outlet_Open_Connect, PLC_SIG_to_Filter_2_Inlet_Open_Connect, PLC_SIG_to_Filter_2_Outlet_Open_Connect,
                       PLC_SIG_to_Single_Filter_Select_Connect, PLC_SIG_to_Control_Voltage_Out_OK_Connect, PLC_SIG_to_DoorLock_Out_OK_Connect, PLC_SIG_to_Heater_Out_OK_Connect, PLC_SIG_to_Laser_Out_OK_Connect,
                       PLC_SIG_to_Oxygen_Out_OK_Connect, PLC_SIG_to_InrtGas_Select_Connect;

            public int Filter_1_InletClosed_Connect, Filter_1_OutletClosed_Connect, Filter_2_InletClosed_Connect, Filter_2_OutletClosed_Connect, Filter1Selected_Connect, Filter2Selected_Connect, CollectorTank_1_Placed_Connect, CollectorTank_2_Placed_Connect,
                       PowerSupply_15VDC_1_ON_Connect, PowerSupply_15VDC_2_ON_Connect, Filter_1_Placed_Connect, Filter_2_Placed_Connect, CollectorTankfull_Connect, AirOutletFixed_Connect, FiltrationSupply_OK_Connect, LaserSupply_OK_Connect, LaserIs_Ready_Connect, LaserEmissionON_Connect,
                       LaserIsInError_Connect, PC_Monito_Scanner_PS_Fuse_Connect, PnematicValves_PS_Fuse_Connect, Sensors_PS_Fuse_Connect, ChillerSupply_OK_Connect, E_stop_Ch1_SIG_Connect, E_stop_Ch2_SIG_Connect, Control_Voltage_OFF_Connect, E_DoorLock_Ch1_Connect, E_DoorLock_Ch2_Connect,
                       Door_RFID_Ch1_Connect, Door_RFID_Ch2_Connect, Laser_RFID_Ch1_Connect, Laser_RFID_Ch2_Connect, EDM_Control_Voltage_Out_OK_Connect, EDM_DoorLock_Out_OK_Status_Connect, EDM_Oxygen_Out_OK_Status_Connect, EDM_Laser_Out_OK_Status_Connect, EDM_Heater_Out_OK_Status_Connect;
            public int Filter_1_InletOpen_Connect, Filter_2_InletOpen_Connect, Filter_2_OutletOpen_Connect, Filter_1_OutletOpen_Connect;

            public int ControlVoltageOnStatus_Connect, EP_DoorClosed_Connect;

            public int SafetyIsIN_Run_Connect;
        }
        public struct IOs_Connect
        {
            public int gDi_ScannerSupply_Ok_Connect, gDi_ControlVoltageIsOn_Connect, gDi_48vSupply_OK_Connect, gDi_Machine_Reboot_Connect, gDi_R_LeftLS_Connect, gDi_R_RightLS_Connect,
                gDi_R_LeftBackUp_Connect, gDi_R_RightBackUp_Connect, gDi_Disp_TopLS_Connect, gDi_Disp_BottomLS_Connect, gDi_Disp_BottomBackupLS_Connect, gDi_Disp_TopBackupLS_Connect, gDi_Z_TopLS_Connect;

            public int gDi_Z_BottomLS_Connect, gDi_Z_BottomBackupLS_Connect, gDi_Z_TopBackupLS_Connect, gDi_Filter_1_InletOpen_Connect, gDi_Filter_1_OutletOpen_Connect,
                gDi_Filter_2_InletOpen_Connect, gDi_Filter_2_OutletOpen_Connect, gDi_Filter1Selected_Connect, gDi_CollectorTankfull_Connect, gDi_AirOutletFixed_Connect,
                gDi_FiltrationSupply_ok_Connect, gDi_LaserSupply_ok_Connect, gDi_LaserPSReady_Connect, gDi_LaserEmissionON_Connect, gDi_LaserIsInError_Connect, gDi_PC_Monitor_PS_Fuse_Connect;

            public int gDi_PneumaticValves_PS_Fuse_Connect, gDi_Sensors_PS_Fuse_Connect, gDi_ChillerSupply_ok_Connect, gDi_Filter_1_InletClosed_Connect,
                       gDi_Filter_1_OutletClosed_Connect, gDi_Filter_2_InletClosed_Connect, gDi_Filter_2_OutletClosed_Connect, gDi_Dual_Filter_Selected_Connect,
                gDi_Collector_Tank_1_Placed_Connect, gDi_Collector_Tank_2_Placed_Connect, gDi_15VDC_PowerSupply_1_ON_Connect, gDi_15VDC_PowerSupply_2_ON_Connect,
                gDi_Filter_1_Placed_Connect, gDi_Filter_2_Placed_Connect, gDi_EP_DoorClosed_Connect;

            public int gDo_IlluminationOn_Connect, gDo_PLC_Ready_Connect, gDo_Laser_in_Ready_Connect, gDo_HeaterOn_Connect, gDo_ProgramResetted_Connect, gDo_PCDoor_Close_Connect,
                gDo_GloveDoor_Close_Connect, gDo_JobStart_Connect, gDo_Safe_Blower_ON_Connect, gDo_ServiceAxisSwitch_Connect, gDo_PCfloodingValve1HP_Connect, gDo_RFSFlooding_Connect,
                gDo_PCfloodingValve1LP_Connect;

            public int gDo_InertGasSelection_Connect, gDo_PCpressureExhaust_Connect, gDo_ScannerCompressedAir_Connect, gDo_InertGasFlooding_Connect,
                     gDo_LaserErrorReset_Connect, gDo_LED_Green_Connect, gDo_LED_Yellow_Connect, gDo_LED_Red_Connect, gDo_TL_Buzzer_Connect, gDo_Single_Filter_Selected_Connect,
                gDo_Dual_Filter_Selected_Connect, gDo_Filter_1_Inlet_Valve_Connect, gDo_Filter_1_Outlet_Valve_Connect, gDo_Filter_2_Inlet_Valve_Connect, gDo_Filter_2_Outlet_Valve_Connect,
                     gDo_Single_Filter_Selection_Valve_Connect;
        }

        public struct SafetyVariables_Connect
        {

            public int sDi_E_stop_Ch1_Status_Connect, sDi_E_stop_Ch2_Status_Connect, sDi_Control_Voltage_ON_Status_Connect, sDi_Control_Voltage_OFF_Status_Connect,
                    sDi_bE_Reset_Status_Connect, sDi_M_DoorLock_Ch2_Status_Connect, sDi_Door_RFID_Ch1_Status_Connect, sDi_Door_RFID_Ch2_Status_Connect, sDi_Laser_RFID_ch1_Status_Connect,
                    sDi_Laser_RFID_ch2_Status_Connect, sDi_Heart_Thermo_Safety_Switch_Status_Connect;

            public int EL3022_Oxygen_Sensor_1_Connect, EL3022_Oxygen_Sensor_2_Connect, EL3312_Heater_Thermocouple_1_Connect, EL3312_Heater_Thermocouple_2_Connect;

            public int sDi_EDM_Control_Voltage_Out_OK_Status_Connect, sDi_EDM_DoorLock_Out_OK_Status_Connect, sDi_EDM_Oxygen_Out_OK_Status_Connect, sDi_EDM_Laser_Out_OK_Status_Connect,
                    sDi_EDM_Heater_Out_OK_Status_Connect;

            public int sDo_Control_Voltage_Out_OK_Status_Connect, sDo_DoorLock_Out_OK_Status_Connect, sDo_Heater_Out_OK_Status_Connect, sDo_Laser_Out_OK_Status_Connect, sDo_Oxygen_Out_OK_Status_Connect;
        }
        public struct Error_Code_Variables_Connect
        {
            public int[] Error;
            public int[] Warning;

            public int Error1, Error2, Error3, Error4, Error5, Error6, Error7, Error8, Error9, Error10, Error11, Error12, Error13, Error14, Error15,
                       Error16, Error17, Error18, Error19, Error20, Error21, Error22, Error23, Error24, Error25, Error26, Error27, Error28, Error29,
                       Error30, Error31, Error32, Error33, Error34, Error35, Error36, Error37, Error38, Error39, Error40, Error41, Error45, Error59,
                       Error61, Error62, Error63, Error64, Error65, Error66, Error67, Error68, Error69, Error70, Error71, Error72, Error73, Error74,
                       Error75, Error77, Error48, Error60, Error78;
        }

        #endregion

        #region::Objects

        public gAg_SensorReadOut gAg_sensorReadOut = new gAg_SensorReadOut();

        public gAxisFeedback gaxisFeedback = new gAxisFeedback();

        public gHmiControl ghmiControl = new gHmiControl();

        public gHmiParam ghmiParam = new gHmiParam();

        public LoopParameters loopParameters = new LoopParameters();

        public IO_Feedback IO_feedback = new IO_Feedback();

        public Error_Code_Variables Error_code_variables = new Error_Code_Variables();

        public IOs Ios = new IOs();

        public SafetyVariables Safetyvariables = new SafetyVariables();

        public gHmiControlHandler ghmicontrolHandler = new gHmiControlHandler();

        public gHmiParamHandler ghmiparamHandler = new gHmiParamHandler();

        public LoopParametersHandler loopparametersHandler = new LoopParametersHandler();

        public gAg_SensorReadOut_Connect gAg_sensorReadOut_connect = new gAg_SensorReadOut_Connect();

        public gAxisFeedback_Connect gaxisFeedback_connect = new gAxisFeedback_Connect();

        public gHmiControl_Connect ghmiControl_connect = new gHmiControl_Connect();

        public gHmiParam_Connect ghmiParam_connect = new gHmiParam_Connect();

        public LoopParameters_Connect loopParameters_connect = new LoopParameters_Connect();

        public IO_Feedback_Connect IO_feedback_Connect = new IO_Feedback_Connect();

        public Error_Code_Variables_Connect Error_Code_variables_Connect = new Error_Code_Variables_Connect();

        public IOs_Connect Ios_Connect = new IOs_Connect();

        public SafetyVariables_Connect Safetyvariables_Connect = new SafetyVariables_Connect();


        #endregion

        #region::IPC_Connect

        public void CPUConnect()
        {
            try
            {
                Error_code_variables.Error = new string[100];
                Error_Code_variables_Connect.Error = new int[100];

                Error_code_variables.Warning = new string[100];
                Error_Code_variables_Connect.Warning = new int[100];

                tcClient = new TcAdsClient();


                datastream = new AdsStream(81);
                Adsreader = new BinaryReader(datastream, System.Text.Encoding.ASCII);

                tcClient.Connect(851);

                if (tcClient.IsConnected)
                {
                    tcClient.AdsNotification += new AdsNotificationEventHandler(tcClient_OnNotification);
                    VariableConnect();

                    #region::gAgSensorReadOutConnect

                    gAg_sensorReadOut_connect.Inertgas_Pressure_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Inertgas_Pressure", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.PC_Oxygen_Level_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.PC_Oxygen_Level", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.PC_Pressure_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.PC_Pressure", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Thermocouple_Reading_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Thermocouple_Reading", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Thermocouple_Reading_2_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Thermocouple_Reading_2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Filt_O2_Level_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Filt_O2_Level", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.ScannerTemperature_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.ScannerTemperature", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Blower_Pressure_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Blower_Pressure", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Blower_Airflow_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Blower_Airflow", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Compressor_Pressure_Level_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Compressor_Pressure_Level", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.DiffPressure_F1_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.DiffPressure_F1", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.DiffPressure_F2_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.DiffPressure_F2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.PC_Temperature_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.PC_Temperature", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gAg_sensorReadOut_connect.Inertgas_Airflow_Connect = tcClient.AddDeviceNotification("gAg_SensorReadOut.Inertgas_Airflow", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    #endregion

                    #region::gAxisFeedback_Connect

                    gaxisFeedback_connect.Axes_Powered_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Axes_Powered", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.AxisInError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.AxisInError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.DispaxisErrID_Connect = tcClient.AddDeviceNotification("gAxisFeedback.DispaxisErrID", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.DispenableError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.DispenableError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Disp_BottomHomed_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Disp_BottomHomed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Disp_Homed_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Disp_Homed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.D_Motor_Temperature_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Motor_Temperature[2]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.D_ReadPosition_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ReadPosition[2]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.D_ReadTorque_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ReadTorque[2]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Error_Ack_Done_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Error_Ack_Done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.RecoaterRight_Homing_Done_Connect = tcClient.AddDeviceNotification("gAxisFeedback.RecoaterRight_Homing_Done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Recoater_Homing_Done_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Recoater_Homing_Done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.RecoaxisErrID_Connect = tcClient.AddDeviceNotification("gAxisFeedback.RecoaxisErrID", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.RecoenableError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.RecoenableError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.R_Motor_Temperature_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Motor_Temperature[3]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.R_ReadPosition_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ReadPosition[3]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.R_ReadTorque_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ReadTorque[3]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.ZaxisErrID_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ZaxisErrID", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.ZenableError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ZenableError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_BottomHomed_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Z_BottomHomed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_Homing_Done_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Z_Homing_Done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_Motor_Temperature_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Motor_Temperature[1]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_ReadPosition_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ReadPosition[1]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_ReadTorque_Connect = tcClient.AddDeviceNotification("gAxisFeedback.ReadTorque[1]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    gaxisFeedback_connect.Z_NcAxisError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Z_NcAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.R_NcAxisError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.R_NcAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.D_NcAxisError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.D_NcAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_AxisStatus_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Z_AxisStatus", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.D_AxisStatus_Connect = tcClient.AddDeviceNotification("gAxisFeedback.D_AxisStatus", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.R_AxisStatus_Connect = tcClient.AddDeviceNotification("gAxisFeedback.R_AxisStatus", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Z_NcAxisError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.Z_NcAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.R_NcAxisError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.R_NcAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.D_NcAxisError_Connect = tcClient.AddDeviceNotification("gAxisFeedback.D_NcAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.All_Filtration_Valvs_OK_connect = tcClient.AddDeviceNotification("gAxisFeedback.All_Filtration_Valvs_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Filter_1_Clogged_connect = tcClient.AddDeviceNotification("gAxisFeedback.Filter_1_Clogged", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Filter_2_Clogged_connect = tcClient.AddDeviceNotification("gAxisFeedback.Filter_2_Clogged", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.PowderEmpty_connect = tcClient.AddDeviceNotification("gAxisFeedback.PowderEmpty", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    gaxisFeedback_connect.RFS_Flooding_ON_connect = tcClient.AddDeviceNotification("gAxisFeedback.RFS_Flooding_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.PC_FloodingHP_ON_connect = tcClient.AddDeviceNotification("gAxisFeedback.PC_FloodingHP_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.PC_FloodingLP_ON_connect = tcClient.AddDeviceNotification("gAxisFeedback.PC_FloodingLP_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    gaxisFeedback_connect.Z_In_ReadyMode_connect = tcClient.AddDeviceNotification("gAxisFeedback.Z_In_ReadyMode", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Reco_In_ReadyMode_connect = tcClient.AddDeviceNotification("gAxisFeedback.Reco_In_ReadyMode", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Disp_In_ReadyMode_connect = tcClient.AddDeviceNotification("gAxisFeedback.Disp_In_ReadyMode", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    gaxisFeedback_connect.Pc_Depressurized_connect = tcClient.AddDeviceNotification("gAxisFeedback.Pc_Depressurized", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Filter_1_Clogging_Alert_connect = tcClient.AddDeviceNotification("gAxisFeedback.Filter_1_Clogging_Alert", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Filter_2_Clogging_Alert_connect = tcClient.AddDeviceNotification("gAxisFeedback.Filter_2_Clogging_Alert", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.PC_Glove_Door_Closed_connect = tcClient.AddDeviceNotification("gAxisFeedback.PC_Glove_Door_Closed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.PC_Main_Door_Closed_Connect = tcClient.AddDeviceNotification("gAxisFeedback.PC_Main_Door_Closed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.start_sintering_connect = tcClient.AddDeviceNotification("gAxisFeedback.start_sintering", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.Inert_gas_selection_not_done_connect = tcClient.AddDeviceNotification("gAxisFeedback.Inert_gas_selection_not_done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    gaxisFeedback_connect.filter_selection_not_done_connect = tcClient.AddDeviceNotification("gAxisFeedback.filter_selection_not_done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    #endregion

                    #region::gHmiControl_Connect

                    ghmiControl_connect.Single_Filter_Selection_Connect = tcClient.AddDeviceNotification("gHmiControl.Single_Filter_Select", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Dual_Filter_Selection_Connect = tcClient.AddDeviceNotification("gHmiControl.Dual_Filter_Select", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiControl_connect.AckAxisError_Connect = tcClient.AddDeviceNotification("gHmiControl.AckAxisError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.All_Flooding_On_Connect = tcClient.AddDeviceNotification("gHmiControl.All_Flooding_On", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ArgonBottleOn_Connect = tcClient.AddDeviceNotification("gHmiControl.ArgonBottleOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.AxisRelease_Connect = tcClient.AddDeviceNotification("gHmiControl.AxisRelease", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.BlowerOn_Connect = tcClient.AddDeviceNotification("gHmiControl.BlowerOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Bypass_OxySafety_Connect = tcClient.AddDeviceNotification("gHmiControl.Bypass_OxySafety", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.CancelStart_Connect = tcClient.AddDeviceNotification("gHmiControl.CancelStart", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ControlVoltageOn_Connect = tcClient.AddDeviceNotification("gHmiControl.ControlVoltageOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispHalt_Connect = tcClient.AddDeviceNotification("gHmiControl.DispHalt", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispHome_Connect = tcClient.AddDeviceNotification("gHmiControl.DispHome", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispJogNeg_Connect = tcClient.AddDeviceNotification("gHmiControl.DispJogNeg", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispJogPos_Connect = tcClient.AddDeviceNotification("gHmiControl.DispJogPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispNJog_by_Pos_Connect = tcClient.AddDeviceNotification("gHmiControl.DispNJog_by_Pos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispPJog_by_Pos_Connect = tcClient.AddDeviceNotification("gHmiControl.DispPJog_by_Pos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DispStop_Connect = tcClient.AddDeviceNotification("gHmiControl.DispStop", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.DoorLock_Connect = tcClient.AddDeviceNotification("gHmiControl.DoorLock", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Drive_Reset_Connect = tcClient.AddDeviceNotification("gHmiControl.Drive_Reset", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Hard_Stop_Connect = tcClient.AddDeviceNotification("gHmiControl.Hard_Stop", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.HeaterOn_Connect = tcClient.AddDeviceNotification("gHmiControl.HeaterOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.InertGasFlood_Connect = tcClient.AddDeviceNotification("gHmiControl.InertGasFlood", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ManualLaserOn_Connect = tcClient.AddDeviceNotification("gHmiControl.ManualLaserOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Pause_Print_Connect = tcClient.AddDeviceNotification("gHmiControl.Pause_Print", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PCIllumination_Connect = tcClient.AddDeviceNotification("gHmiControl.PCIllumination", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PC_CoolingFan_Connect = tcClient.AddDeviceNotification("gHmiControl.PC_CoolingFan", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Platform_Leveling_Connect = tcClient.AddDeviceNotification("gHmiControl.Platform_Leveling", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoHalt_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoHalt", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoLeftHome_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoLeftHome", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoRightHome_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoRightHome", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoJogNeg_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoJogNeg", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoJogPos_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoJogPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoNJog_by_Pos_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoNJog_by_Pos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoPJog_by_Pos_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoPJog_by_Pos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RecoStop_Connect = tcClient.AddDeviceNotification("gHmiControl.RecoStop", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Reset_All_Connect = tcClient.AddDeviceNotification("gHmiControl.Reset_All", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Resume_Print_Connect = tcClient.AddDeviceNotification("gHmiControl.Resume_Print", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.RFS_Flooding_On_Connect = tcClient.AddDeviceNotification("gHmiControl.RFS_Flooding_On", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ServAll_Flooding_OFF_Connect = tcClient.AddDeviceNotification("gHmiControl.ServAll_Flooding_OFF", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ServAxisRelease_Connect = tcClient.AddDeviceNotification("gHmiControl.ServAxisRelease", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.SievingUnit_InertGasFlood_Connect = tcClient.AddDeviceNotification("gHmiControl.SievingUnit_InertGasFlood", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.StartPrint_Connect = tcClient.AddDeviceNotification("gHmiControl.Start_Print", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.StopAxisDisp_Connect = tcClient.AddDeviceNotification("gHmiControl.StopAxisDisp", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.StopAxisReco_Connect = tcClient.AddDeviceNotification("gHmiControl.StopAxisReco", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.StopAxis_Connect = tcClient.AddDeviceNotification("gHmiControl.StopAxis", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.StopPrint_Connect = tcClient.AddDeviceNotification("gHmiControl.StopPrint", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ZaxisHome_Connect = tcClient.AddDeviceNotification("gHmiControl.ZaxisHome", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_BB_To_BH_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_BB_To_BH", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_Halt_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_Halt", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_JogNeg_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_JogNeg", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_JogPos_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_JogPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_NJogbyPos_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_NJogbyPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_PJogbyPos_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_PJogbyPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_Stop_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_Stop", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Z_TB_To_TH_Connect = tcClient.AddDeviceNotification("gHmiControl.Z_TB_To_TH", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.HomeAll_Connect = tcClient.AddDeviceNotification("gHmiControl.HomeAll", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.GloveDoorLock_Connect = tcClient.AddDeviceNotification("gHmiControl.GloveDoorLock", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiControl_connect.R_RB_To_RH_Connect = tcClient.AddDeviceNotification("gHmiControl.R_RB_To_RH", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.R_LB_To_LH_Connect = tcClient.AddDeviceNotification("gHmiControl.R_LB_To_LH", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.D_BB_To_BH_Connect = tcClient.AddDeviceNotification("gHmiControl.D_BB_To_BH", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.D_TB_To_TH_Connect = tcClient.AddDeviceNotification("gHmiControl.D_TB_To_TH", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiControl_connect.PCflooding_At_HP_Connect = tcClient.AddDeviceNotification("gHmiControl.PCflooding_At_HP", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PCflooding_At_LP_Connect = tcClient.AddDeviceNotification("gHmiControl.PCflooding_At_LP", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //   ghmiControl_connect.ScannerAirSupplay_Connect = tcClient.AddDeviceNotification("gHmiControl.ScannerAirSupplay", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PC_O2_exhaustON_Connect = tcClient.AddDeviceNotification("gHmiControl.PC_O2_exhaustON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PC_Pressure_exhaustON_Connect = tcClient.AddDeviceNotification("gHmiControl.PC_Pressure_exhaustON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.InflatableSealAirON_Connect = tcClient.AddDeviceNotification("gHmiControl.InflatableSealAirON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.JobPreparation_Connect = tcClient.AddDeviceNotification("gHmiControl.JobPreparation", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.OxLt2_Connect = tcClient.AddDeviceNotification("gHmiControl.OxLt2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.OxLt5_Connect = tcClient.AddDeviceNotification("gHmiControl.OxLt5", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.OxLt17_Connect = tcClient.AddDeviceNotification("gHmiControl.OxLt17", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.OxLt19_Connect = tcClient.AddDeviceNotification("gHmiControl.OxLt19", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Heater_ON_AfterBuild_Connect = tcClient.AddDeviceNotification("gHmiControl.Heater_ON_AfterBuild", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Blower_ON_AfterBuild_Connect = tcClient.AddDeviceNotification("gHmiControl.Blower_ON_AfterBuild", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Flooding_ON_AfterBuild_Connect = tcClient.AddDeviceNotification("gHmiControl.Flooding_ON_AfterBuild", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.Auto_Blower_Control_Connect = tcClient.AddDeviceNotification("gHmiControl.Auto_Blower_Control", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiControl_connect.ADS_Build_TopLim_Connect = tcClient.AddDeviceNotification("gHmiControl.ADS_Build_TopLim", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ADS_Build_BottomLim_Connect = tcClient.AddDeviceNotification("gHmiControl.ADS_Build_BottomLim", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ADS_Dispenser_TopLim_Connect = tcClient.AddDeviceNotification("gHmiControl.ADS_Dispenser_TopLim", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ADS_Dispenser_BottomLim_Connect = tcClient.AddDeviceNotification("gHmiControl.ADS_Dispenser_BottomLim", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ADS_Recoater_LeftLim_Connect = tcClient.AddDeviceNotification("gHmiControl.ADS_Recoater_LeftLim", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ADS_Recoater_RightLim_Connect = tcClient.AddDeviceNotification("gHmiControl.ADS_Recoater_RightLim", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PC_Depressurize_Connect = tcClient.AddDeviceNotification("gHmiControl.Pc_Depressurize", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.PowderCleaningValve_Connect = tcClient.AddDeviceNotification("gHmiControl.PowderCleaningValve", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiControl_connect.N2GasSelectedConnect = tcClient.AddDeviceNotification("gHmiControl.N2GasSelected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.ArgonGasSelectedConnect = tcClient.AddDeviceNotification("gHmiControl.ArgonGasSelected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.layer_execution_ended_Connect = tcClient.AddDeviceNotification("gHmiControl.layer_execution_ended", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiControl_connect.layer_execution_started_Connect = tcClient.AddDeviceNotification("gHmiControl.layer_execution_started", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiControl_connect.Active_Configuration_Connect = tcClient.AddDeviceNotification("gHmiControl.ActiveConfiguration", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    #endregion

                    #region::gHmiParam_Connect

                    ghmiParam_connect.BlowerSpeed_Connect = tcClient.AddDeviceNotification("gHmiParam.BlowerSpeed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.DispJogPos_Connect = tcClient.AddDeviceNotification("gHmiParam.DispJogPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.DispVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.DispVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Heater_Temp_Connect = tcClient.AddDeviceNotification("gHmiParam.Heater_Temp", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.PCoxyThresholdValue_Connect = tcClient.AddDeviceNotification("gHmiParam.PCoxyThresholdValue", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.PCpressureValue_Connect = tcClient.AddDeviceNotification("gHmiParam.PCpressureValue", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.RecoJogPos_Connect = tcClient.AddDeviceNotification("gHmiParam.RecoJogPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.RecoVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.RecoVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.SetOxygen_Connect = tcClient.AddDeviceNotification("gHmiParam.SetOxygen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.TimeDelay_Connect = tcClient.AddDeviceNotification("gHmiParam.TimeDelay", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.ZaxJogPos_Connect = tcClient.AddDeviceNotification("gHmiParam.ZaxJogPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.ZaxVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.ZaxVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Z_TorqueLimit_Connect = tcClient.AddDeviceNotification("gHmiParam.Z_TorqueLimit", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.R_TorqueLimit_Connect = tcClient.AddDeviceNotification("gHmiParam.R_TorqueLimit", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.D_TorqueLimit_Connect = tcClient.AddDeviceNotification("gHmiParam.D_TorqueLimit", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Ads_Build_TopLimPos_Connect = tcClient.AddDeviceNotification("gHmiParam.Ads_Build_TopLimPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Ads_Build_BottomLimPos_Connect = tcClient.AddDeviceNotification("gHmiParam.Ads_Build_BottomLimPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Ads_Dispenser_TopLimPos_Connect = tcClient.AddDeviceNotification("gHmiParam.Ads_Dispenser_TopLimPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Ads_Dispenser_BottomLimPos_Connect = tcClient.AddDeviceNotification("gHmiParam.Ads_Dispenser_BottomLimPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Ads_Recoater_LeftLimPos_Connect = tcClient.AddDeviceNotification("gHmiParam.Ads_Recoater_LeftLimPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Ads_Recoater_LeftLimPos_Connect = tcClient.AddDeviceNotification("gHmiParam.Ads_Recoater_LeftLimPos", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.SetPowderEmptyWarning_Connect = tcClient.AddDeviceNotification("gHmiParam.SetPowderEmptyWarning", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Z_BL_Compensation_Connect = tcClient.AddDeviceNotification("gHmiParam.Z_BL_Compensation", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Disp_BL_Compensation_Connect = tcClient.AddDeviceNotification("gHmiParam.Disp_BL_Compensation", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Reco_BL_Compensation_Connect = tcClient.AddDeviceNotification("gHmiParam.Reco_BL_Compensation", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    ghmiParam_connect.Filter_Clogging_Pressure_Connect = tcClient.AddDeviceNotification("gHmiParam.Filter_Clogging_Pressure", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Filter_Clogged_Pressure_Connect = tcClient.AddDeviceNotification("gHmiParam.Filter_Clogged_Pressure", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Safe_DoorOpen_temp_Connect = tcClient.AddDeviceNotification("gHmiParam.Safe_DoorOpen_temp", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Safe_DoorOpen_Oxy_Connect = tcClient.AddDeviceNotification("gHmiParam.Safe_DoorOpen_Oxy", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.PCpressureValue_Connect = tcClient.AddDeviceNotification("gHmiParam.PCpressureValue", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.PC_Temp_ThresholdValue_Connect = tcClient.AddDeviceNotification("gHmiParam.PC_Temp_ThresholdValue", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.BlowerONlimit_Connect = tcClient.AddDeviceNotification("gHmiParam.BlowerONlimit", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.BlowerOFFlimit_Connect = tcClient.AddDeviceNotification("gHmiParam.BlowerOFFlimit", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.MaxVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.MaxVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.MinVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.MinVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.RecoMaxVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.RecoMaxVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.RecoSafeVelocity_Connect = tcClient.AddDeviceNotification("gHmiParam.RecoSafeVelocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.Z_axisDevConnect = tcClient.AddDeviceNotification("gHmiParam.Z_axisDev", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.D_axisDevConnect = tcClient.AddDeviceNotification("gHmiParam.D_axisDev", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    ghmiParam_connect.R_axisDevConnect = tcClient.AddDeviceNotification("gHmiParam.R_axisDev", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    #endregion

                    #region::LoopParameters_Connect

                    loopParameters_connect.CountDownValue_Connect = tcClient.AddDeviceNotification("Loop_Parameters.CountDownValue", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.D_Velocity_Connect = tcClient.AddDeviceNotification("Loop_Parameters.D_Velocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.LayerEnd_Connect = tcClient.AddDeviceNotification("Loop_Parameters.LayerEnd", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.LayerStart_Connect = tcClient.AddDeviceNotification("Loop_Parameters.LayerStart", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Layer_Thickness_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Layer_Thickness", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Leveling_Done_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Leveling_Done", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.LogData_Connect = tcClient.AddDeviceNotification("Loop_Parameters.LogData", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.PowderDosage_Connect = tcClient.AddDeviceNotification("Loop_Parameters.PowderDosage", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Process_Aborted_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Process_Aborted", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Process_Paused_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Process_Paused", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Reco_LevelingVel_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Reco_LevelingVel", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.RR_Velocity_Connect = tcClient.AddDeviceNotification("Loop_Parameters.RR_Velocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.R_Velocity_Connect = tcClient.AddDeviceNotification("Loop_Parameters.R_Velocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.TimeUp_Connect = tcClient.AddDeviceNotification("Loop_Parameters.TimeUp", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Z_Velocity_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Z_Velocity", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.R_LoopDistance_Connect = tcClient.AddDeviceNotification("Loop_Parameters.R_LoopDistance", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Print_Stopped_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Print_Stopped", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Z_bufferDistance_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Z_bufferDistance", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.D_bufferDistance_Connect = tcClient.AddDeviceNotification("Loop_Parameters.D_bufferDistance", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Selected_Powder_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Selected_Powder", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.HMI_Closed_Connect = tcClient.AddDeviceNotification("Loop_Parameters.HMI_Closed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    loopParameters_connect.Loop_Conditions_Ok_Connect = tcClient.AddDeviceNotification("Loop_Parameters.Loop_Conditions_Ok", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    #endregion

                    #region::IO_Feedback_Connect

                    IO_feedback_Connect.AirOutletFixed_Connect = tcClient.AddDeviceNotification("IO_Feedback.AirOutletFixed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.ChillerSupply_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.ChillerSupply_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.CollectorTankfull_Connect = tcClient.AddDeviceNotification("IO_Feedback.CollectorTankfull", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Dc_48vSupply_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.Dc_48vSupply_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Disp_BottomBackupLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Disp_BottomBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Disp_BottomLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Disp_BottomLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Disp_TopBackupLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Disp_TopBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Disp_TopLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Disp_TopLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter1Selected_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter1Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_2_OutletClosed_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_2_OutletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter2Selected_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter2Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_1_InletClosed_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_1_InletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_1_OutletClosed_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_1_OutletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_2_InletClosed_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_2_InletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.FiltrationSupply_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.FiltrationSupply_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.LaserSupply_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.LaserSupply_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.R_LeftBackUpLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.R_LeftBackUpLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.R_LeftLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.R_LeftLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.R_RightBackUpLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.R_RightBackUpLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.R_RightLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.R_RightLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.ScannerSupply_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.ScannerSupply_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Z_BottomBackupLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Z_BottomBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Z_BottomLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Z_BottomLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Z_TopBackupLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Z_TopBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Z_TopLS_Connect = tcClient.AddDeviceNotification("IO_Feedback.Z_TopLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    IO_feedback_Connect.gDi_GloveDoorOpen_M_feedback_Connect = tcClient.AddDeviceNotification("IO_Feedback.GloveDoor_M_Feedback", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_GloveDoorClosed_Connect = tcClient.AddDeviceNotification("IO_Feedback.GloveDoor_Closed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_PC_Monitor_PS_Fuse_Connect = tcClient.AddDeviceNotification("IO_Feedback.PC_Monito_Scanner_PS_Fuse", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_PneumaticValves_PS_Fuse_Connect = tcClient.AddDeviceNotification("IO_Feedback.PnematicValves_PS_Fuse", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_Sensors_PS_Fuse_Connect = tcClient.AddDeviceNotification("IO_Feedback.Sensors_PS_Fuse", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_LaserPSReady_Connect = tcClient.AddDeviceNotification("IO_Feedback.LaserIs_Ready", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_LaserEmissionON_Connect = tcClient.AddDeviceNotification("IO_Feedback.LaserEmissionON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.gDi_LaserIsInError_Connect = tcClient.AddDeviceNotification("IO_Feedback.LaserIsInError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    #region::9th machine changes

                    IO_feedback_Connect.PLC_SIG_to_PC_Light_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_PC_Light", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_PLC_Ready_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_PLC_Ready", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_HeaterON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_HeaterON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_PC_DoorClose_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_PC_DoorClose", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_GloveDoorOpen_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_GloveDoorOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_JobStart_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_JobStart", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    IO_feedback_Connect.PLC_SIG_to_Safe_BlowerON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Safe_BlowerON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_ServiceAccessSwitchON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_ServiceAccessSwitchON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_HighFloodingValveON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_HighFloodingValveON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_RFS_ValveON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_RFS_ValveON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_LowFloodingValveON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_LowFloodingValveON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_PCo2ExhaustON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_PCo2ExhaustON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_PC_PressureExhaustON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_PC_PressureExhaustON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_ScannerComAirON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_ScannerComAirON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    IO_feedback_Connect.PLC_SIG_to_N2_External_SupplyON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_N2_External_SupplyON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_GreenLED_ON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_GreenLED_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_YellowLED_ON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_YellowLED_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_RedLED_ON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_RedLED_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Buzzer_ON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Buzzer_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Single_Filter_Selected_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Single_Filter_Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Dual_Filter_Selected_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Dual_Filter_Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Filter_1_Inlet_Open_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Filter_1_Inlet_Open", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Filter_1_Outlet_Open_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Filter_1_Outlet_Open", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Filter_2_Inlet_Open_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Filter_2_Inlet_Open", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    IO_feedback_Connect.PLC_SIG_to_Filter_2_Outlet_Open_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Filter_2_Outlet_Open", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Single_Filter_Select_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Single_Filter_Select", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Control_Voltage_Out_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Control_Voltage_Out_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_DoorLock_Out_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_DoorLock_Out_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Heater_Out_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Heater_Out_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Laser_Out_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Laser_Out_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_Oxygen_Out_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_Oxygen_Out_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PLC_SIG_to_InrtGas_Select_Connect = tcClient.AddDeviceNotification("IO_Feedback.PLC_SIG_to_InrtGas_Select", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    IO_feedback_Connect.Filter_1_InletOpen_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_1_InletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_1_OutletOpen_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_1_OutletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_2_InletOpen_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_2_InletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_2_OutletOpen_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_2_OutletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.CollectorTank_1_Placed_Connect = tcClient.AddDeviceNotification("IO_Feedback.CollectorTank_1_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.CollectorTank_2_Placed_Connect = tcClient.AddDeviceNotification("IO_Feedback.CollectorTank_2_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_1_Placed_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_1_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Filter_2_Placed_Connect = tcClient.AddDeviceNotification("IO_Feedback.Filter_2_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.ControlVoltageOnStatus_Connect = tcClient.AddDeviceNotification("IO_Feedback.ControlVoltageIsOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.EP_DoorClosed_Connect = tcClient.AddDeviceNotification("IO_Feedback.EP_DoorClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.SafetyIsIN_Run_Connect = tcClient.AddDeviceNotification("IO_Feedback.SafetyIsIN_Run", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    IO_feedback_Connect.PowerSupply_15VDC_1_ON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PowerSupply_15VDC_1_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.PowerSupply_15VDC_2_ON_Connect = tcClient.AddDeviceNotification("IO_Feedback.PowerSupply_15VDC_2_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    IO_feedback_Connect.E_stop_Ch1_SIG_Connect = tcClient.AddDeviceNotification("IO_Feedback.E_stop_Ch1_SIG", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.E_stop_Ch2_SIG_Connect = tcClient.AddDeviceNotification("IO_Feedback.E_stop_Ch2_SIG", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Control_Voltage_OFF_Connect = tcClient.AddDeviceNotification("IO_Feedback.Control_Voltage_OFF", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.E_DoorLock_Ch1_Connect = tcClient.AddDeviceNotification("IO_Feedback.E_DoorLock_Ch1", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.E_DoorLock_Ch2_Connect = tcClient.AddDeviceNotification("IO_Feedback.E_DoorLock_Ch2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Door_RFID_Ch1_Connect = tcClient.AddDeviceNotification("IO_Feedback.Door_RFID_Ch1", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Door_RFID_Ch2_Connect = tcClient.AddDeviceNotification("IO_Feedback.Door_RFID_Ch2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Laser_RFID_Ch1_Connect = tcClient.AddDeviceNotification("IO_Feedback.Laser_RFID_Ch1", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.Laser_RFID_Ch2_Connect = tcClient.AddDeviceNotification("IO_Feedback.Laser_RFID_Ch2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.EDM_Control_Voltage_Out_OK_Connect = tcClient.AddDeviceNotification("IO_Feedback.EDM_Control_Voltage_Out_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.EDM_DoorLock_Out_OK_Status_Connect = tcClient.AddDeviceNotification("IO_Feedback.EDM_DoorLock_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.EDM_Oxygen_Out_OK_Status_Connect = tcClient.AddDeviceNotification("IO_Feedback.EDM_Oxygen_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.EDM_Laser_Out_OK_Status_Connect = tcClient.AddDeviceNotification("IO_Feedback.EDM_Laser_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    IO_feedback_Connect.EDM_Heater_Out_OK_Status_Connect = tcClient.AddDeviceNotification("IO_Feedback.EDM_Heater_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    #endregion

                    #endregion
                    #region IOs_Connect
                    Ios_Connect.gDi_ScannerSupply_Ok_Connect = tcClient.AddDeviceNotification("IOs.gDi_ScannerSupply_Ok", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_ControlVoltageIsOn_Connect = tcClient.AddDeviceNotification("IOs.gDi_ControlVoltageIsOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_48vSupply_OK_Connect = tcClient.AddDeviceNotification("IOs.gDi_48vSupply_OK", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Machine_Reboot_Connect = tcClient.AddDeviceNotification("IOs.gDi_Machine_Reboot", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_R_LeftLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_R_LeftLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_R_RightLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_R_RightLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_R_LeftBackUp_Connect = tcClient.AddDeviceNotification("IOs.gDi_R_LeftBackUp", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_R_RightBackUp_Connect = tcClient.AddDeviceNotification("IOs.gDi_R_RightBackUp", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Disp_TopLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Disp_TopLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Disp_BottomLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Disp_BottomLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Disp_BottomBackupLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Disp_BottomBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Disp_TopBackupLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Disp_TopBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Z_TopLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Z_TopLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    Ios_Connect.gDi_Z_BottomLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Z_BottomLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Z_BottomBackupLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Z_BottomBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Z_TopBackupLS_Connect = tcClient.AddDeviceNotification("IOs.gDi_Z_TopBackupLS", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_1_InletOpen_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_1_InletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_1_OutletOpen_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_1_OutletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_2_InletOpen_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_2_InletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_2_OutletOpen_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_2_OutletOpen", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter1Selected_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter1Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_CollectorTankfull_Connect = tcClient.AddDeviceNotification("IOs.gDi_CollectorTankfull", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_AirOutletFixed_Connect = tcClient.AddDeviceNotification("IOs.gDi_AirOutletFixed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_FiltrationSupply_ok_Connect = tcClient.AddDeviceNotification("IOs.gDi_FiltrationSupply_ok", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_LaserSupply_ok_Connect = tcClient.AddDeviceNotification("IOs.gDi_LaserSupply_ok", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_LaserPSReady_Connect = tcClient.AddDeviceNotification("IOs.gDi_LaserPSReady", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_LaserEmissionON_Connect = tcClient.AddDeviceNotification("IOs.gDi_LaserEmissionON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_LaserIsInError_Connect = tcClient.AddDeviceNotification("IOs.gDi_LaserIsInError", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_PC_Monitor_PS_Fuse_Connect = tcClient.AddDeviceNotification("IOs.gDi_PC_Monitor_PS_Fuse", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Ios_Connect.gDi_PneumaticValves_PS_Fuse_Connect = tcClient.AddDeviceNotification("IOs.gDi_PneumaticValves_PS_Fuse", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Sensors_PS_Fuse_Connect = tcClient.AddDeviceNotification("IOs.gDi_Sensors_PS_Fuse", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_ChillerSupply_ok_Connect = tcClient.AddDeviceNotification("IOs.gDi_ChillerSupply_ok", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_1_InletClosed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_1_InletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_1_OutletClosed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_1_OutletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_2_InletClosed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_2_InletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_2_OutletClosed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_2_OutletClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Dual_Filter_Selected_Connect = tcClient.AddDeviceNotification("IOs.gDi_Dual_Filter_Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Collector_Tank_1_Placed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Collector_Tank_1_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Collector_Tank_2_Placed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Collector_Tank_2_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_15VDC_PowerSupply_1_ON_Connect = tcClient.AddDeviceNotification("IOs.gDi_15VDC_PowerSupply_1_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_15VDC_PowerSupply_2_ON_Connect = tcClient.AddDeviceNotification("IOs.gDi_15VDC_PowerSupply_2_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_1_Placed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_1_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_Filter_2_Placed_Connect = tcClient.AddDeviceNotification("IOs.gDi_Filter_2_Placed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDi_EP_DoorClosed_Connect = tcClient.AddDeviceNotification("IOs.gDi_EP_DoorClosed", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Ios_Connect.gDo_IlluminationOn_Connect = tcClient.AddDeviceNotification("IOs.gDo_IlluminationOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_PLC_Ready_Connect = tcClient.AddDeviceNotification("IOs.gDo_PLC_Ready", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Laser_in_Ready_Connect = tcClient.AddDeviceNotification("IOs.gDo_Laser_in_Ready", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_HeaterOn_Connect = tcClient.AddDeviceNotification("IOs.gDo_HeaterOn", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_ProgramResetted_Connect = tcClient.AddDeviceNotification("IOs.gDo_ProgramResetted", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_PCDoor_Close_Connect = tcClient.AddDeviceNotification("IOs.gDo_PCDoor_Close", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_GloveDoor_Close_Connect = tcClient.AddDeviceNotification("IOs.gDo_GloveDoor_Close", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_JobStart_Connect = tcClient.AddDeviceNotification("IOs.gDo_JobStart", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Safe_Blower_ON_Connect = tcClient.AddDeviceNotification("IOs.gDo_Safe_Blower_ON", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_ServiceAxisSwitch_Connect = tcClient.AddDeviceNotification("IOs.gDo_ServiceAxisSwitch", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_PCfloodingValve1HP_Connect = tcClient.AddDeviceNotification("IOs.gDo_PCfloodingValve1HP", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_RFSFlooding_Connect = tcClient.AddDeviceNotification("IOs.gDo_RFSFlooding", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_PCfloodingValve1LP_Connect = tcClient.AddDeviceNotification("IOs.gDo_PCfloodingValve1LP", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Ios_Connect.gDo_InertGasSelection_Connect = tcClient.AddDeviceNotification("IOs.gDo_InertGasSelection", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_PCpressureExhaust_Connect = tcClient.AddDeviceNotification("IOs.gDo_PCpressureExhaust", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_ScannerCompressedAir_Connect = tcClient.AddDeviceNotification("IOs.gDo_ScannerCompressedAir", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_InertGasFlooding_Connect = tcClient.AddDeviceNotification("IOs.gDo_InertGasFlooding", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_LaserErrorReset_Connect = tcClient.AddDeviceNotification("IOs.gDo_LaserErrorReset", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_LED_Green_Connect = tcClient.AddDeviceNotification("IOs.gDo_LED_Green", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_LED_Yellow_Connect = tcClient.AddDeviceNotification("IOs.gDo_LED_Yellow", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_LED_Red_Connect = tcClient.AddDeviceNotification("IOs.gDo_LED_Red", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_TL_Buzzer_Connect = tcClient.AddDeviceNotification("IOs.gDo_TL_Buzzer", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Single_Filter_Selected_Connect = tcClient.AddDeviceNotification("IOs.gDo_Single_Filter_Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Dual_Filter_Selected_Connect = tcClient.AddDeviceNotification("IOs.gDo_Dual_Filter_Selected", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Filter_1_Inlet_Valve_Connect = tcClient.AddDeviceNotification("IOs.gDo_Filter_1_Inlet_Valve", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Filter_1_Outlet_Valve_Connect = tcClient.AddDeviceNotification("IOs.gDo_Filter_1_Outlet_Valve", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Filter_2_Inlet_Valve_Connect = tcClient.AddDeviceNotification("IOs.gDo_Filter_2_Inlet_Valve", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Filter_2_Outlet_Valve_Connect = tcClient.AddDeviceNotification("IOs.gDo_Filter_2_Outlet_Valve", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Ios_Connect.gDo_Single_Filter_Selection_Valve_Connect = tcClient.AddDeviceNotification("IOs.gDo_Single_Filter_Selection_Valve", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);




                    #endregion
                    #region
                    Safetyvariables_Connect.sDi_E_stop_Ch1_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_E_stop_Ch1_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_E_stop_Ch2_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_E_stop_Ch2_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Control_Voltage_ON_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Control_Voltage_ON_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Control_Voltage_OFF_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Control_Voltage_OFF_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_bE_Reset_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_bE_Reset_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_M_DoorLock_Ch2_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_M_DoorLock_Ch2_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Door_RFID_Ch1_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Door_RFID_Ch1_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Door_RFID_Ch2_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Door_RFID_Ch2_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Laser_RFID_ch1_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Laser_RFID_ch1_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Laser_RFID_ch2_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Laser_RFID_ch2_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_Heart_Thermo_Safety_Switch_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_Heart_Thermo_Safety_Switch_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Safetyvariables_Connect.EL3022_Oxygen_Sensor_1_Connect = tcClient.AddDeviceNotification("SafetyVariables.EL3022_Oxygen_Sensor_1", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.EL3022_Oxygen_Sensor_2_Connect = tcClient.AddDeviceNotification("SafetyVariables.EL3022_Oxygen_Sensor_2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.EL3312_Heater_Thermocouple_1_Connect = tcClient.AddDeviceNotification("SafetyVariables.EL3312_Heater_Thermocouple_1", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.EL3312_Heater_Thermocouple_2_Connect = tcClient.AddDeviceNotification("SafetyVariables.EL3312_Heater_Thermocouple_2", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Safetyvariables_Connect.sDi_EDM_Control_Voltage_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_EDM_Control_Voltage_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_EDM_DoorLock_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_EDM_DoorLock_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_EDM_Oxygen_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_EDM_Oxygen_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_EDM_Laser_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_EDM_Laser_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDi_EDM_Heater_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDi_EDM_Heater_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Safetyvariables_Connect.sDo_Control_Voltage_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDo_Control_Voltage_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDo_DoorLock_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDo_DoorLock_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDo_Heater_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDo_Heater_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDo_Laser_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDo_Laser_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Safetyvariables_Connect.sDo_Oxygen_Out_OK_Status_Connect = tcClient.AddDeviceNotification("SafetyVariables.sDo_Oxygen_Out_OK_Status", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    #endregion
                    #region Error_Code_Variables_Connect


                    Error_Code_variables_Connect.Error[1] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[1]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[2] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[2]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[3] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[3]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[4] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[4]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[5] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[5]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[6] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[6]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[7] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[7]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[8] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[8]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[9] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[9]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[10] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[10]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[11] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[11]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[12] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[12]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[13] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[13]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[14] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[14]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[15] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[15]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[16] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[16]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[17] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[17]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[18] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[18]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[19] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[19]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[20] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[20]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[21] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[21]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[22] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[22]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[23] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[23]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[24] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[24]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[25] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[25]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[26] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[26]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[27] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[27]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[28] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[28]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[29] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[29]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[30] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[30]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);

                    Error_Code_variables_Connect.Error[31] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[31]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[32] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[32]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[33] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[33]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[34] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[34]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[35] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[35]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[36] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[36]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[37] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[37]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[38] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[38]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[39] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[39]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[40] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[40]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[41] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[41]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[42] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[42]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[43] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[43]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[44] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[44]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[45] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[45]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[46] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[46]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[47] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[47]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[48] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[48]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[49] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[49]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[50] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[50]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[51] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[51]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[52] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[52]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[53] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[53]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[54] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[54]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[55] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[55]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[56] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[56]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[57] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[57]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[58] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[58]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[59] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[59]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[60] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[60]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[61] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[61]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[62] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[62]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[63] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[63]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[64] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[64]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[65] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[65]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[66] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[66]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[67] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[67]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[68] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[68]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[69] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[69]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[70] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[70]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[71] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[71]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[72] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[72]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[73] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[73]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[74] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[74]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[75] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[75]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[76] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[76]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //Error_Code_variables_Connect.Error[77] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[77]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //Error_Code_variables_Connect.Error[78] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[78]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //Error_Code_variables_Connect.Error[79] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[79]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //Error_Code_variables_Connect.Error[80] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[80]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //Error_Code_variables_Connect.Error[81] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[81]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    //Error_Code_variables_Connect.Error[82] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[82]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[83] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[83]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[84] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[84]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[85] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[85]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[86] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[86]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[87] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[87]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[88] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[88]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Error[89] = tcClient.AddDeviceNotification("Error_Code_Variables.Error[89]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    Error_Code_variables_Connect.Warning[1] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[1]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[2] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[2]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[3] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[3]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[4] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[4]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[5] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[5]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[6] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[6]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[7] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[7]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[8] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[8]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[9] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[9]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[10] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[10]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[11] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[11]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[12] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[12]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[13] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[13]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[13] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[13]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[14] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[14]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[15] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[15]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[16] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[16]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);
                    Error_Code_variables_Connect.Warning[17] = tcClient.AddDeviceNotification("Error_Code_Variables.Warning[17]", datastream, 8, 8, AdsTransMode.OnChange, 1000, 0, null);


                    #endregion


                }
            }
            catch (TwinCAT.Ads.AdsErrorException ex)
            {

                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
            }
            catch (Exception ex1)
            {

                System.Windows.Forms.MessageBox.Show(ex1.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
            }
        }

        #endregion

        #region::IPC disconnect()

        public void Disconnnect()
        {
            try
            {
                tcClient.Dispose();

                if (tcClient.Disposed)
                {
                    tcClient.Disconnect();
                }
            }
            catch
            {

            }
        }

        #endregion

        #region::Variable_Handler

        public void VariableConnect()
        {

            try
            {

                #region::gHmiControl_VariableHandler

                ghmicontrolHandler.AckAxisErrorHandler = tcClient.CreateVariableHandle("gHmiControl.AckAxisError");
                ghmicontrolHandler.All_Flooding_OnHandler = tcClient.CreateVariableHandle("gHmiControl.All_Flooding_On");
                ghmicontrolHandler.ArgonBottleOnHandler = tcClient.CreateVariableHandle("gHmiControl.ArgonBottleOn");
                ghmicontrolHandler.AxisReleaseHandler = tcClient.CreateVariableHandle("gHmiControl.AxisRelease");
                ghmicontrolHandler.BlowerOnHandler = tcClient.CreateVariableHandle("gHmiControl.BlowerOn");
                ghmicontrolHandler.Bypass_OxySafetyHandler = tcClient.CreateVariableHandle("gHmiControl.Bypass_OxySafety");
                ghmicontrolHandler.CancelStartHandler = tcClient.CreateVariableHandle("gHmiControl.CancelStart");
                ghmicontrolHandler.ControlVoltageOnHandler = tcClient.CreateVariableHandle("gHmiControl.ControlVoltageOn");
                ghmicontrolHandler.DispHaltHandler = tcClient.CreateVariableHandle("gHmiControl.DispHalt");
                ghmicontrolHandler.DispHomeHandler = tcClient.CreateVariableHandle("gHmiControl.DispHome");
                ghmicontrolHandler.DispJogNegHandler = tcClient.CreateVariableHandle("gHmiControl.DispJogNeg");
                ghmicontrolHandler.DispJogPosHandler = tcClient.CreateVariableHandle("gHmiControl.DispJogPos");
                ghmicontrolHandler.DispNJog_by_PosHandler = tcClient.CreateVariableHandle("gHmiControl.DispNJog_by_Pos");
                ghmicontrolHandler.DispPJog_by_PosHandler = tcClient.CreateVariableHandle("gHmiControl.DispPJog_by_Pos");
                ghmicontrolHandler.DispStopHandler = tcClient.CreateVariableHandle("gHmiControl.DispStop");
                ghmicontrolHandler.DoorLockHandler = tcClient.CreateVariableHandle("gHmiControl.DoorLock");
                ghmicontrolHandler.Drive_ResetHandler = tcClient.CreateVariableHandle("gHmiControl.Drive_Reset");
                ghmicontrolHandler.Hard_StopHandler = tcClient.CreateVariableHandle("gHmiControl.Hard_Stop");
                ghmicontrolHandler.HeaterOnHandler = tcClient.CreateVariableHandle("gHmiControl.HeaterOn");
                ghmicontrolHandler.InertGasFloodHandler = tcClient.CreateVariableHandle("gHmiControl.InertGasFlood");
                ghmicontrolHandler.ManualLaserOnHandler = tcClient.CreateVariableHandle("gHmiControl.ManualLaserOn");
                ghmicontrolHandler.Pause_PrintHandler = tcClient.CreateVariableHandle("gHmiControl.Pause_Print");
                ghmicontrolHandler.PCIlluminationHandler = tcClient.CreateVariableHandle("gHmiControl.PCIllumination");
                ghmicontrolHandler.PC_CoolingFanHandler = tcClient.CreateVariableHandle("gHmiControl.PC_CoolingFan");
                ghmicontrolHandler.Platform_LevelingHandler = tcClient.CreateVariableHandle("gHmiControl.Platform_Leveling");
                ghmicontrolHandler.RecoHaltHandler = tcClient.CreateVariableHandle("gHmiControl.RecoHalt");
                ghmicontrolHandler.RecoLeftHomeHandler = tcClient.CreateVariableHandle("gHmiControl.RecoLeftHome");
                ghmicontrolHandler.RecoRightHomeHandler = tcClient.CreateVariableHandle("gHmiControl.RecoRightHome");
                ghmicontrolHandler.RecoJogNegHandler = tcClient.CreateVariableHandle("gHmiControl.RecoJogNeg");
                ghmicontrolHandler.RecoJogPosHandler = tcClient.CreateVariableHandle("gHmiControl.RecoJogPos");
                ghmicontrolHandler.RecoNJog_by_PosHandler = tcClient.CreateVariableHandle("gHmiControl.RecoNJog_by_Pos");
                ghmicontrolHandler.RecoPJog_by_PosHandler = tcClient.CreateVariableHandle("gHmiControl.RecoPJog_by_Pos");
                ghmicontrolHandler.RecoStopHandler = tcClient.CreateVariableHandle("gHmiControl.RecoStop");
                ghmicontrolHandler.Reset_AllHandler = tcClient.CreateVariableHandle("gHmiControl.Reset_All");
                ghmicontrolHandler.Resume_PrintHandler = tcClient.CreateVariableHandle("gHmiControl.Resume_Print");
                ghmicontrolHandler.RFS_Flooding_OnHandler = tcClient.CreateVariableHandle("gHmiControl.RFS_Flooding_On");
                ghmicontrolHandler.ServAll_Flooding_OFFHandler = tcClient.CreateVariableHandle("gHmiControl.ServAll_Flooding_OFF");
                ghmicontrolHandler.ServAxisReleaseHandler = tcClient.CreateVariableHandle("gHmiControl.ServAxisRelease");
                ghmicontrolHandler.SievingUnit_InertGasFloodHandler = tcClient.CreateVariableHandle("gHmiControl.SievingUnit_InertGasFlood");
                ghmicontrolHandler.StartPrintHandler = tcClient.CreateVariableHandle("gHmiControl.Start_Print");
                ghmicontrolHandler.StopAxisDispHandler = tcClient.CreateVariableHandle("gHmiControl.StopAxisDisp");
                ghmicontrolHandler.StopAxisHandler = tcClient.CreateVariableHandle("gHmiControl.StopAxis");
                ghmicontrolHandler.StopAxisRecoHandler = tcClient.CreateVariableHandle("gHmiControl.StopAxisReco");
                ghmicontrolHandler.StopPrintHandler = tcClient.CreateVariableHandle("gHmiControl.StopPrint");
                ghmicontrolHandler.ZaxisHomeHandler = tcClient.CreateVariableHandle("gHmiControl.ZaxisHome");
                ghmicontrolHandler.Z_BB_To_BHHandler = tcClient.CreateVariableHandle("gHmiControl.Z_BB_To_BH");
                ghmicontrolHandler.Z_HaltHandler = tcClient.CreateVariableHandle("gHmiControl.Z_Halt");
                ghmicontrolHandler.Z_JogNegHandler = tcClient.CreateVariableHandle("gHmiControl.Z_JogNeg");
                ghmicontrolHandler.Z_JogPosHandler = tcClient.CreateVariableHandle("gHmiControl.Z_JogPos");
                ghmicontrolHandler.Z_NJogbyPosHandler = tcClient.CreateVariableHandle("gHmiControl.Z_NJogbyPos");
                ghmicontrolHandler.Z_PJogbyPosHandler = tcClient.CreateVariableHandle("gHmiControl.Z_PJogbyPos");
                ghmicontrolHandler.Z_StopHandler = tcClient.CreateVariableHandle("gHmiControl.Z_Stop");
                ghmicontrolHandler.Z_TB_To_THHandler = tcClient.CreateVariableHandle("gHmiControl.Z_TB_To_TH");
                ghmicontrolHandler.HomeAllHandler = tcClient.CreateVariableHandle("gHmiControl.HomeAll");
                ghmicontrolHandler.GloveDoorLockHandler = tcClient.CreateVariableHandle("gHmiControl.GloveDoorLock");
                ghmicontrolHandler.R_LB_To_LHHandler = tcClient.CreateVariableHandle("gHmiControl.R_LB_To_LH");
                ghmicontrolHandler.R_RB_To_RHHandler = tcClient.CreateVariableHandle("gHmiControl.R_RB_To_RH");
                ghmicontrolHandler.D_BB_To_BHHandler = tcClient.CreateVariableHandle("gHmiControl.D_BB_To_BH");
                ghmicontrolHandler.D_TB_To_THHandler = tcClient.CreateVariableHandle("gHmiControl.D_TB_To_TH");
                ghmicontrolHandler.PCflooding_At_HP_Handler = tcClient.CreateVariableHandle("gHmiControl.PCflooding_At_HP");
                ghmicontrolHandler.PCflooding_At_LP_Handler = tcClient.CreateVariableHandle("gHmiControl.PCflooding_At_LP");
                ghmicontrolHandler.ScannerAirSupplay_Handler = tcClient.CreateVariableHandle("gHmiControl.ScannerAirSupplay");
                ghmicontrolHandler.PC_O2_exhaustON_Handler = tcClient.CreateVariableHandle("gHmiControl.PC_O2_exhaustON");
                ghmicontrolHandler.PC_Pressure_exhaustON_Handler = tcClient.CreateVariableHandle("gHmiControl.PC_Pressure_exhaustON");
                ghmicontrolHandler.InflatableSealAirON_Handler = tcClient.CreateVariableHandle("gHmiControl.InflatableSealAirON");
                ghmicontrolHandler.JobPreparation_Handler = tcClient.CreateVariableHandle("gHmiControl.JobPreparation");
                ghmicontrolHandler.OxLt2_Handler = tcClient.CreateVariableHandle("gHmiControl.OxLt2");
                ghmicontrolHandler.OxLt5_Handler = tcClient.CreateVariableHandle("gHmiControl.OxLt5");
                ghmicontrolHandler.OxLt17_Handler = tcClient.CreateVariableHandle("gHmiControl.OxLt17");
                ghmicontrolHandler.OxLt19_Handler = tcClient.CreateVariableHandle("gHmiControl.OxLt19");
                ghmicontrolHandler.Heater_ON_AfterBuild_Handler = tcClient.CreateVariableHandle("gHmiControl.Heater_ON_AfterBuild");
                ghmicontrolHandler.Blower_ON_AfterBuild_Handler = tcClient.CreateVariableHandle("gHmiControl.Blower_ON_AfterBuild");
                ghmicontrolHandler.Flooding_ON_AfterBuild_Handler = tcClient.CreateVariableHandle("gHmiControl.Flooding_ON_AfterBuild");
                ghmicontrolHandler.Auto_Blower_Control_Handler = tcClient.CreateVariableHandle("gHmiControl.Auto_Blower_Control");
                ghmicontrolHandler.PC_Depressurize_Handle = tcClient.CreateVariableHandle("gHmiControl.Pc_Depressurize");
                ghmicontrolHandler.PowderCleaningValveHandle = tcClient.CreateVariableHandle("gHmiControl.PowderCleaningValve");

                ghmicontrolHandler.Single_Filter_Selection_Handle = tcClient.CreateVariableHandle("gHmiControl.Single_Filter_Select");
                ghmicontrolHandler.Dual_Filter_Selection_Handle = tcClient.CreateVariableHandle("gHmiControl.Dual_Filter_Select");

                ghmicontrolHandler.N2GasSelectedHandler = tcClient.CreateVariableHandle("gHmiControl.N2GasSelected");
                ghmicontrolHandler.ArgonGasSelectedHandler = tcClient.CreateVariableHandle("gHmiControl.ArgonGasSelected");

                ghmicontrolHandler.layer_execution_ended_Handler = tcClient.CreateVariableHandle("gHmiControl.layer_execution_ended");
                ghmicontrolHandler.layer_execution_started_Handler = tcClient.CreateVariableHandle("gHmiControl.layer_execution_started");
                
                ghmicontrolHandler.Active_Configuration_Handler = tcClient.CreateVariableHandle("gHmiControl.ActiveConfiguration");

                #endregion

                #region::gHmiParam_VariableHandler

                ghmiparamHandler.DispJogPosHandler = tcClient.CreateVariableHandle("gHmiParam.DispJogPos");
                ghmiparamHandler.DispVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.DispVelocity");
                ghmiparamHandler.Heater_TempHandler = tcClient.CreateVariableHandle("gHmiParam.Heater_Temp");
                ghmiparamHandler.PCoxyThresholdValueHandler = tcClient.CreateVariableHandle("gHmiParam.PCoxyThresholdValue");
                ghmiparamHandler.PCpressureValueHandler = tcClient.CreateVariableHandle("gHmiParam.PCpressureValue");
                ghmiparamHandler.RecoJogPosHandler = tcClient.CreateVariableHandle("gHmiParam.RecoJogPos");
                ghmiparamHandler.RecoVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.RecoVelocity");
                ghmiparamHandler.SetOxygenHandler = tcClient.CreateVariableHandle("gHmiParam.SetOxygen");
                ghmiparamHandler.TimeDelayHandler = tcClient.CreateVariableHandle("gHmiParam.TimeDelay");
                ghmiparamHandler.ZaxJogPosHandler = tcClient.CreateVariableHandle("gHmiParam.ZaxJogPos");
                ghmiparamHandler.ZaxVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.ZaxVelocity");
                ghmiparamHandler.BlowerSpeedHandler = tcClient.CreateVariableHandle("gHmiParam.BlowerSpeed");
                ghmiparamHandler.SetPowderEmptyWarningHandler = tcClient.CreateVariableHandle("gHmiParam.SetPowderEmptyWarning");
                ghmiparamHandler.Z_TorqueLimitHandler = tcClient.CreateVariableHandle("gHmiParam.Z_TorqueLimit");
                ghmiparamHandler.R_TorqueLimitHandler = tcClient.CreateVariableHandle("gHmiParam.R_TorqueLimit");
                ghmiparamHandler.D_TorqueLimitHandler = tcClient.CreateVariableHandle("gHmiParam.D_TorqueLimit");
                ghmiparamHandler.Z_BL_CompensationHandler = tcClient.CreateVariableHandle("gHmiParam.Z_BL_Compensation");
                ghmiparamHandler.Disp_BL_CompensationHandler = tcClient.CreateVariableHandle("gHmiParam.Disp_BL_Compensation");
                ghmiparamHandler.Reco_BL_CompensationHandler = tcClient.CreateVariableHandle("gHmiParam.Reco_BL_Compensation");

                ghmiparamHandler.Filter_Clogging_PressureHandler = tcClient.CreateVariableHandle("gHmiParam.Filter_Clogging_Pressure");
                ghmiparamHandler.Filter_Clogged_PressureHandler = tcClient.CreateVariableHandle("gHmiParam.Filter_Clogged_Pressure");
                ghmiparamHandler.Safe_DoorOpen_tempHandler = tcClient.CreateVariableHandle("gHmiParam.Safe_DoorOpen_temp");
                ghmiparamHandler.Safe_DoorOpen_OxyHandler = tcClient.CreateVariableHandle("gHmiParam.Safe_DoorOpen_Oxy");
                ghmiparamHandler.PCpressureValueHandler = tcClient.CreateVariableHandle("gHmiParam.PCpressureValue"); //Its already there
                ghmiparamHandler.PC_Temp_ThresholdValueHandler = tcClient.CreateVariableHandle("gHmiParam.PC_Temp_ThresholdValue");
                ghmiparamHandler.BlowerONlimitHandler = tcClient.CreateVariableHandle("gHmiParam.BlowerONlimit");
                ghmiparamHandler.BlowerOFFlimitHandler = tcClient.CreateVariableHandle("gHmiParam.BlowerOFFlimit");
                ghmiparamHandler.MaxVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.MaxVelocity");
                ghmiparamHandler.MinVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.MinVelocity");
                ghmiparamHandler.RecoMaxVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.RecoMaxVelocity");
                ghmiparamHandler.RecoSafeVelocityHandler = tcClient.CreateVariableHandle("gHmiParam.RecoSafeVelocity");
                ghmiparamHandler.Z_axisDevHandler = tcClient.CreateVariableHandle("gHmiParam.Z_axisDev");
                ghmiparamHandler.D_axisDevHandler = tcClient.CreateVariableHandle("gHmiParam.D_axisDev");
                ghmiparamHandler.R_axisDevHandler = tcClient.CreateVariableHandle("gHmiParam.R_axisDev");

                #endregion

                #region::LoopParameters_VariableHandler

                loopparametersHandler.CountDownValueHandler = tcClient.CreateVariableHandle("Loop_Parameters.CountDownValue");
                loopparametersHandler.D_VelocityHandler = tcClient.CreateVariableHandle("Loop_Parameters.D_Velocity");
                loopparametersHandler.LayerEndHandler = tcClient.CreateVariableHandle("Loop_Parameters.LayerEnd");
                //loopparametersHandler.LayerStartHandler = tcClient.CreateVariableHandle("Loop_Parameters.LayerStart");
                loopparametersHandler.Layer_ThicknessHandler = tcClient.CreateVariableHandle("Loop_Parameters.Layer_Thickness");
                loopparametersHandler.Leveling_DoneHandler = tcClient.CreateVariableHandle("Loop_Parameters.Leveling_Done");
                loopparametersHandler.LogDataHandler = tcClient.CreateVariableHandle("Loop_Parameters.LogData");
                loopparametersHandler.PowderDosageHandler = tcClient.CreateVariableHandle("Loop_Parameters.PowderDosage");
                loopparametersHandler.Process_AbortedHandler = tcClient.CreateVariableHandle("Loop_Parameters.Process_Aborted");
                loopparametersHandler.Process_PausedHandler = tcClient.CreateVariableHandle("Loop_Parameters.Process_Paused");
                loopparametersHandler.Reco_LevelingVelHandler = tcClient.CreateVariableHandle("Loop_Parameters.Reco_LevelingVel");
                loopparametersHandler.RR_VelocityHandler = tcClient.CreateVariableHandle("Loop_Parameters.RR_Velocity");
                loopparametersHandler.R_VelocityHandler = tcClient.CreateVariableHandle("Loop_Parameters.R_Velocity");
                loopparametersHandler.TimeUpHandler = tcClient.CreateVariableHandle("Loop_Parameters.TimeUp");
                loopparametersHandler.Z_VelocityHandler = tcClient.CreateVariableHandle("Loop_Parameters.Z_Velocity");
                loopparametersHandler.R_LoopDistanceHandler = tcClient.CreateVariableHandle("Loop_Parameters.R_LoopDistance");
                loopparametersHandler.Print_StoppedHandler = tcClient.CreateVariableHandle("Loop_Parameters.Print_Stopped");
                loopparametersHandler.Z_bufferDistanceHandler = tcClient.CreateVariableHandle("Loop_Parameters.Z_bufferDistance");
                loopparametersHandler.D_bufferDistanceHandler = tcClient.CreateVariableHandle("Loop_Parameters.Z_bufferDistance");
                loopparametersHandler.Selected_PowderHAndler = tcClient.CreateVariableHandle("Loop_Parameters.Selected_Powder");
                loopparametersHandler.HMI_ClosedHandler = tcClient.CreateVariableHandle("Loop_Parameters.HMI_Closed");

                #endregion

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
            }

        }

        #endregion

        #region::Alert Functions  

        public delegate void AlertEventHandler(object sender, AlertEventArgs e);

        AlertEventArgs alertEventArgs;

        #region::gAg_sensorReadOut_Alert

        public event AlertEventHandler PC_PressureAlert;
        public event AlertEventHandler Inertgas_PressureAlert;
        public event AlertEventHandler PC_Oxygen_LevelAlert;
        public event AlertEventHandler Filt_O2_LevelAlert;
        public event AlertEventHandler Thermocouple_ReadingAlert;
        public event AlertEventHandler Thermocouple_Reading_2Alert;
        public event AlertEventHandler Compressor_Pressure_LevelAlert;
        public event AlertEventHandler ScannerTemperatureAlert;
        public event AlertEventHandler Blower_PressureAlert;
        public event AlertEventHandler Blower_AirflowAlert;
        public event AlertEventHandler DiffPressure_F1Alert;
        public event AlertEventHandler DiffPressure_F2Alert;
        public event AlertEventHandler PC_TemperatureAlert;
        public event AlertEventHandler Inertgas_AirflowAlert;

        #endregion

        #region::gAxisFeedback_Alert

        public event AlertEventHandler Axes_PoweredAlert;
        public event AlertEventHandler Recoater_Homing_DoneAlert;
        public event AlertEventHandler RecoaterRight_Homing_DoneAlert;
        public event AlertEventHandler Z_Homing_DoneAlert;
        public event AlertEventHandler Z_BottomHomedAlert;
        public event AlertEventHandler Disp_HomedAlert;
        public event AlertEventHandler Reset_DoneAlert;
        public event AlertEventHandler AxisInErrorAlert;
        public event AlertEventHandler ZenableErrorAlert;
        public event AlertEventHandler RecoenableErrorAlert;
        public event AlertEventHandler DispenableErrorAlert;
        public event AlertEventHandler Disp_BottomHomedAlert;
        public event AlertEventHandler Error_Ack_DoneAlert;
        public event AlertEventHandler Error_Reset_DoneAlert;
        public event AlertEventHandler Z_ReadPositionAlert;
        public event AlertEventHandler R_ReadPositionAlert;
        public event AlertEventHandler D_ReadPositionAlert;
        public event AlertEventHandler Z_ReadTorqueAlert;
        public event AlertEventHandler R_ReadTorqueAlert;
        public event AlertEventHandler D_ReadTorqueAlert;
        public event AlertEventHandler Z_Motor_TemperatureAlert;
        public event AlertEventHandler R_Motor_TemperatureAlert;
        public event AlertEventHandler D_Motor_TemperatureAlert;
        public event AlertEventHandler ZaxisErrIDAlert;
        public event AlertEventHandler DispaxisErrIDAlert;
        public event AlertEventHandler RecoaxisErrIDAlert;

        public event AlertEventHandler Z_BB_TriggeredAlert;
        public event AlertEventHandler D_BB_TriggeredAlert;
        public event AlertEventHandler R_RH_TriggeredAlert;
        public event AlertEventHandler Z_TB_TriggeredAlert;
        public event AlertEventHandler D_TB_TriggeredAlert;
        public event AlertEventHandler R_LH_TriggeredAlert;
        public event AlertEventHandler ControlVoltageOnStatusAlert;
        public event AlertEventHandler Z_NcAxisErrorAlert;
        public event AlertEventHandler R_NcAxisErrorAlert;
        public event AlertEventHandler D_NcAxisErrorAlert;
        public event AlertEventHandler Z_AxisStatusAlert;
        public event AlertEventHandler D_AxisStatusAlert;
        public event AlertEventHandler R_AxisStatusAlert;
        public event AlertEventHandler All_Error_OKAlert;
        public event AlertEventHandler All_Filtration_Valvs_OKAlert;
        public event AlertEventHandler Filter_1_CloggedAlert;
        public event AlertEventHandler Filter_2_CloggedAlert;
        public event AlertEventHandler PowderEmptyAlert;

        public event AlertEventHandler RFS_Flooding_ONAlert;
        public event AlertEventHandler PC_FloodingHP_ONAlert;
        public event AlertEventHandler PC_FloodingLP_ONAlert;
        public event AlertEventHandler ScannerAirSupply_ONAlert;
        public event AlertEventHandler ScannerCoolingFan_ONAlert;
        public event AlertEventHandler InflatableSeal_ONAlert;
        public event AlertEventHandler PC_O2Exhaust_ONAlert;
        public event AlertEventHandler PC_PressureExhaust_ONAlert;
        public event AlertEventHandler O2_Below_2Alert;
        public event AlertEventHandler Z_In_ReadyModeAlert;
        public event AlertEventHandler Disp_In_ReadyModeAlert;
        public event AlertEventHandler Reco_In_ReadyModeAlert;
        public event AlertEventHandler Pc_DepressurizedAlert;
        public event AlertEventHandler Filter_1_Clogging_Alert_Alert;
        public event AlertEventHandler Filter_2_Clogging_Alert_Alert;
        public event AlertEventHandler PC_Glove_DoorClosedAlert;
        public event AlertEventHandler PC_Main_Door_ClosedAlert;

        public event AlertEventHandler start_sintering_Alert;
        public event AlertEventHandler Inert_gas_selection_not_done_Alert;
        public event AlertEventHandler filter_selection_not_done_Alert;
        #endregion

        #region::gHmiControl_Alert

        public event AlertEventHandler ZaxisHomeAlert;
        public event AlertEventHandler Z_JogPosAlert;
        public event AlertEventHandler Z_JogNegAlert;
        public event AlertEventHandler Z_PJogbyPosAlert;
        public event AlertEventHandler Z_NJogbyPosAlert;
        public event AlertEventHandler StopAxisAlert;
        public event AlertEventHandler Z_HaltAlert;
        public event AlertEventHandler Z_StopAlert;
        public event AlertEventHandler DispHomeAlert;
        public event AlertEventHandler DispJogPosAlert;
        public event AlertEventHandler DispJogNegAlert;
        public event AlertEventHandler DispPJog_by_PosAlert;
        public event AlertEventHandler DispNJog_by_PosAlert;
        public event AlertEventHandler StopAxisDispAlert;
        public event AlertEventHandler DispHaltAlert;
        public event AlertEventHandler DispStopAlert;
        public event AlertEventHandler RecoLeftHomeAlert;
        public event AlertEventHandler RecoRightHomeAlert;
        public event AlertEventHandler RecoJogPosAlert;
        public event AlertEventHandler RecoJogNegAlert;
        public event AlertEventHandler RecoPJog_by_PosAlert;
        public event AlertEventHandler RecoNJog_by_PosAlert;
        public event AlertEventHandler StopAxisRecoAlert;
        public event AlertEventHandler RecoHaltAlert;
        public event AlertEventHandler PCIlluminationAlert;
        public event AlertEventHandler PC_CoolingFanAlert;
        public event AlertEventHandler ControlVoltageOnAlert;
        public event AlertEventHandler HeaterOnAlert;
        public event AlertEventHandler AxisReleaseAlert;
        public event AlertEventHandler ServAxisReleaseAlert;
        public event AlertEventHandler ArgonBottleOnAlert;
        public event AlertEventHandler InertGasFloodAlert;
        public event AlertEventHandler SievingUnit_InertGasFloodAlert;
        public event AlertEventHandler Platform_LevelingAlert;
        public event AlertEventHandler RFS_FloodingAlert;
        public event AlertEventHandler All_Flooding_OnAlert;
        public event AlertEventHandler ServAll_Flooding_OFFAlert;
        public event AlertEventHandler AckAxisErrorAlert;
        public event AlertEventHandler DoorLockAlert;
        public event AlertEventHandler StartPrintAlert;
        public event AlertEventHandler StopPrintAlert;
        public event AlertEventHandler Reset_AllAlert;
        public event AlertEventHandler Pause_PrintAlert;
        public event AlertEventHandler Resume_PrintAlert;
        public event AlertEventHandler Hard_StopAlert;
        public event AlertEventHandler CancelStartAlert;
        public event AlertEventHandler Z_BB_To_BHAlert;
        public event AlertEventHandler Z_TB_To_THAlert;
        public event AlertEventHandler Bypass_OxySafetyAlert;
        public event AlertEventHandler Drive_ResetAlert;
        public event AlertEventHandler ManualLaserOnAlert;
        public event AlertEventHandler BlowerOnAlert;
        public event AlertEventHandler HomeAllAlert;
        public event AlertEventHandler GloveDoorLockAlert;
        public event AlertEventHandler R_RB_To_RHAlert;
        public event AlertEventHandler R_LB_To_LHAlert;
        public event AlertEventHandler D_BB_To_BHAlert;
        public event AlertEventHandler D_TB_To_THAlert;
        public event AlertEventHandler PCflooding_At_HPAlert;
        public event AlertEventHandler PCflooding_At_LPAlert;
        public event AlertEventHandler ScannerAirSupplayAlert;
        public event AlertEventHandler PC_O2_exhaustONAlert;
        public event AlertEventHandler PC_Pressure_exhaustONAlert;
        public event AlertEventHandler InflatableSealAirONAlert;
        public event AlertEventHandler JobPreparationAlert;
        public event AlertEventHandler OxLt2Alert;
        public event AlertEventHandler OxLt5Alert;
        public event AlertEventHandler OxLt17Alert;
        public event AlertEventHandler OxLt19Alert;
        public event AlertEventHandler Heater_ON_AfterBuildAlert;
        public event AlertEventHandler Blower_ON_AfterBuildAlert;
        public event AlertEventHandler Auto_Blower_ControlAlert;
        public event AlertEventHandler Flooding_ON_AfterBuildAlert;

        public event AlertEventHandler ADS_Build_TopLimAlert;
        public event AlertEventHandler ADS_Build_BottomLimAlert;
        public event AlertEventHandler ADS_Dispenser_TopLimAlert;
        public event AlertEventHandler ADS_Dispenser_BottomLimAlert;
        public event AlertEventHandler ADS_Recoater_LeftLimAlert;
        public event AlertEventHandler ADS_Recoater_RightLimAlert;
        public event AlertEventHandler PC_De_DepressurizeAlert;
        public event AlertEventHandler PowderCleaningAlert;

        public event AlertEventHandler SingleFilterAlertAlert;
        public event AlertEventHandler Dual_Filter_Selection;

        public event AlertEventHandler N2GasSelectedAlert;
        public event AlertEventHandler ArgonGasSelectedAlert;

        public event AlertEventHandler ActiveConfigurationAlert;

        #endregion

        #region::gHmiParam_Alert

        public event AlertEventHandler ZaxVelocityAlert;
        public event AlertEventHandler DispVelocityAlert;
        public event AlertEventHandler RecoVelocityAlert;
        public event AlertEventHandler ZaxJogPosparamAlert;
        public event AlertEventHandler DispJogPosparamAlert;
        public event AlertEventHandler RecoJogPosparamAlert;
        public event AlertEventHandler Heater_TempAlert;
        public event AlertEventHandler PCpressureValueAlert;
        public event AlertEventHandler PCoxyThresholdValueAlert;
        public event AlertEventHandler TimeDelayAlert;
        public event AlertEventHandler BlowerSpeedAlert;
        public event AlertEventHandler SetOxygenAlert;
        public event AlertEventHandler Z_TorqueLimitAlert;
        public event AlertEventHandler R_TorqueLimitAlert;
        public event AlertEventHandler D_TorqueLimitAlert;
        public event AlertEventHandler PC_DoorThresholdValueAlert;

        public event AlertEventHandler Ads_Build_TopLimPosAlert;
        public event AlertEventHandler Ads_Build_BottomLimPosAlert;
        public event AlertEventHandler Ads_Dispenser_TopLimPosAlert;
        public event AlertEventHandler Ads_Dispenser_BottomLimPosAlert;
        public event AlertEventHandler Ads_Recoater_LeftLimPosAlert;
        public event AlertEventHandler Ads_Recoater_RightLimPosAlert;
        public event AlertEventHandler SetPowderEmptyWarningAlert;
        public event AlertEventHandler Z_BL_CompensationAlert;
        public event AlertEventHandler Disp_BL_CompensationAlert;
        public event AlertEventHandler Reco_BL_CompensationAlert;

        public event AlertEventHandler Filter_Clogging_PressureAlert;
        public event AlertEventHandler Filter_Clogged_PressureAlert;
        public event AlertEventHandler Safe_DoorOpen_tempAlert;
        public event AlertEventHandler Safe_DoorOpen_OxyAlert;
        public event AlertEventHandler PC_Temp_ThresholdValueAlert;
        public event AlertEventHandler BlowerONlimitAlert;
        public event AlertEventHandler BlowerOFFlimitAlert;
        public event AlertEventHandler MaxVelocityAlert;
        public event AlertEventHandler MinVelocityAlert;
        public event AlertEventHandler RecoMaxVelocityAlert;
        public event AlertEventHandler RecoSafeVelocityAlert;
        public event AlertEventHandler Z_axisDevAlert;
        public event AlertEventHandler D_axisDevAlert;
        public event AlertEventHandler R_axisDevAlert;

        public event AlertEventHandler layer_execution_ended_Alert;
        public event AlertEventHandler layer_execution_started_Alert;
        #endregion

        #region::LoopParameters_Alert

        public event AlertEventHandler PowderDosageAlert;
        public event AlertEventHandler LayerStartAlert;
        public event AlertEventHandler Leveling_DoneAlert;
        public event AlertEventHandler Layer_ThicknessAlert;
        public event AlertEventHandler Z_VelocityAlert;
        public event AlertEventHandler D_VelocityAlert;
        public event AlertEventHandler R_VelocityAlert;
        public event AlertEventHandler RR_VelocityAlert;
        public event AlertEventHandler Reco_LevelingVelAlert;
        public event AlertEventHandler Process_AbortedAlert;
        public event AlertEventHandler Process_PausedAlert;
        public event AlertEventHandler Reset_DoneLoopAlert;
        public event AlertEventHandler CountDownValueAlert;
        public event AlertEventHandler TimeUpAlert;
        public event AlertEventHandler LogDataAlert;
        public event AlertEventHandler LayerEndAlert;
        public event AlertEventHandler R_LoopDistanceAlert;
        public event AlertEventHandler Print_StoppedAlert;
        public event AlertEventHandler Z_bufferDistanceAlert;
        public event AlertEventHandler D_bufferDistanceAlert;
        public event AlertEventHandler Selected_PowderAlert;
        public event AlertEventHandler HMI_ClosedAlert;
        public event AlertEventHandler Loop_Conditions_OkAlert;

        #endregion

        #region::IO_Feedback_Alert

        public event AlertEventHandler DCsupply_OKAlert;
        public event AlertEventHandler Dc_48vSupply_OKAlert;
        public event AlertEventHandler ScannerSupply_OKAlert;
        public event AlertEventHandler AxesFuseSupply_OKAlert;
        public event AlertEventHandler AxesMainSupply_OKAlert;
        public event AlertEventHandler SievingUnitSupply_OKAlert;
        public event AlertEventHandler R_LeftLSAlert;
        public event AlertEventHandler R_RightLSAlert;
        public event AlertEventHandler R_LeftBackUpLSAlert;
        public event AlertEventHandler R_RightBackUpLSAlert;
        public event AlertEventHandler Disp_TopLSAlert;
        public event AlertEventHandler Disp_BottomLSAlert;
        public event AlertEventHandler Disp_BottomBackupLSAlert;
        public event AlertEventHandler Disp_TopBackupLSAlert;
        public event AlertEventHandler Z_TopLSAlert;
        public event AlertEventHandler Z_BottomLSAlert;
        public event AlertEventHandler Z_BottomBackupLSAlert;
        public event AlertEventHandler Z_TopBackupLSAlert;
        public event AlertEventHandler GloveDoorOpen_M_feedbackAlert;
        public event AlertEventHandler GloveDoorClosedAlert;
        public event AlertEventHandler ScannerCompressedAirAlert;
        public event AlertEventHandler EP_coolingFanAlert;
        public event AlertEventHandler PC_Monitor_PS_FuseAlert;
        public event AlertEventHandler PneumaticValves_PS_FuseAlert;
        public event AlertEventHandler LaserPSReadyAlert;

        public event AlertEventHandler Filter_1_InletClosedAlert;
        public event AlertEventHandler Filter_1_OutletClosedAlert;
        public event AlertEventHandler Filter_2_InletClosedAlert;
        public event AlertEventHandler Filter_2_OutletClosedAlert;
        public event AlertEventHandler Filter1SelectedAlert;
        public event AlertEventHandler Filter2SelectedAlert;
        public event AlertEventHandler CollectorTank_1_PlacedAlert;
        public event AlertEventHandler CollectorTank_2_PlacedAlert;
        public event AlertEventHandler PowerSupply_15VDC_1_ONAlert;
        public event AlertEventHandler PowerSupply_15VDC_2_ONAlert;
        public event AlertEventHandler Filter_1_PlacedAlert;
        public event AlertEventHandler Filter_2_PlacedAlert;
        public event AlertEventHandler CollectorTankfullAlert;
        public event AlertEventHandler AirOutletFixedAlert;
        public event AlertEventHandler FiltrationSupply_OKAlert;
        public event AlertEventHandler LaserSupply_OKAlert;
        public event AlertEventHandler LaserIs_ReadyAlert;
        public event AlertEventHandler LaserEmissionONAlert;
        public event AlertEventHandler LaserIsInErrorAlert;
        public event AlertEventHandler PC_Monito_Scanner_PS_FuseAlert;
        public event AlertEventHandler PnematicValves_PS_FuseAlert;
        public event AlertEventHandler Sensors_PS_FuseAlert;
        public event AlertEventHandler ChillerSupply_OKAlert;
        public event AlertEventHandler E_stop_Ch1_SIGAlert;
        public event AlertEventHandler E_stop_Ch2_SIGAlert;
        public event AlertEventHandler Control_Voltage_OFFAlert;
        public event AlertEventHandler E_DoorLock_Ch1Alert;
        public event AlertEventHandler E_DoorLock_Ch2Alert;
        public event AlertEventHandler Door_RFID_Ch1Alert;
        public event AlertEventHandler Door_RFID_Ch2Alert;
        public event AlertEventHandler Laser_RFID_Ch1Alert;
        public event AlertEventHandler Laser_RFID_Ch2Alert;
        public event AlertEventHandler EDM_Control_Voltage_Out_OKAlert;
        public event AlertEventHandler EDM_DoorLock_Out_OK_StatusAlert;
        public event AlertEventHandler EDM_Oxygen_Out_OK_StatusAlert;
        public event AlertEventHandler EDM_Laser_Out_OK_StatusAlert;
        public event AlertEventHandler EDM_Heater_Out_OK_StatusAlert;

        public event AlertEventHandler PLC_SIG_to_PC_LightAlert;
        public event AlertEventHandler PLC_SIG_to_PLC_ReadyAlert;
        public event AlertEventHandler PLC_SIG_to_HeaterONAlert;
        public event AlertEventHandler PLC_SIG_to_PC_DoorCloseAlert;
        public event AlertEventHandler PLC_SIG_to_GloveDoorOpenAlert;
        public event AlertEventHandler PLC_SIG_to_JobStartAlert;
        public event AlertEventHandler PLC_SIG_to_Safe_BlowerONAlert;
        public event AlertEventHandler PLC_SIG_to_ServiceAccessSwitchONAlert;
        public event AlertEventHandler PLC_SIG_to_HighFloodingValveONAlert;
        public event AlertEventHandler PLC_SIG_to_RFS_ValveONAlert;
        public event AlertEventHandler PLC_SIG_to_LowFloodingValveONAlert;
        public event AlertEventHandler PLC_SIG_to_PCo2ExhaustONAlert;
        public event AlertEventHandler PLC_SIG_to_PC_PressureExhaustONAlert;
        public event AlertEventHandler PLC_SIG_to_ScannerComAirONAlert;
        public event AlertEventHandler PLC_SIG_to_N2_External_SupplyONAlert;
        public event AlertEventHandler PLC_SIG_to_GreenLED_ONAlert;
        public event AlertEventHandler PLC_SIG_to_YellowLED_ONAlert;
        public event AlertEventHandler PLC_SIG_to_RedLED_ONAlert;
        public event AlertEventHandler PLC_SIG_to_Buzzer_ONAlert;
        public event AlertEventHandler PLC_SIG_to_Single_Filter_SelectedAlert;
        public event AlertEventHandler PLC_SIG_to_Dual_Filter_SelectedAlert;
        public event AlertEventHandler PLC_SIG_to_Filter_1_Inlet_OpenAlert;
        public event AlertEventHandler PLC_SIG_to_Filter_1_Outlet_OpenAlert;
        public event AlertEventHandler PLC_SIG_to_Filter_2_Inlet_OpenAlert;
        public event AlertEventHandler PLC_SIG_to_Filter_2_Outlet_OpenAlert;
        public event AlertEventHandler PLC_SIG_to_Single_Filter_SelectAlert;

        public event AlertEventHandler PLC_SIG_to_Control_Voltage_Out_OKAlert;
        public event AlertEventHandler PLC_SIG_to_DoorLock_Out_OKAlert;
        public event AlertEventHandler PLC_SIG_to_Heater_Out_OKAlert;
        public event AlertEventHandler PLC_SIG_to_Laser_Out_OKAlert;
        public event AlertEventHandler PLC_SIG_to_Oxygen_Out_OKAlert;
        public event AlertEventHandler PLC_SIG_to_InrtGas_SelectAlert;

        public event AlertEventHandler Filter_1_InletOpenAlert;
        public event AlertEventHandler Filter_1_OutletOpenAlert;
        public event AlertEventHandler Filter_2_InletOpenAlert;
        public event AlertEventHandler Filter_2_OutletOpenAlert;
        public event AlertEventHandler EP_DoorClosedAlert;

        public event AlertEventHandler SafetyIsIN_RunAlert;
        #endregion
        #region Ios_Alert
        public event AlertEventHandler gDi_ScannerSupply_OkAlert;
        public event AlertEventHandler gDi_ControlVoltageIsOnAlert;
        public event AlertEventHandler gDi_48vSupply_OKAlert;
        public event AlertEventHandler gDi_Machine_RebootAlert;
        public event AlertEventHandler gDi_R_LeftLSAlert;
        public event AlertEventHandler gDi_R_RightLSAlert;
        public event AlertEventHandler gDi_R_LeftBackUpAlert;
        public event AlertEventHandler gDi_R_RightBackUpAlert;
        public event AlertEventHandler gDi_Disp_TopLSAlert;
        public event AlertEventHandler gDi_Disp_BottomLSAlert;
        public event AlertEventHandler gDi_Disp_BottomBackupLSAlert;
        public event AlertEventHandler gDi_Disp_TopBackupLSAlert;
        public event AlertEventHandler gDi_Z_TopLSAlert;

        public event AlertEventHandler gDi_Z_BottomLSAlert;
        public event AlertEventHandler gDi_Z_BottomBackupLSAlert;
        public event AlertEventHandler gDi_Z_TopBackupLSAlert;
        public event AlertEventHandler gDi_Filter_1_InletOpenAlert;
        public event AlertEventHandler gDi_Filter_1_OutletOpenAlert;
        public event AlertEventHandler gDi_Filter_2_InletOpenAlert;
        public event AlertEventHandler gDi_Filter_2_OutletOpenAlert;
        public event AlertEventHandler gDi_Filter1SelectedAlert;
        public event AlertEventHandler gDi_CollectorTankfullAlert;
        public event AlertEventHandler gDi_AirOutletFixedAlert;
        public event AlertEventHandler gDi_FiltrationSupply_okAlert;
        public event AlertEventHandler gDi_LaserSupply_okAlert;
        public event AlertEventHandler gDi_LaserPSReadyAlert;
        public event AlertEventHandler gDi_LaserEmissionONAlert;
        public event AlertEventHandler gDi_LaserIsInErrorAlert;
        public event AlertEventHandler gDi_PC_Monitor_PS_FuseAlert;

        public event AlertEventHandler gDi_PneumaticValves_PS_FuseAlert;
        public event AlertEventHandler gDi_Sensors_PS_FuseAlert;
        public event AlertEventHandler gDi_ChillerSupply_okAlert;
        public event AlertEventHandler gDi_Filter_1_InletClosedAlert;
        public event AlertEventHandler gDi_Filter_1_OutletClosedAlert;
        public event AlertEventHandler gDi_Filter_2_InletClosedAlert;
        public event AlertEventHandler gDi_Filter_2_OutletClosedAlert;
        public event AlertEventHandler gDi_Dual_Filter_SelectedAlert;
        public event AlertEventHandler gDi_Collector_Tank_1_PlacedAlert;
        public event AlertEventHandler gDi_Collector_Tank_2_PlacedAlert;
        public event AlertEventHandler gDi_15VDC_PowerSupply_1_ONAlert;
        public event AlertEventHandler gDi_15VDC_PowerSupply_2_ONAlert;
        public event AlertEventHandler gDi_Filter_1_PlacedAlert;
        public event AlertEventHandler gDi_Filter_2_PlacedAlert;
        public event AlertEventHandler gDi_EP_DoorClosedAlert;

        public event AlertEventHandler gDo_IlluminationOnAlert;
        public event AlertEventHandler gDo_PLC_ReadyAlert;
        public event AlertEventHandler gDo_Laser_in_ReadyAlert;
        public event AlertEventHandler gDo_HeaterOnAlert;
        public event AlertEventHandler gDo_ProgramResettedAlert;
        public event AlertEventHandler gDo_PCDoor_CloseAlert;
        public event AlertEventHandler gDo_GloveDoor_CloseAlert;
        public event AlertEventHandler gDo_JobStartAlert;
        public event AlertEventHandler gDo_Safe_Blower_ONAlert;
        public event AlertEventHandler gDo_ServiceAxisSwitchAlert;
        public event AlertEventHandler gDo_PCfloodingValve1HPAlert;
        public event AlertEventHandler gDo_RFSFloodingAlert;
        public event AlertEventHandler gDo_PCfloodingValve1LPAlert;

        public event AlertEventHandler gDo_InertGasSelectionAlert;
        public event AlertEventHandler gDo_PCpressureExhaustAlert;
        public event AlertEventHandler gDo_ScannerCompressedAirAlert;
        public event AlertEventHandler gDo_InertGasFloodingAlert;
        public event AlertEventHandler gDo_LaserErrorResetAlert;
        public event AlertEventHandler gDo_LED_GreenAlert;
        public event AlertEventHandler gDo_LED_YellowAlert;
        public event AlertEventHandler gDo_LED_RedAlert;
        public event AlertEventHandler gDo_TL_BuzzerAlert;
        public event AlertEventHandler gDo_Single_Filter_SelectedAlert;
        public event AlertEventHandler gDo_Dual_Filter_SelectedAlert;
        public event AlertEventHandler gDo_Filter_1_Inlet_ValveAlert;
        public event AlertEventHandler gDo_Filter_1_Outlet_ValveAlert;
        public event AlertEventHandler gDo_Filter_2_Inlet_ValveAlert;
        public event AlertEventHandler gDo_Filter_2_Outlet_ValveAlert;
        public event AlertEventHandler gDo_Single_Filter_Selection_ValveAlert;
        #endregion
        #region :: Safety Varibles

        public event AlertEventHandler sDi_E_stop_Ch1_StatusAlert;
        public event AlertEventHandler sDi_E_stop_Ch2_StatusAlert;
        public event AlertEventHandler sDi_Control_Voltage_ON_StatusAlert;
        public event AlertEventHandler sDi_Control_Voltage_OFF_StatusAlert;
        public event AlertEventHandler sDi_bE_Reset_StatusAlert;
        public event AlertEventHandler sDi_M_DoorLock_Ch2_StatusAlert;
        public event AlertEventHandler sDi_Door_RFID_Ch1_StatusAlert;
        public event AlertEventHandler sDi_Door_RFID_Ch2_StatusAlert;
        public event AlertEventHandler sDi_Laser_RFID_ch1_StatusAlert;
        public event AlertEventHandler sDi_Laser_RFID_ch2_StatusAlert;
        public event AlertEventHandler sDi_Heart_Thermo_Safety_Switch_StatusAlert;

        public event AlertEventHandler EL3022_Oxygen_Sensor_1Alert;
        public event AlertEventHandler EL3022_Oxygen_Sensor_2Alert;
        public event AlertEventHandler EL3312_Heater_Thermocouple_1Alert;
        public event AlertEventHandler EL3312_Heater_Thermocouple_2Alert;

        public event AlertEventHandler sDi_EDM_Control_Voltage_Out_OK_StatusAlert;
        public event AlertEventHandler sDi_EDM_DoorLock_Out_OK_StatusAlert;
        public event AlertEventHandler sDi_EDM_Oxygen_Out_OK_StatusAlert;
        public event AlertEventHandler sDi_EDM_Laser_Out_OK_StatusAlert;
        public event AlertEventHandler sDi_EDM_Heater_Out_OK_StatusAlert;

        public event AlertEventHandler sDo_Control_Voltage_Out_OK_StatusAlert;
        public event AlertEventHandler sDo_DoorLock_Out_OK_StatusAlert;
        public event AlertEventHandler sDo_Heater_Out_OK_StatusAlert;
        public event AlertEventHandler sDo_Laser_Out_OK_StatusAlert;
        public event AlertEventHandler sDo_Oxygen_Out_OK_StatusAlert;

        #endregion

        #region Error_Code_Variables_Alert

        public event AlertEventHandler Error1Alert;
        public event AlertEventHandler Error2Alert;
        public event AlertEventHandler Error3Alert;
        public event AlertEventHandler Error4Alert;
        public event AlertEventHandler Error5Alert;
        public event AlertEventHandler Error6Alert;
        public event AlertEventHandler Error7Alert;
        public event AlertEventHandler Error8Alert;
        public event AlertEventHandler Error9Alert;
        public event AlertEventHandler Error10Alert;
        public event AlertEventHandler Error11Alert;
        public event AlertEventHandler Error12Alert;
        public event AlertEventHandler Error13Alert;
        public event AlertEventHandler Error14Alert;
        public event AlertEventHandler Error15Alert;
        public event AlertEventHandler Error16Alert;
        public event AlertEventHandler Error17Alert;
        public event AlertEventHandler Error18Alert;
        public event AlertEventHandler Error19Alert;
        public event AlertEventHandler Error20Alert;
        public event AlertEventHandler Error21Alert;
        public event AlertEventHandler Error22Alert;
        public event AlertEventHandler Error23Alert;
        public event AlertEventHandler Error24Alert;
        public event AlertEventHandler Error25Alert;
        public event AlertEventHandler Error26Alert;
        public event AlertEventHandler Error27Alert;
        public event AlertEventHandler Error28Alert;
        public event AlertEventHandler Error29Alert;
        public event AlertEventHandler Error30Alert;
        public event AlertEventHandler Error31Alert;
        public event AlertEventHandler Error32Alert;
        public event AlertEventHandler Error33Alert;
        public event AlertEventHandler Error34Alert;
        public event AlertEventHandler Error35Alert;
        public event AlertEventHandler Error36Alert;
        public event AlertEventHandler Error37Alert;
        public event AlertEventHandler Error38Alert;
        public event AlertEventHandler Error39Alert;
        public event AlertEventHandler Error40Alert;
        public event AlertEventHandler Error41Alert;
        public event AlertEventHandler Error42Alert;
        public event AlertEventHandler Error43Alert;
        public event AlertEventHandler Error44Alert;
        public event AlertEventHandler Error45Alert;
        public event AlertEventHandler Error46Alert;
        public event AlertEventHandler Error47Alert;
        public event AlertEventHandler Error48Alert;
        public event AlertEventHandler Error49Alert;
        public event AlertEventHandler Error50Alert;
        public event AlertEventHandler Error51Alert;
        public event AlertEventHandler Error52Alert;
        public event AlertEventHandler Error53Alert;
        public event AlertEventHandler Error54Alert;
        public event AlertEventHandler Error55Alert;
        public event AlertEventHandler Error56Alert;
        public event AlertEventHandler Error57Alert;
        public event AlertEventHandler Error58Alert;
        public event AlertEventHandler Error59Alert;
        public event AlertEventHandler Error60Alert;
        public event AlertEventHandler Error61Alert;
        public event AlertEventHandler Error62Alert;
        public event AlertEventHandler Error63Alert;
        public event AlertEventHandler Error64Alert;

        public event AlertEventHandler Warning1Alert;
        public event AlertEventHandler Warning2Alert;
        public event AlertEventHandler Warning3Alert;
        public event AlertEventHandler Warning4Alert;
        public event AlertEventHandler Warning5Alert;
        public event AlertEventHandler Warning6Alert;
        public event AlertEventHandler Warning7Alert;
        public event AlertEventHandler Warning8Alert;
        public event AlertEventHandler Warning9Alert;
        public event AlertEventHandler Warning10Alert;
        public event AlertEventHandler Warning11Alert;
        public event AlertEventHandler Warning12Alert;
        public event AlertEventHandler Warning13Alert;
        public event AlertEventHandler Warning14Alert;
        public event AlertEventHandler Warning15Alert;
        public event AlertEventHandler Warning16Alert;
        public event AlertEventHandler Warning17Alert;


        public event AlertEventHandler Error65Alert;
        public event AlertEventHandler Error66Alert;
        public event AlertEventHandler Error67Alert;
        public event AlertEventHandler Error68Alert;
        public event AlertEventHandler Error69Alert;
        public event AlertEventHandler Error70Alert;
        public event AlertEventHandler Error71Alert;
        public event AlertEventHandler Error72Alert;
        public event AlertEventHandler Error73Alert;
        public event AlertEventHandler Error74Alert;
        public event AlertEventHandler Error75Alert;
        public event AlertEventHandler Error76Alert;
        public event AlertEventHandler Error77Alert;
        public event AlertEventHandler Error78Alert;
        public event AlertEventHandler Error79Alert;
        public event AlertEventHandler Error80Alert;
        public event AlertEventHandler Error81Alert;
        public event AlertEventHandler Error82Alert;
        public event AlertEventHandler Error83Alert;
        public event AlertEventHandler Error84Alert;
        public event AlertEventHandler Error85Alert;
        public event AlertEventHandler Error86Alert;
        public event AlertEventHandler Error87Alert;
        public event AlertEventHandler Error88Alert;
        public event AlertEventHandler Error89Alert;


        #endregion

        #endregion

        #region::OnNotification

        private void tcClient_OnNotification(object sender, AdsNotificationEventArgs e)
        {
            try
            {
                e.DataStream.Position = e.Offset;
              //  Console.WriteLine(e.NotificationHandle);
                #region::gAgSensorReadOut_Notification

                if (e.NotificationHandle == gAg_sensorReadOut_connect.Compressor_Pressure_Level_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Compressor_Pressure_Level = Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Compressor_Pressure_LevelAlert = (Math.Round((gAg_sensorReadOut.Compressor_Pressure_Level), 2)).ToString();
                        Compressor_Pressure_LevelAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Filt_O2_Level_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Filt_O2_Level = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filt_O2_LevelAlert = (Math.Round((gAg_sensorReadOut.Filt_O2_Level), 2)).ToString();
                        Filt_O2_LevelAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Inertgas_Pressure_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Inertgas_Pressure = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Inertgas_PressureAlert = (Math.Round((gAg_sensorReadOut.Inertgas_Pressure), 2)).ToString();
                        Inertgas_PressureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Inertgas_Airflow_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Inertgas_Airflow = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Inertgas_AirflowAlert = (Math.Round((gAg_sensorReadOut.Inertgas_Airflow), 2)).ToString();
                        Inertgas_AirflowAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.PC_Oxygen_Level_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.PC_Oxygen_Level = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Oxygen_LevelAlert = (Math.Round((gAg_sensorReadOut.PC_Oxygen_Level), 2)).ToString();
                        PC_Oxygen_LevelAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Thermocouple_Reading_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Thermocouple_Reading = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Thermocouple_ReadingAlert = (Math.Round((gAg_sensorReadOut.Thermocouple_Reading), 2)).ToString();
                        Thermocouple_ReadingAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Thermocouple_Reading_2_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Thermocouple_Reading_2 = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Thermocouple_Reading_2Alert = (Math.Round((gAg_sensorReadOut.Thermocouple_Reading_2), 2)).ToString();
                        Thermocouple_Reading_2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == gAg_sensorReadOut_connect.ScannerTemperature_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.ScannerTemperature = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ScannerTemperatureAlert = (Math.Round((gAg_sensorReadOut.ScannerTemperature), 2)).ToString();
                        ScannerTemperatureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Blower_Airflow_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Blower_Airflow = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Blower_AirflowAlert = (Math.Round((gAg_sensorReadOut.Blower_Airflow), 2)).ToString();
                        Blower_AirflowAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.Blower_Pressure_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.Blower_Pressure = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Blower_PressureAlert = (Math.Round((gAg_sensorReadOut.Blower_Pressure), 2)).ToString();
                        Blower_PressureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.PC_Pressure_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.PC_Pressure = (float)Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_PressureAlert = (Math.Round((gAg_sensorReadOut.PC_Pressure), 2)).ToString();
                        PC_PressureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.DiffPressure_F1_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.DiffPressure_F1 = Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DiffPressure_F1Alert = (Math.Round((gAg_sensorReadOut.DiffPressure_F1), 2)).ToString();
                        DiffPressure_F1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.DiffPressure_F2_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.DiffPressure_F2 = Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DiffPressure_F2Alert = (Math.Round((gAg_sensorReadOut.DiffPressure_F2), 2)).ToString();
                        DiffPressure_F2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gAg_sensorReadOut_connect.PC_Temperature_Connect)
                {
                    try
                    {
                        gAg_sensorReadOut.PC_Temperature = Adsreader.ReadDouble();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_TemperatureAlert = (Math.Round((gAg_sensorReadOut.PC_Temperature), 2)).ToString();
                        PC_TemperatureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                #endregion

                #region::gAxisFeedback_Notification

                else if (e.NotificationHandle == gaxisFeedback_connect.Axes_Powered_Connect)
                {
                    try
                    {
                        gaxisFeedback.Axes_Powered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Axes_PoweredAlert = gaxisFeedback.Axes_Powered;
                        Axes_PoweredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.AxisInError_Connect)
                {
                    try
                    {
                        gaxisFeedback.AxisInError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.AxisInErrorAlert = gaxisFeedback.AxisInError;
                        AxisInErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.DispaxisErrID_Connect)
                {
                    try
                    {
                        gaxisFeedback.DispaxisErrID = Adsreader.ReadUInt32().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispaxisErrIDAlert = gaxisFeedback.DispaxisErrID;
                        DispaxisErrIDAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.DispenableError_Connect)
                {
                    try
                    {
                        gaxisFeedback.DispenableError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispenableErrorAlert = gaxisFeedback.DispenableError;
                        DispenableErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Disp_BottomHomed_Connect)
                {
                    try
                    {
                        gaxisFeedback.Disp_BottomHomed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_BottomHomedAlert = gaxisFeedback.Disp_BottomHomed;
                        Disp_BottomHomedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Disp_Homed_Connect)
                {
                    try
                    {
                        gaxisFeedback.Disp_Homed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_HomedAlert = gaxisFeedback.Disp_Homed;
                        Disp_HomedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_Motor_Temperature_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_Motor_Temperature = (Math.Round(Convert.ToDouble(Adsreader.ReadInt16()), 1)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_Motor_TemperatureAlert = gaxisFeedback.D_Motor_Temperature;
                        D_Motor_TemperatureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_ReadPosition_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_ReadPosition = (Math.Round((Adsreader.ReadDouble()), 3)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_ReadPositionAlert = gaxisFeedback.D_ReadPosition;
                        D_ReadPositionAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_ReadTorque_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_ReadTorque = (Math.Round(Adsreader.ReadSingle(), 1)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_ReadTorqueAlert = gaxisFeedback.D_ReadTorque;
                        D_ReadTorqueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Error_Ack_Done_Connect)
                {
                    try
                    {
                        gaxisFeedback.Error_Ack_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error_Ack_DoneAlert = gaxisFeedback.Error_Ack_Done;
                        Error_Ack_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Error_Reset_Done_Connect)
                {
                    try
                    {
                        gaxisFeedback.Error_Reset_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error_Reset_DoneAlert = gaxisFeedback.Error_Reset_Done;
                        Error_Reset_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.RecoaterRight_Homing_Done_Connect)
                {
                    try
                    {
                        gaxisFeedback.RecoaterRight_Homing_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoaterRight_Homing_DoneAlert = gaxisFeedback.RecoaterRight_Homing_Done;
                        RecoaterRight_Homing_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Recoater_Homing_Done_Connect)
                {
                    try
                    {
                        gaxisFeedback.Recoater_Homing_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Recoater_Homing_DoneAlert = gaxisFeedback.Recoater_Homing_Done;
                        Recoater_Homing_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.RecoaxisErrID_Connect)
                {
                    try
                    {
                        gaxisFeedback.RecoaxisErrID = Adsreader.ReadUInt32().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoaxisErrIDAlert = gaxisFeedback.RecoaxisErrID;
                        RecoaxisErrIDAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.RecoenableError_Connect)
                {
                    try
                    {
                        gaxisFeedback.RecoenableError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoenableErrorAlert = gaxisFeedback.RecoenableError;
                        RecoenableErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Reset_Done_Connect)
                {
                    try
                    {
                        gaxisFeedback.Reset_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Reset_DoneAlert = gaxisFeedback.Reset_Done;
                        Reset_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_Motor_Temperature_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_Motor_Temperature = (Math.Round(Convert.ToDouble(Adsreader.ReadInt16()), 1)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_Motor_TemperatureAlert = gaxisFeedback.R_Motor_Temperature;
                        R_Motor_TemperatureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_ReadPosition_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_ReadPosition = (Math.Round((Adsreader.ReadDouble()), 3)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_ReadPositionAlert = gaxisFeedback.R_ReadPosition;
                        R_ReadPositionAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_ReadTorque_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_ReadTorque = (Math.Round(Adsreader.ReadSingle(), 1)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_ReadTorqueAlert = gaxisFeedback.R_ReadTorque;
                        R_ReadTorqueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.ZaxisErrID_Connect)
                {
                    try
                    {
                        gaxisFeedback.ZaxisErrID = Adsreader.ReadUInt32().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ZaxisErrIDAlert = gaxisFeedback.ZaxisErrID;
                        ZaxisErrIDAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.ZenableError_Connect)
                {
                    try
                    {
                        gaxisFeedback.ZenableError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ZenableErrorAlert = gaxisFeedback.ZenableError;
                        ZenableErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_BottomHomed_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_BottomHomed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_BottomHomedAlert = gaxisFeedback.Z_BottomHomed;
                        Z_BottomHomedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_Homing_Done_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_Homing_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_Homing_DoneAlert = gaxisFeedback.Z_Homing_Done;
                        Z_Homing_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_Motor_Temperature_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_Motor_Temperature = (Math.Round(Convert.ToDouble(Adsreader.ReadInt16()), 1)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_Motor_TemperatureAlert = gaxisFeedback.Z_Motor_Temperature;
                        Z_Motor_TemperatureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_ReadPosition_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_ReadPosition = (Math.Round((Adsreader.ReadDouble()), 3)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_ReadPositionAlert = gaxisFeedback.Z_ReadPosition;
                        Z_ReadPositionAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_ReadTorque_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_ReadTorque = (Math.Round(Adsreader.ReadSingle(), 3)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_ReadTorqueAlert = gaxisFeedback.Z_ReadTorque;
                        Z_ReadTorqueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_NcAxisError_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_NcAxisError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_NcAxisErrorAlert = gaxisFeedback.Z_NcAxisError;
                        Z_NcAxisErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_NcAxisError_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_NcAxisError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_NcAxisErrorAlert = gaxisFeedback.R_NcAxisError;
                        R_NcAxisErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_NcAxisError_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_NcAxisError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_NcAxisErrorAlert = gaxisFeedback.D_NcAxisError;
                        D_NcAxisErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_AxisStatus_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_AxisStatus = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_AxisStatusAlert = gaxisFeedback.Z_AxisStatus;
                        Z_AxisStatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_AxisStatus_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_AxisStatus = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_AxisStatusAlert = gaxisFeedback.D_AxisStatus;
                        D_AxisStatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_AxisStatus_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_AxisStatus = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_AxisStatusAlert = gaxisFeedback.R_AxisStatus;
                        R_AxisStatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_BB_Triggered_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_BB_Triggered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_BB_TriggeredAlert = gaxisFeedback.Z_BB_Triggered;
                        Z_BB_TriggeredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_BB_Triggered_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_BB_Triggered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_BB_TriggeredAlert = gaxisFeedback.D_BB_Triggered;
                        D_BB_TriggeredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_RH_Triggered_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_RH_Triggered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_RH_TriggeredAlert = gaxisFeedback.R_RH_Triggered;
                        R_RH_TriggeredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_TB_Triggered_Connect)
                {
                    try
                    {
                        gaxisFeedback.Z_TB_Triggered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_TB_TriggeredAlert = gaxisFeedback.Z_TB_Triggered;
                        Z_TB_TriggeredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.D_TB_Triggered_Connect)
                {
                    try
                    {
                        gaxisFeedback.D_TB_Triggered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_TB_TriggeredAlert = gaxisFeedback.D_TB_Triggered;
                        D_TB_TriggeredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.R_LH_Triggered_Connect)
                {
                    try
                    {
                        gaxisFeedback.R_LH_Triggered = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_LH_TriggeredAlert = gaxisFeedback.R_LH_Triggered;
                        R_LH_TriggeredAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.All_Error_OK_Connect)
                {
                    try
                    {
                        gaxisFeedback.All_Error_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.All_Error_OKAlert = gaxisFeedback.All_Error_OK;
                        All_Error_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == gaxisFeedback_connect.All_Filtration_Valvs_OK_connect)
                {
                    try
                    {
                        gaxisFeedback.All_Filtration_Valvs_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.All_Filtration_Valvs_OKAlert = gaxisFeedback.All_Filtration_Valvs_OK;
                        All_Filtration_Valvs_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Filter_1_Clogged_connect)
                {
                    try
                    {
                        gaxisFeedback.Filter_1_Clogged = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_CloggedAlert = gaxisFeedback.Filter_1_Clogged;
                        Filter_1_CloggedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Filter_2_Clogged_connect)
                {
                    try
                    {
                        gaxisFeedback.Filter_2_Clogged = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_CloggedAlert = gaxisFeedback.Filter_2_Clogged;
                        Filter_2_CloggedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PowderEmpty_connect)
                {
                    try
                    {
                        gaxisFeedback.PowderEmpty = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PowderEmptyAlert = gaxisFeedback.PowderEmpty;
                        PowderEmptyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.RFS_Flooding_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.RFS_Flooding_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RFS_Flooding_ONAlert = gaxisFeedback.RFS_Flooding_ON;
                        RFS_Flooding_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PC_FloodingHP_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.PC_FloodingHP_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_FloodingHP_ONAlert = gaxisFeedback.PC_FloodingHP_ON;
                        PC_FloodingHP_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PC_FloodingLP_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.PC_FloodingLP_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_FloodingLP_ONAlert = gaxisFeedback.PC_FloodingLP_ON;
                        PC_FloodingLP_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }


                else if (e.NotificationHandle == gaxisFeedback_connect.ScannerCoolingFan_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.ScannerCoolingFan_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ScannerCoolingFan_ONAlert = gaxisFeedback.ScannerCoolingFan_ON;
                        ScannerCoolingFan_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.InflatableSeal_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.InflatableSeal_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.InflatableSeal_ONAlert = gaxisFeedback.InflatableSeal_ON;
                        InflatableSeal_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PC_O2Exhaust_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.PC_O2Exhaust_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_O2_exhaustONAlert = gaxisFeedback.PC_O2Exhaust_ON;
                        PC_O2_exhaustONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PC_PressureExhaust_ON_connect)
                {
                    try
                    {
                        gaxisFeedback.PC_PressureExhaust_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_PressureExhaust_ONAlert = gaxisFeedback.PC_PressureExhaust_ON;
                        PC_PressureExhaust_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.O2_Below_2_connect)
                {
                    try
                    {
                        gaxisFeedback.O2_Below_2 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.O2_Below_2Alert = gaxisFeedback.O2_Below_2;
                        O2_Below_2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Z_In_ReadyMode_connect)
                {
                    try
                    {
                        gaxisFeedback.Z_In_ReadyMode = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_In_ReadyModeAlert = gaxisFeedback.Z_In_ReadyMode;
                        Z_In_ReadyModeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Disp_In_ReadyMode_connect)
                {
                    try
                    {
                        gaxisFeedback.Disp_In_ReadyMode = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_In_ReadyModeAlert = gaxisFeedback.Disp_In_ReadyMode;
                        Disp_In_ReadyModeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Reco_In_ReadyMode_connect)
                {
                    try
                    {
                        gaxisFeedback.Reco_In_ReadyMode = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Reco_In_ReadyModeAlert = gaxisFeedback.Reco_In_ReadyMode;
                        Reco_In_ReadyModeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Pc_Depressurized_connect)
                {
                    try
                    {
                        gaxisFeedback.Pc_Depressurized = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Pc_DepressurizedAlert = gaxisFeedback.Pc_Depressurized;
                        Pc_DepressurizedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Filter_1_Clogging_Alert_connect)
                {
                    try
                    {
                        gaxisFeedback.Filter_1_Clogging_Alert = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_Clogging_Alert_Alert = gaxisFeedback.Filter_1_Clogging_Alert;
                        Filter_1_Clogging_Alert_Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.Filter_2_Clogging_Alert_connect)
                {
                    try
                    {
                        gaxisFeedback.Filter_2_Clogging_Alert = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_Clogging_Alert_Alert = gaxisFeedback.Filter_2_Clogging_Alert;
                        Filter_2_Clogging_Alert_Alert(new object(), alertEventArgs);
                    }
                    catch { }

                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PC_Glove_Door_Closed_connect)
                {
                    try
                    {
                        gaxisFeedback.PC_Glove_Door_Closed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Glove_Door_Closed_Alert = gaxisFeedback.PC_Glove_Door_Closed;
                        PC_Glove_DoorClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == gaxisFeedback_connect.PC_Main_Door_Closed_Connect)
                {
                    try
                    {
                        gaxisFeedback.PC_Main_Door_Closed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Main_Door_Closed_Alert = gaxisFeedback.PC_Main_Door_Closed;
                        PC_Main_Door_ClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == gaxisFeedback_connect.start_sintering_connect)
                {
                    try
                    {
                        gaxisFeedback.start_sintering = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.start_sintering_Alert = gaxisFeedback.start_sintering;
                        start_sintering_Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }else if (e.NotificationHandle == gaxisFeedback_connect.Inert_gas_selection_not_done_connect)
                {
                    try
                    {
                        gaxisFeedback.Inert_gas_selection_not_done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Inert_gas_selection_not_done_Alert = gaxisFeedback.Inert_gas_selection_not_done;
                        Inert_gas_selection_not_done_Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }else if (e.NotificationHandle == gaxisFeedback_connect.filter_selection_not_done_connect)
                {
                    try
                    {
                        gaxisFeedback.filter_selection_not_done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.filter_selection_not_done_Alert = gaxisFeedback.filter_selection_not_done;
                        filter_selection_not_done_Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                #endregion

                #region::gHmiControl_Notification



                else if (e.NotificationHandle == ghmiControl_connect.AckAxisError_Connect)
                {
                    try
                    {
                        ghmiControl.AckAxisError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.AckAxisErrorAlert = ghmiControl.AckAxisError;
                        AckAxisErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.All_Flooding_On_Connect)
                {
                    try
                    {
                        ghmiControl.All_Flooding_On = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.All_Flooding_OnAlert = ghmiControl.All_Flooding_On;
                        All_Flooding_OnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ArgonBottleOn_Connect)
                {
                    try
                    {
                        ghmiControl.ArgonBottleOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ArgonBottleOnAlert = ghmiControl.ArgonBottleOn;
                        ArgonBottleOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.AxisRelease_Connect)
                {
                    try
                    {
                        ghmiControl.AxisRelease = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.AxisReleaseAlert = ghmiControl.AxisRelease;
                        AxisReleaseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.BlowerOn_Connect)
                {
                    try
                    {
                        ghmiControl.BlowerOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.BlowerOnAlert = ghmiControl.BlowerOn;
                        BlowerOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Bypass_OxySafety_Connect)
                {
                    try
                    {
                        ghmiControl.Bypass_OxySafety = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Bypass_OxySafetyAlert = ghmiControl.Bypass_OxySafety;
                        Bypass_OxySafetyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.CancelStart_Connect)
                {
                    try
                    {
                        ghmiControl.CancelStart = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.CancelStartAlert = ghmiControl.CancelStart;
                        CancelStartAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ControlVoltageOn_Connect)
                {
                    try
                    {
                        ghmiControl.ControlVoltageOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ControlVoltageOnAlert = ghmiControl.ControlVoltageOn;
                        ControlVoltageOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispHalt_Connect)
                {
                    try
                    {
                        ghmiControl.DispHalt = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispHaltAlert = ghmiControl.DispHalt;
                        DispHaltAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispHome_Connect)
                {
                    try
                    {
                        ghmiControl.DispHome = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispHomeAlert = ghmiControl.DispHome;
                        DispHomeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispJogNeg_Connect)
                {
                    try
                    {
                        ghmiControl.DispJogNeg = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispJogNegAlert = ghmiControl.DispJogNeg;
                        DispJogNegAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispJogPos_Connect)
                {
                    try
                    {
                        ghmiControl.DispJogPos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispJogPosAlert = ghmiControl.DispJogPos;
                        DispJogPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispNJog_by_Pos_Connect)
                {
                    try
                    {
                        ghmiControl.DispNJog_by_Pos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispNJog_by_PosAlert = ghmiControl.DispNJog_by_Pos;
                        DispNJog_by_PosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispPJog_by_Pos_Connect)
                {
                    try
                    {
                        ghmiControl.DispPJog_by_Pos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispPJog_by_PosAlert = ghmiControl.DispPJog_by_Pos;
                        DispPJog_by_PosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DispStop_Connect)
                {
                    try
                    {
                        ghmiControl.DispStop = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispStopAlert = ghmiControl.DispStop;
                        DispStopAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.DoorLock_Connect)
                {
                    try
                    {
                        ghmiControl.DoorLock = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DoorLockAlert = ghmiControl.DoorLock;
                        DoorLockAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Drive_Reset_Connect)
                {
                    try
                    {
                        ghmiControl.Drive_Reset = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Drive_ResetAlert = ghmiControl.Drive_Reset;
                        Drive_ResetAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Hard_Stop_Connect)
                {
                    try
                    {
                        ghmiControl.Hard_Stop = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Hard_StopAlert = ghmiControl.Hard_Stop;
                        Hard_StopAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.HeaterOn_Connect)
                {
                    try
                    {
                        ghmiControl.HeaterOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.HeaterOnAlert = ghmiControl.HeaterOn;
                        HeaterOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.InertGasFlood_Connect)
                {
                    try
                    {
                        ghmiControl.InertGasFlood = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.InertGasFloodAlert = ghmiControl.InertGasFlood;
                        InertGasFloodAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ManualLaserOn_Connect)
                {
                    try
                    {
                        ghmiControl.ManualLaserOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ManualLaserOnAlert = ghmiControl.ManualLaserOn;
                        ManualLaserOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Pause_Print_Connect)
                {
                    try
                    {
                        ghmiControl.Pause_Print = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Pause_PrintAlert = ghmiControl.Pause_Print;
                        Pause_PrintAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PCIllumination_Connect)
                {
                    try
                    {
                        ghmiControl.PCIllumination = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PCIlluminationAlert = ghmiControl.PCIllumination;
                        PCIlluminationAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PC_CoolingFan_Connect)
                {
                    try
                    {
                        ghmiControl.PC_CoolingFan = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_CoolingFanAlert = ghmiControl.PC_CoolingFan;
                        PC_CoolingFanAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Platform_Leveling_Connect)
                {
                    try
                    {
                        ghmiControl.Platform_Leveling = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Platform_LevelingAlert = ghmiControl.Platform_Leveling;
                        Platform_LevelingAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoHalt_Connect)
                {
                    try
                    {
                        ghmiControl.RecoHalt = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoHaltAlert = ghmiControl.RecoHalt;
                        RecoHaltAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoLeftHome_Connect)
                {
                    try
                    {
                        ghmiControl.RecoLeftHome = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoLeftHomeAlert = ghmiControl.RecoLeftHome;
                        RecoLeftHomeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoRightHome_Connect)
                {
                    try
                    {
                        ghmiControl.RecoRightHome = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoRightHomeAlert = ghmiControl.RecoRightHome;
                        RecoRightHomeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoJogNeg_Connect)
                {
                    try
                    {
                        ghmiControl.RecoJogNeg = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoJogNegAlert = ghmiControl.RecoJogNeg;
                        RecoJogNegAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoJogPos_Connect)
                {
                    try
                    {
                        ghmiControl.RecoJogPos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoJogPosAlert = ghmiControl.RecoJogPos;
                        RecoJogPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoNJog_by_Pos_Connect)
                {
                    try
                    {
                        ghmiControl.RecoNJog_by_Pos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoNJog_by_PosAlert = ghmiControl.RecoNJog_by_Pos;
                        RecoNJog_by_PosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoPJog_by_Pos_Connect)
                {
                    try
                    {
                        ghmiControl.RecoPJog_by_Pos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoPJog_by_PosAlert = ghmiControl.RecoPJog_by_Pos;
                        RecoPJog_by_PosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RecoStop_Connect)
                {
                    try
                    {
                        ghmiControl.RecoStop = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StopAxisRecoAlert = ghmiControl.RecoStop;
                        StopAxisRecoAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Reset_All_Connect)
                {
                    try
                    {
                        ghmiControl.Reset_All = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Reset_AllAlert = ghmiControl.Reset_All;
                        Reset_AllAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Resume_Print_Connect)
                {
                    try
                    {
                        ghmiControl.Resume_Print = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Resume_PrintAlert = ghmiControl.Resume_Print;
                        Resume_PrintAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.RFS_Flooding_On_Connect)
                {
                    try
                    {
                        ghmiControl.RFS_Flooding = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RFS_FloodingAlert = ghmiControl.RFS_Flooding;
                        RFS_FloodingAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ServAll_Flooding_OFF_Connect)
                {
                    try
                    {
                        ghmiControl.ServAll_Flooding_OFF = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ServAll_Flooding_OFFAlert = ghmiControl.ServAll_Flooding_OFF;
                        ServAll_Flooding_OFFAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ServAxisRelease_Connect)
                {
                    try
                    {
                        ghmiControl.ServAxisRelease = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ServAxisReleaseAlert = ghmiControl.ServAxisRelease;
                        ServAxisReleaseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.SievingUnit_InertGasFlood_Connect)
                {
                    try
                    {
                        ghmiControl.SievingUnit_InertGasFlood = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.SievingUnit_InertGasFloodAlert = ghmiControl.SievingUnit_InertGasFlood;
                        SievingUnit_InertGasFloodAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.StartPrint_Connect)
                {
                    try
                    {
                        ghmiControl.StartPrint = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StartPrintAlert = ghmiControl.StartPrint;
                        StartPrintAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.StopAxisDisp_Connect)
                {
                    try
                    {
                        ghmiControl.StopAxisDisp = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StopAxisDispAlert = ghmiControl.StopAxisDisp;
                        StopAxisDispAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.StopAxisReco_Connect)
                {
                    try
                    {
                        ghmiControl.StopAxisReco = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StopAxisRecoAlert = ghmiControl.StopAxisReco;
                        StopAxisRecoAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.StopAxis_Connect)
                {
                    try
                    {
                        ghmiControl.StopAxis = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StopAxisAlert = ghmiControl.StopAxis;
                        StopAxisAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.StopAxis_Connect)
                {
                    try
                    {
                        ghmiControl.StopAxis = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StopAxisAlert = ghmiControl.StopAxis;
                        StopAxisAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.StopPrint_Connect)
                {
                    try
                    {
                        ghmiControl.StopPrint = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.StopPrintAlert = ghmiControl.StopPrint;
                        StopPrintAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ZaxisHome_Connect)
                {
                    try
                    {
                        ghmiControl.ZaxisHome = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ZaxisHomeAlert = ghmiControl.ZaxisHome;
                        ZaxisHomeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_BB_To_BH_Connect)
                {
                    try
                    {
                        ghmiControl.Z_BB_To_BH = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_BB_To_BHAlert = ghmiControl.Z_BB_To_BH;
                        Z_BB_To_BHAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_Halt_Connect)
                {
                    try
                    {
                        ghmiControl.Z_Halt = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_HaltAlert = ghmiControl.Z_Halt;
                        Z_HaltAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_JogNeg_Connect)
                {
                    try
                    {
                        ghmiControl.Z_JogNeg = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_JogNegAlert = ghmiControl.Z_JogNeg;
                        Z_JogNegAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_JogPos_Connect)
                {
                    try
                    {
                        ghmiControl.Z_JogPos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_JogPosAlert = ghmiControl.Z_JogPos;
                        Z_JogPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_NJogbyPos_Connect)
                {
                    try
                    {
                        ghmiControl.Z_NJogbyPos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_NJogbyPosAlert = ghmiControl.Z_NJogbyPos;
                        Z_NJogbyPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_PJogbyPos_Connect)
                {
                    try
                    {
                        ghmiControl.Z_PJogbyPos = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_PJogbyPosAlert = ghmiControl.Z_PJogbyPos;
                        Z_PJogbyPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_Stop_Connect)
                {
                    try
                    {
                        ghmiControl.Z_Stop = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_StopAlert = ghmiControl.Z_Stop;
                        Z_StopAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Z_TB_To_TH_Connect)
                {
                    try
                    {
                        ghmiControl.Z_TB_To_TH = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_TB_To_THAlert = ghmiControl.Z_TB_To_TH;
                        Z_TB_To_THAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.HomeAll_Connect)
                {
                    try
                    {
                        ghmiControl.HomeAll = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.HomeAllAlert = ghmiControl.HomeAll;
                        HomeAllAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.GloveDoorLock_Connect)
                {
                    try
                    {
                        ghmiControl.GloveDoorLock = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.GloveDoorLockAlert = ghmiControl.GloveDoorLock;
                        GloveDoorLockAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.HeaterOn_Connect)
                {
                    try
                    {
                        ghmiControl.HeaterOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.HeaterOnAlert = ghmiControl.HeaterOn;
                        HeaterOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PCflooding_At_HP_Connect)
                {
                    try
                    {
                        ghmiControl.PCflooding_At_HP = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PCflooding_At_HPAlert = ghmiControl.PCflooding_At_HP;
                        PCflooding_At_HPAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PCflooding_At_LP_Connect)
                {
                    try
                    {
                        ghmiControl.PCflooding_At_LP = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PCflooding_At_LPAlert = ghmiControl.PCflooding_At_LP;
                        PCflooding_At_LPAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ScannerAirSupplay_Connect)
                {
                    try
                    {
                        ghmiControl.ScannerAirSupplay = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ScannerAirSupplayAlert = ghmiControl.ScannerAirSupplay;
                        ScannerAirSupplayAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PC_O2_exhaustON_Connect)
                {
                    try
                    {
                        ghmiControl.PC_O2_exhaustON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_O2_exhaustONAlert = ghmiControl.PC_O2_exhaustON;
                        PC_O2_exhaustONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PC_Pressure_exhaustON_Connect)
                {
                    try
                    {
                        ghmiControl.PC_Pressure_exhaustON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Pressure_exhaustONAlert = ghmiControl.PC_Pressure_exhaustON;
                        PC_Pressure_exhaustONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.InflatableSealAirON_Connect)
                {
                    try
                    {
                        ghmiControl.InflatableSealAirON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.InflatableSealAirONAlert = ghmiControl.InflatableSealAirON;
                        InflatableSealAirONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.JobPreparation_Connect)
                {
                    try
                    {
                        ghmiControl.JobPreparation = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.JobPreparationAlert = ghmiControl.JobPreparation;
                        JobPreparationAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.OxLt2_Connect)
                {
                    try
                    {
                        ghmiControl.OxLt2 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.OxLt2Alert = ghmiControl.OxLt2;
                        OxLt2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.OxLt5_Connect)
                {
                    try
                    {
                        ghmiControl.OxLt5 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.OxLt5Alert = ghmiControl.OxLt5;
                        OxLt5Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.OxLt17_Connect)
                {
                    try
                    {
                        ghmiControl.OxLt17 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.OxLt17Alert = ghmiControl.OxLt17;
                        OxLt17Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.OxLt19_Connect)
                {
                    try
                    {
                        ghmiControl.OxLt19 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.OxLt19Alert = ghmiControl.OxLt19;
                        OxLt19Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Heater_ON_AfterBuild_Connect)
                {
                    try
                    {
                        ghmiControl.Heater_ON_AfterBuild = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Heater_ON_AfterBuildAlert = ghmiControl.Heater_ON_AfterBuild;
                        Heater_ON_AfterBuildAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Blower_ON_AfterBuild_Connect)
                {
                    try
                    {
                        ghmiControl.Blower_ON_AfterBuild = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Blower_ON_AfterBuildAlert = ghmiControl.Blower_ON_AfterBuild;
                        Blower_ON_AfterBuildAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                
                else if (e.NotificationHandle == ghmiControl_connect.Flooding_ON_AfterBuild_Connect)
                {
                    try
                    {
                        ghmiControl.Flooding_ON_AfterBuild = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Flooding_ON_AfterBuildAlert = ghmiControl.Flooding_ON_AfterBuild;
                        Flooding_ON_AfterBuildAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Auto_Blower_Control_Connect)
                {
                    try
                    {
                        ghmiControl.Auto_Blower_Control = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Auto_Blower_ControlAlert = ghmiControl.Auto_Blower_Control;
                        Auto_Blower_ControlAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ADS_Build_TopLim_Connect)
                {
                    try
                    {
                        ghmiControl.ADS_Build_TopLim = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ADS_Build_TopLimAlert = ghmiControl.ADS_Build_BottomLim;
                        ADS_Build_TopLimAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ADS_Build_BottomLim_Connect)
                {
                    try
                    {
                        ghmiControl.ADS_Build_BottomLim = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ADS_Build_BottomLimAlert = ghmiControl.ADS_Build_BottomLim;
                        ADS_Build_BottomLimAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ADS_Dispenser_TopLim_Connect)
                {
                    try
                    {
                        ghmiControl.ADS_Dispenser_TopLim = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ADS_Dispenser_TopLimAlert = ghmiControl.ADS_Dispenser_TopLim;
                        ADS_Dispenser_TopLimAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ADS_Dispenser_BottomLim_Connect)
                {
                    try
                    {
                        ghmiControl.ADS_Dispenser_BottomLim = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ADS_Dispenser_BottomLimAlert = ghmiControl.ADS_Dispenser_BottomLim;
                        ADS_Dispenser_BottomLimAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ADS_Recoater_LeftLim_Connect)
                {
                    try
                    {
                        ghmiControl.ADS_Recoater_LeftLim = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ADS_Recoater_LeftLimAlert = ghmiControl.ADS_Recoater_LeftLim;
                        ADS_Recoater_LeftLimAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ADS_Recoater_RightLim_Connect)
                {
                    try
                    {
                        ghmiControl.ADS_Recoater_RightLim = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ADS_Recoater_RightLimAlert = ghmiControl.ADS_Recoater_RightLim;
                        ADS_Recoater_RightLimAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PC_Depressurize_Connect)
                {
                    try
                    {
                        ghmiControl.PC_Depressurize = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_DedepressurizeAlert = ghmiControl.PC_Depressurize;
                        PC_De_DepressurizeAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.PowderCleaningValve_Connect)
                {
                    try
                    {
                        ghmiControl.PowderCleaningValve = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PowderCleaningAlert = ghmiControl.PowderCleaningValve;
                        PowderCleaningAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Single_Filter_Selection_Connect)
                {
                    try
                    {
                        ghmiControl.Single_Filter_Selection = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.SingleFilterAlert = ghmiControl.Single_Filter_Selection;
                        SingleFilterAlertAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.Dual_Filter_Selection_Connect)
                {
                    try
                    {
                        ghmiControl.Dual_Filter_Selection = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DualFilterAlert = ghmiControl.Dual_Filter_Selection;
                        Dual_Filter_Selection(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.N2GasSelectedConnect)
                {
                    try
                    {
                        ghmiControl.N2GasSelected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.N2GasSelectedAlert = ghmiControl.N2GasSelected;
                        N2GasSelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.ArgonGasSelectedConnect)
                {
                    try
                    {
                        ghmiControl.ArgonGasSelected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ArgonGasSelectedAlert = ghmiControl.ArgonGasSelected;
                        ArgonGasSelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == ghmiControl_connect.layer_execution_ended_Connect)
                {
                    try
                    {
                        ghmiControl.layer_execution_ended = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.layer_execution_ended = ghmiControl.layer_execution_ended;
                        layer_execution_ended_Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiControl_connect.layer_execution_started_Connect)
                {
                    try
                    {
                        ghmiControl.layer_execution_started = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.layer_execution_started = ghmiControl.layer_execution_started;
                        layer_execution_started_Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == ghmiControl_connect.Active_Configuration_Connect)
                {
                    try
                    {
                        ghmiControl.ActiveConfiguration = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ActivateConfigurationAlert = ghmiControl.ActiveConfiguration;
                        ActiveConfigurationAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                #endregion

                #region::gHmiParam_Notification

                else if (e.NotificationHandle == ghmiParam_connect.BlowerSpeed_Connect)
                {
                    try
                    {
                        ghmiParam.BlowerSpeed = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.BlowerSpeedAlert = ghmiParam.BlowerSpeed;
                        BlowerSpeedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.DispJogPos_Connect)
                {
                    try
                    {
                        ghmiParam.DispJogPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispJogPosparamAlert = ghmiParam.DispJogPos;
                        DispJogPosparamAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.DispVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.DispVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DispVelocityAlert = ghmiParam.DispVelocity;
                        DispVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Heater_Temp_Connect)
                {
                    try
                    {
                        ghmiParam.Heater_Temp = (Math.Round(Adsreader.ReadDouble(), 2)).ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Heater_TempAlert = ghmiParam.Heater_Temp;
                        Heater_TempAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.PCoxyThresholdValue_Connect)
                {
                    try
                    {
                        ghmiParam.PCoxyThresholdValue = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PCoxyThresholdValueAlert = ghmiParam.PCoxyThresholdValue;
                        PCoxyThresholdValueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.PCpressureValue_Connect)
                {
                    try
                    {
                        ghmiParam.PCpressureValue = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PCpressureValueAlert = ghmiParam.PCpressureValue;
                        PCpressureValueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.RecoJogPos_Connect)
                {
                    try
                    {
                        ghmiParam.RecoJogPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoJogPosparamAlert = ghmiParam.RecoJogPos;
                        RecoJogPosparamAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.RecoVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.RecoVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoVelocityAlert = ghmiParam.RecoVelocity;
                        RecoVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.SetOxygen_Connect)
                {
                    try
                    {
                        ghmiParam.SetOxygen = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.SetOxygenAlert = ghmiParam.SetOxygen;
                        SetOxygenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.TimeDelay_Connect)
                {
                    try
                    {
                        ghmiParam.TimeDelay = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.TimeDelayAlert = ghmiParam.TimeDelay;
                        TimeDelayAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.ZaxJogPos_Connect)
                {
                    try
                    {
                        ghmiParam.ZaxJogPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ZaxJogPosparamAlert = ghmiParam.ZaxJogPos;
                        ZaxJogPosparamAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.ZaxVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.ZaxVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ZaxVelocityAlert = ghmiParam.ZaxVelocity;
                        ZaxVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Z_TorqueLimit_Connect)
                {
                    try
                    {
                        ghmiParam.Z_TorqueLimit = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_TorqueLimitAlert = ghmiParam.Z_TorqueLimit;
                        Z_TorqueLimitAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.R_TorqueLimit_Connect)
                {
                    try
                    {
                        ghmiParam.R_TorqueLimit = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_TorqueLimitAlert = ghmiParam.R_TorqueLimit;
                        R_TorqueLimitAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.D_TorqueLimit_Connect)
                {
                    try
                    {
                        ghmiParam.D_TorqueLimit = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_TorqueLimitAlert = ghmiParam.D_TorqueLimit;
                        D_TorqueLimitAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.PC_DoorThresholdValue_Connect)
                {
                    try
                    {
                        ghmiParam.PC_DoorThresholdValue = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_DoorThresholdValueAlert = ghmiParam.PC_DoorThresholdValue;
                        PC_DoorThresholdValueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Ads_Build_TopLimPos_Connect)
                {
                    try
                    {
                        ghmiParam.Ads_Build_TopLimPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Ads_Build_TopLimPosAlert = ghmiParam.Ads_Build_TopLimPos;
                        Ads_Build_TopLimPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Ads_Build_BottomLimPos_Connect)
                {
                    try
                    {
                        ghmiParam.Ads_Build_BottomLimPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Ads_Build_BottomLimPosAlert = ghmiParam.Ads_Build_BottomLimPos;
                        Ads_Build_BottomLimPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Ads_Dispenser_TopLimPos_Connect)
                {
                    try
                    {
                        ghmiParam.Ads_Dispenser_TopLimPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Ads_Dispenser_TopLimPosAlert = ghmiParam.Ads_Dispenser_TopLimPos;
                        Ads_Dispenser_TopLimPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Ads_Dispenser_BottomLimPos_Connect)
                {
                    try
                    {
                        ghmiParam.Ads_Dispenser_BottomLimPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Ads_Dispenser_BottomLimPosAlert = ghmiParam.Ads_Dispenser_BottomLimPos;
                        Ads_Dispenser_BottomLimPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Ads_Recoater_LeftLimPos_Connect)
                {
                    try
                    {
                        ghmiParam.Ads_Recoater_LeftLimPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Ads_Recoater_LeftLimPosAlert = ghmiParam.Ads_Recoater_LeftLimPos;
                        Ads_Recoater_LeftLimPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Ads_Recoater_RightLimPos_Connect)
                {
                    try
                    {
                        ghmiParam.Ads_Recoater_RightLimPos = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Ads_Recoater_RightLimPosAlert = ghmiParam.Ads_Recoater_RightLimPos;
                        Ads_Recoater_RightLimPosAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.SetPowderEmptyWarning_Connect)
                {
                    try
                    {
                        ghmiParam.SetPowderEmptyWarning = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.SetPowderEmptyWarningAlert = ghmiParam.SetPowderEmptyWarning;
                        SetPowderEmptyWarningAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Z_BL_Compensation_Connect)
                {
                    try
                    {
                        ghmiParam.Z_BL_Compensation = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_BL_CompensationAlert = ghmiParam.Z_BL_Compensation;
                        Z_BL_CompensationAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Disp_BL_Compensation_Connect)
                {
                    try
                    {
                        ghmiParam.Disp_BL_Compensation = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_BL_CompensationAlert = ghmiParam.Disp_BL_Compensation;
                        Disp_BL_CompensationAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Reco_BL_Compensation_Connect)
                {
                    try
                    {
                        ghmiParam.Reco_BL_Compensation = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Reco_BL_CompensationAlert = ghmiParam.Reco_BL_Compensation;
                        Reco_BL_CompensationAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == ghmiParam_connect.Filter_Clogging_Pressure_Connect)
                {
                    try
                    {
                        ghmiParam.Filter_Clogging_Pressure = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_Clogging_PressureAlert = ghmiParam.Filter_Clogging_Pressure;
                        Filter_Clogging_PressureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.Filter_Clogged_Pressure_Connect)
                {
                    try
                    {
                        ghmiParam.Filter_Clogged_Pressure = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_Clogged_PressureAlert = ghmiParam.Filter_Clogged_Pressure;
                        Filter_Clogged_PressureAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.Safe_DoorOpen_temp_Connect)
                {
                    try
                    {
                        ghmiParam.Safe_DoorOpen_temp = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Safe_DoorOpen_tempAlert = ghmiParam.Safe_DoorOpen_temp;
                        Safe_DoorOpen_tempAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.Safe_DoorOpen_Oxy_Connect)
                {
                    try
                    {
                        ghmiParam.Safe_DoorOpen_Oxy = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Safe_DoorOpen_OxyAlert = ghmiParam.Safe_DoorOpen_Oxy;
                        Safe_DoorOpen_OxyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.PC_Temp_ThresholdValue_Connect)
                {
                    try
                    {
                        ghmiParam.PC_Temp_ThresholdValue = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Temp_ThresholdValueAlert = ghmiParam.PC_Temp_ThresholdValue;
                        PC_Temp_ThresholdValueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.BlowerONlimit_Connect)
                {
                    try
                    {
                        ghmiParam.BlowerONlimit = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.BlowerONlimitAlert = ghmiParam.BlowerONlimit;
                        BlowerONlimitAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.BlowerOFFlimit_Connect)
                {
                    try
                    {
                        ghmiParam.BlowerOFFlimit = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.BlowerOFFlimitAlert = ghmiParam.BlowerOFFlimit;
                        BlowerOFFlimitAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.MaxVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.MaxVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.MaxVelocityAlert = ghmiParam.MaxVelocity;
                        MaxVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.MinVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.MinVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.MinVelocityAlert = ghmiParam.MinVelocity;
                        MinVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }



                else if (e.NotificationHandle == ghmiParam_connect.RecoMaxVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.RecoMaxVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoMaxVelocityAlert = ghmiParam.RecoMaxVelocity;
                        RecoMaxVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.RecoSafeVelocity_Connect)
                {
                    try
                    {
                        ghmiParam.RecoSafeVelocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RecoSafeVelocityAlert = ghmiParam.RecoSafeVelocity;
                        RecoSafeVelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.Z_axisDevConnect)
                {
                    try
                    {
                        ghmiParam.Z_axisDev = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_axisDevAlert = ghmiParam.Z_axisDev;
                        Z_axisDevAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.D_axisDevConnect)
                {
                    try
                    {
                        ghmiParam.D_axisDev = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_axisDevAlert = ghmiParam.D_axisDev;
                        D_axisDevAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == ghmiParam_connect.R_axisDevConnect)
                {
                    try
                    {
                        ghmiParam.R_axisDev = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_axisDevAlert = ghmiParam.R_axisDev;
                        R_axisDevAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                #endregion

                #region::Loop_Parameters_Notification

                else if (e.NotificationHandle == loopParameters_connect.CountDownValue_Connect)
                {
                    try
                    {
                        loopParameters.CountDownValue = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.CountDownValueAlert = loopParameters.CountDownValue;
                        CountDownValueAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.D_Velocity_Connect)
                {
                    try
                    {
                        loopParameters.D_Velocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_VelocityAlert = loopParameters.D_Velocity;
                        D_VelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.LayerEnd_Connect)
                {
                    try
                    {
                        loopParameters.LayerEnd = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LayerEndAlert = loopParameters.LayerEnd;
                        LayerEndAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == loopParameters_connect.Loop_Conditions_Ok_Connect)
                {
                    try
                    {
                        loopParameters.Loop_Conditions_Ok = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Loop_Conditions_OkAlert = loopParameters.Loop_Conditions_Ok;
                        Loop_Conditions_OkAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == loopParameters_connect.LayerStart_Connect)
                {
                    try
                    {
                        loopParameters.LayerStart = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LayerStartAlert = loopParameters.LayerStart;
                        LayerStartAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Layer_Thickness_Connect)
                {
                    try
                    {
                        loopParameters.Layer_Thickness = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Layer_ThicknessAlert = loopParameters.Layer_Thickness;
                        Layer_ThicknessAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Leveling_Done_Connect)
                {
                    try
                    {
                        loopParameters.Leveling_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Leveling_DoneAlert = loopParameters.Leveling_Done;
                        Leveling_DoneAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.LogData_Connect)
                {
                    try
                    {
                        loopParameters.LogData = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LogDataAlert = loopParameters.LogData;
                        LogDataAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.PowderDosage_Connect)
                {
                    try
                    {
                        loopParameters.PowderDosage = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PowderDosageAlert = loopParameters.PowderDosage;
                        PowderDosageAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Process_Aborted_Connect)
                {
                    try
                    {
                        loopParameters.Process_Aborted = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Process_AbortedAlert = loopParameters.Process_Aborted;
                        Process_AbortedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Process_Paused_Connect)
                {
                    try
                    {
                        loopParameters.Process_Paused = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Process_PausedAlert = loopParameters.Process_Paused;
                        Process_PausedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Reco_LevelingVel_Connect)
                {
                    try
                    {
                        loopParameters.Reco_LevelingVel = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Reco_LevelingVelAlert = loopParameters.Reco_LevelingVel;
                        Reco_LevelingVelAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Reset_Done_Connect)
                {
                    try
                    {
                        loopParameters.Reset_Done = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Reset_DoneLoopAlert = loopParameters.Reset_Done;
                        Reset_DoneLoopAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.RR_Velocity_Connect)
                {
                    try
                    {
                        loopParameters.RR_Velocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.RR_VelocityAlert = loopParameters.RR_Velocity;
                        RR_VelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.R_Velocity_Connect)
                {
                    try
                    {
                        loopParameters.R_Velocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_VelocityAlert = loopParameters.R_Velocity;
                        R_VelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.TimeUp_Connect)
                {
                    try
                    {
                        loopParameters.TimeUp = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.TimeUpAlert = loopParameters.TimeUp;
                        TimeUpAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Z_Velocity_Connect)
                {
                    try
                    {
                        loopParameters.Z_Velocity = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_VelocityAlert = loopParameters.Z_Velocity;
                        Z_VelocityAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.R_LoopDistance_Connect)
                {
                    try
                    {
                        loopParameters.R_LoopDistance = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_LoopDistanceAlert = loopParameters.R_LoopDistance;
                        R_LoopDistanceAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Print_Stopped_Connect)
                {
                    try
                    {
                        loopParameters.Print_Stopped = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Print_StoppedAlert = loopParameters.Print_Stopped;
                        Print_StoppedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Z_bufferDistance_Connect)
                {
                    try
                    {
                        loopParameters.Z_bufferDistance = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_bufferDistanceAlert = loopParameters.Z_bufferDistance;
                        Z_bufferDistanceAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.D_bufferDistance_Connect)
                {
                    try
                    {
                        loopParameters.D_bufferDistance = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.D_bufferDistanceAlert = loopParameters.D_bufferDistance;
                        D_bufferDistanceAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.Selected_Powder_Connect)
                {
                    try
                    {
                        loopParameters.Selected_Powder = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Selected_PowderAlert = loopParameters.Selected_Powder;
                        Selected_PowderAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == loopParameters_connect.HMI_Closed_Connect)
                {
                    try
                    {
                        loopParameters.HMI_Closed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.HMI_ClosedAlert = loopParameters.HMI_Closed;
                        HMI_ClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                #endregion

                #region::IO_Feedback_Notification

                //else if (e.NotificationHandle == IO_feedback_Connect.AirOutletFixed_Connect)
                //{
                //    try
                //    {
                //        IO_feedback.AirOutletFixed = Adsreader.ReadBoolean().ToString();
                //        alertEventArgs = new AlertEventArgs();
                //        alertEventArgs.AirOutletFixedAlert = IO_feedback.AirOutletFixed;
                //        AirOutletFixedAlert(new object(), alertEventArgs);
                //    }
                //    catch { }
                //}

                else if (e.NotificationHandle == IO_feedback_Connect.AxesFuseSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.AxesFuseSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.AxesFuseSupply_OKAlert = IO_feedback.AxesFuseSupply_OK;
                        AxesFuseSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.AxesMainSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.AxesMainSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.AxesMainSupply_OKAlert = IO_feedback.AxesMainSupply_OK;
                        AxesMainSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.ChillerSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.ChillerSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ChillerSupply_OKAlert = IO_feedback.ChillerSupply_OK;
                        ChillerSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                //else if (e.NotificationHandle == IO_feedback_Connect.CollectorTankfull_Connect)
                //{
                //    try
                //    {
                //        IO_feedback.CollectorTankfull = Adsreader.ReadBoolean().ToString();
                //        alertEventArgs = new AlertEventArgs();
                //        alertEventArgs.CollectorTankfullAlert = IO_feedback.CollectorTankfull;
                //        CollectorTankfullAlert(new object(), alertEventArgs);
                //    }
                //    catch { }
                //}

                else if (e.NotificationHandle == IO_feedback_Connect.DCsupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.DCsupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.DCsupply_OKAlert = IO_feedback.DCsupply_OK;
                        DCsupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Dc_48vSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.Dc_48vSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Dc_48vSupply_OKAlert = IO_feedback.Dc_48vSupply_OK;
                        Dc_48vSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Disp_BottomBackupLS_Connect)
                {
                    try
                    {
                        IO_feedback.Disp_BottomBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_BottomBackupLSAlert = IO_feedback.Disp_BottomBackupLS;
                        Disp_BottomBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Disp_BottomLS_Connect)
                {
                    try
                    {
                        IO_feedback.Disp_BottomLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_BottomLSAlert = IO_feedback.Disp_BottomLS;
                        Disp_BottomLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Disp_TopBackupLS_Connect)
                {
                    try
                    {
                        IO_feedback.Disp_TopBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_TopBackupLSAlert = IO_feedback.Disp_TopBackupLS;
                        Disp_TopBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Disp_TopLS_Connect)
                {
                    try
                    {
                        IO_feedback.Disp_TopLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Disp_TopLSAlert = IO_feedback.Disp_TopLS;
                        Disp_TopLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                //else if (e.NotificationHandle == IO_feedback_Connect.Filter1Selected_Connect)
                //{
                //    try
                //    {
                //        IO_feedback.Filter1Selected = Adsreader.ReadBoolean().ToString();
                //        alertEventArgs = new AlertEventArgs();
                //        alertEventArgs.Filter1SelectedAlert = IO_feedback.Filter1Selected;
                //        Filter1SelectedAlert(new object(), alertEventArgs);
                //    }
                //    catch { }
                //}

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_2_OutletOpen_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_2_OutletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_OutletOpenAlert = IO_feedback.Filter_2_OutletOpen;
                        Filter_2_OutletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                //else if (e.NotificationHandle == IO_feedback_Connect.Filter2Selected_Connect)
                //{
                //    try
                //    {
                //        IO_feedback.Filter2Selected = Adsreader.ReadBoolean().ToString();
                //        alertEventArgs = new AlertEventArgs();
                //        alertEventArgs.Filter2SelectedAlert = IO_feedback.Filter2Selected;
                //        Filter2SelectedAlert(new object(), alertEventArgs);
                //    }
                //    catch { }
                //}

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_1_InletOpen_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_1_InletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_InletOpenAlert = IO_feedback.Filter_1_InletOpen;
                        Filter_1_InletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_1_OutletOpen_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_1_OutletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_OutletOpenAlert = IO_feedback.Filter_1_OutletOpen;
                        Filter_1_OutletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_2_InletOpen_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_2_InletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_InletOpenAlert = IO_feedback.Filter_2_InletOpen;
                        Filter_2_InletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.FiltrationSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.FiltrationSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.FiltrationSupply_OKAlert = IO_feedback.FiltrationSupply_OK;
                        FiltrationSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                ////else if (e.NotificationHandle == IO_feedback_Connect.GloveDoorlatched_Connect)
                ////{
                ////    try
                ////    {
                ////        IO_feedback.GloveDoorlatched = Adsreader.ReadBoolean().ToString();
                ////        alertEventArgs = new AlertEventArgs();
                ////        alertEventArgs.GloveDoorlatchedAlert = IO_feedback.GloveDoorlatched;
                ////        GloveDoorlatchedAlert(new object(), alertEventArgs);
                ////    }
                ////    catch { }
                ////}

                ////else if (e.NotificationHandle == IO_feedback_Connect.GloveDoorStatus_Connect)
                ////{
                ////    try
                ////    {
                ////        IO_feedback.GloveDoorStatus = Adsreader.ReadBoolean().ToString();
                ////        alertEventArgs = new AlertEventArgs();
                ////        alertEventArgs.GloveDoorStatusAlert = IO_feedback.GloveDoorStatus;
                ////        GloveDoorStatusAlert(new object(), alertEventArgs);
                ////    }
                ////    catch { }
                ////}

                else if (e.NotificationHandle == IO_feedback_Connect.LaserSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.LaserSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserSupply_OKAlert = IO_feedback.LaserSupply_OK;
                        LaserSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.R_LeftBackUpLS_Connect)
                {
                    try
                    {
                        IO_feedback.R_LeftBackUpLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_LeftBackUpLSAlert = IO_feedback.R_LeftBackUpLS;
                        R_LeftBackUpLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.R_LeftLS_Connect)
                {
                    try
                    {
                        IO_feedback.R_LeftLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_LeftLSAlert = IO_feedback.R_LeftLS;
                        R_LeftLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.R_RightBackUpLS_Connect)
                {
                    try
                    {
                        IO_feedback.R_RightBackUpLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_RightBackUpLSAlert = IO_feedback.R_RightBackUpLS;
                        R_RightBackUpLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.R_RightLS_Connect)
                {
                    try
                    {
                        IO_feedback.R_RightLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.R_RightLSAlert = IO_feedback.R_RightLS;
                        R_RightLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.ScannerSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.ScannerSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ScannerSupply_OKAlert = IO_feedback.ScannerSupply_OK;
                        ScannerSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.SievingUnitSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.SievingUnitSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.SievingUnitSupply_OKAlert = IO_feedback.SievingUnitSupply_OK;
                        SievingUnitSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Z_BottomBackupLS_Connect)
                {
                    try
                    {
                        IO_feedback.Z_BottomBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_BottomBackupLSAlert = IO_feedback.Z_BottomBackupLS;
                        Z_BottomBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Z_BottomLS_Connect)
                {
                    try
                    {
                        IO_feedback.Z_BottomLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_BottomLSAlert = IO_feedback.Z_BottomLS;
                        Z_BottomLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Z_TopBackupLS_Connect)
                {
                    try
                    {
                        IO_feedback.Z_TopBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_TopBackupLSAlert = IO_feedback.Z_TopBackupLS;
                        Z_TopBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Z_TopLS_Connect)
                {
                    try
                    {
                        IO_feedback.Z_TopLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Z_TopLSAlert = IO_feedback.Z_TopLS;
                        Z_TopLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_GloveDoorOpen_M_feedback_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_GloveDoorOpen_M_feedback = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.GloveDoorOpen_M_feedbackAlert = IO_feedback.gDi_GloveDoorOpen_M_feedback;
                        GloveDoorOpen_M_feedbackAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_GloveDoorClosed_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_GloveDoorClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.GloveDoorClosedAlert = IO_feedback.gDi_GloveDoorClosed;
                        GloveDoorClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDo_ScannerCompressedAir_Connect)
                {
                    try
                    {
                        IO_feedback.gDo_ScannerCompressedAir = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ScannerCompressedAirAlert = IO_feedback.gDo_ScannerCompressedAir;
                        ScannerCompressedAirAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDo_EP_coolingFan_Connect)
                {
                    try
                    {
                        IO_feedback.gDo_EP_coolingFan = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EP_coolingFanAlert = IO_feedback.gDo_EP_coolingFan;
                        EP_coolingFanAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_PC_Monitor_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_PC_Monitor_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Monitor_PS_FuseAlert = IO_feedback.gDi_PC_Monitor_PS_Fuse;
                        PC_Monitor_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_PneumaticValves_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_PneumaticValves_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PneumaticValves_PS_FuseAlert = IO_feedback.gDi_PneumaticValves_PS_Fuse;
                        PneumaticValves_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_Sensors_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_Sensors_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Sensors_PS_FuseAlert = IO_feedback.gDi_Sensors_PS_Fuse;
                        Sensors_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_LaserPSReady_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_LaserPSReady = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserPSReadyAlert = IO_feedback.gDi_LaserPSReady;
                        LaserPSReadyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_LaserEmissionON_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_LaserEmissionON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserEmissionONAlert = IO_feedback.gDi_LaserEmissionON;
                        LaserEmissionONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.gDi_LaserIsInError_Connect)
                {
                    try
                    {
                        IO_feedback.gDi_LaserIsInError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserIsInErrorAlert = IO_feedback.gDi_LaserIsInError;
                        LaserIsInErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_1_InletClosed_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_1_InletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_InletClosedAlert = IO_feedback.Filter_1_InletClosed;
                        Filter_1_InletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_1_OutletClosed_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_1_OutletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_OutletClosedAlert = IO_feedback.Filter_1_OutletClosed;
                        Filter_1_OutletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_2_InletClosed_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_2_InletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_InletClosedAlert = IO_feedback.Filter_2_InletClosed;
                        Filter_2_InletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_2_OutletClosed_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_2_OutletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_OutletClosedAlert = IO_feedback.Filter_2_OutletClosed;
                        Filter_2_OutletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter1Selected_Connect)
                {
                    try
                    {
                        IO_feedback.Filter1Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter1SelectedAlert = IO_feedback.Filter1Selected;
                        Filter1SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter2Selected_Connect)
                {
                    try
                    {
                        IO_feedback.Filter2Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter2SelectedAlert = IO_feedback.Filter2Selected;
                        Filter2SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.CollectorTank_1_Placed_Connect)
                {
                    try
                    {
                        IO_feedback.CollectorTank_1_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.CollectorTank_1_PlacedAlert = IO_feedback.CollectorTank_1_Placed;
                        CollectorTank_1_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.CollectorTank_2_Placed_Connect)
                {
                    try
                    {
                        IO_feedback.CollectorTank_2_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.CollectorTank_2_PlacedAlert = IO_feedback.CollectorTank_2_Placed;
                        CollectorTank_2_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PowerSupply_15VDC_1_ON_Connect)
                {
                    try
                    {
                        IO_feedback.PowerSupply_15VDC_1_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PowerSupply_15VDC_1_ONAlert = IO_feedback.PowerSupply_15VDC_1_ON;
                        PowerSupply_15VDC_1_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PowerSupply_15VDC_2_ON_Connect)
                {
                    try
                    {
                        IO_feedback.PowerSupply_15VDC_2_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PowerSupply_15VDC_2_ONAlert = IO_feedback.PowerSupply_15VDC_2_ON;
                        PowerSupply_15VDC_2_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_1_Placed_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_1_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_1_PlacedAlert = IO_feedback.Filter_1_Placed;
                        Filter_1_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Filter_2_Placed_Connect)
                {
                    try
                    {
                        IO_feedback.Filter_2_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Filter_2_PlacedAlert = IO_feedback.Filter_2_Placed;
                        Filter_2_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.ControlVoltageOnStatus_Connect)
                {
                    try
                    {
                        IO_feedback.ControlVoltageOnStatus = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ControlVoltageOnStatusAlert = IO_feedback.ControlVoltageOnStatus;
                        ControlVoltageOnStatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.CollectorTankfull_Connect)
                {
                    try
                    {
                        IO_feedback.CollectorTankfull = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.CollectorTankfullAlert = IO_feedback.CollectorTankfull;
                        CollectorTankfullAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.AirOutletFixed_Connect)
                {
                    try
                    {
                        IO_feedback.AirOutletFixed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.AirOutletFixedAlert = IO_feedback.AirOutletFixed;
                        AirOutletFixedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.FiltrationSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.FiltrationSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.FiltrationSupply_OKAlert = IO_feedback.FiltrationSupply_OK;
                        FiltrationSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.LaserSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.LaserSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserSupply_OKAlert = IO_feedback.LaserSupply_OK;
                        LaserSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.LaserIs_Ready_Connect)
                {
                    try
                    {
                        IO_feedback.LaserIs_Ready = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserIs_ReadyAlert = IO_feedback.LaserIs_Ready;
                        LaserIs_ReadyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.LaserEmissionON_Connect)
                {
                    try
                    {
                        IO_feedback.LaserEmissionON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserEmissionONAlert = IO_feedback.LaserEmissionON;
                        LaserEmissionONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.LaserIsInError_Connect)
                {
                    try
                    {
                        IO_feedback.LaserIsInError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.LaserIsInErrorAlert = IO_feedback.LaserIsInError;
                        LaserEmissionONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PC_Monito_Scanner_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.PC_Monito_Scanner_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PC_Monito_Scanner_PS_FuseAlert = IO_feedback.PC_Monito_Scanner_PS_Fuse;
                        PC_Monito_Scanner_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PnematicValves_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.PnematicValves_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PnematicValves_PS_FuseAlert = IO_feedback.PnematicValves_PS_Fuse;
                        PnematicValves_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Sensors_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.Sensors_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Sensors_PS_FuseAlert = IO_feedback.Sensors_PS_Fuse;
                        Sensors_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Sensors_PS_Fuse_Connect)
                {
                    try
                    {
                        IO_feedback.Sensors_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Sensors_PS_FuseAlert = IO_feedback.Sensors_PS_Fuse;
                        Sensors_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.ChillerSupply_OK_Connect)
                {
                    try
                    {
                        IO_feedback.ChillerSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.ChillerSupply_OKAlert = IO_feedback.ChillerSupply_OK;
                        ChillerSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.E_stop_Ch1_SIG_Connect)
                {
                    try
                    {
                        IO_feedback.E_stop_Ch1_SIG = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.E_stop_Ch1_SIGAlert = IO_feedback.E_stop_Ch1_SIG;
                        E_stop_Ch1_SIGAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.E_stop_Ch2_SIG_Connect)
                {
                    try
                    {
                        IO_feedback.E_stop_Ch2_SIG = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.E_stop_Ch2_SIGAlert = IO_feedback.E_stop_Ch2_SIG;
                        E_stop_Ch2_SIGAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Control_Voltage_OFF_Connect)
                {
                    try
                    {
                        IO_feedback.Control_Voltage_OFF = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Control_Voltage_OFFAlert = IO_feedback.Control_Voltage_OFF;
                        Control_Voltage_OFFAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.E_DoorLock_Ch1_Connect)
                {
                    try
                    {
                        IO_feedback.E_DoorLock_Ch1 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.E_DoorLock_Ch1Alert = IO_feedback.E_DoorLock_Ch1;
                        E_DoorLock_Ch1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.E_DoorLock_Ch2_Connect)
                {
                    try
                    {
                        IO_feedback.E_DoorLock_Ch2 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.E_DoorLock_Ch2Alert = IO_feedback.E_DoorLock_Ch2;
                        E_DoorLock_Ch2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Door_RFID_Ch1_Connect)
                {
                    try
                    {
                        IO_feedback.Door_RFID_Ch1 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Door_RFID_Ch1Alert = IO_feedback.Door_RFID_Ch1;
                        Door_RFID_Ch1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Door_RFID_Ch2_Connect)
                {
                    try
                    {
                        IO_feedback.Door_RFID_Ch2 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Door_RFID_Ch2Alert = IO_feedback.Door_RFID_Ch2;
                        Door_RFID_Ch2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Laser_RFID_Ch1_Connect)
                {
                    try
                    {
                        IO_feedback.Laser_RFID_Ch1 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Laser_RFID_Ch1Alert = IO_feedback.Laser_RFID_Ch1;
                        Laser_RFID_Ch1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.Laser_RFID_Ch2_Connect)
                {
                    try
                    {
                        IO_feedback.Laser_RFID_Ch2 = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Laser_RFID_Ch2Alert = IO_feedback.Laser_RFID_Ch2;
                        Laser_RFID_Ch2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.EDM_Control_Voltage_Out_OK_Connect)
                {
                    try
                    {
                        IO_feedback.EDM_Control_Voltage_Out_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EDM_Control_Voltage_Out_OKAlert = IO_feedback.EDM_Control_Voltage_Out_OK;
                        EDM_Control_Voltage_Out_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.EDM_DoorLock_Out_OK_Status_Connect)
                {
                    try
                    {
                        IO_feedback.EDM_DoorLock_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EDM_DoorLock_Out_OK_StatusAlert = IO_feedback.EDM_DoorLock_Out_OK_Status;
                        EDM_DoorLock_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.EDM_Oxygen_Out_OK_Status_Connect)
                {
                    try
                    {
                        IO_feedback.EDM_Oxygen_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EDM_Oxygen_Out_OK_StatusAlert = IO_feedback.EDM_Oxygen_Out_OK_Status;
                        EDM_Oxygen_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.EDM_Laser_Out_OK_Status_Connect)
                {
                    try
                    {
                        IO_feedback.EDM_Laser_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EDM_Laser_Out_OK_StatusAlert = IO_feedback.EDM_Laser_Out_OK_Status;
                        EDM_Laser_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.EDM_Heater_Out_OK_Status_Connect)
                {
                    try
                    {
                        IO_feedback.EDM_Heater_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EDM_Heater_Out_OK_StatusAlert = IO_feedback.EDM_Heater_Out_OK_Status;
                        EDM_Heater_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_PC_Light_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_PC_Light = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_PC_LightAlert = IO_feedback.PLC_SIG_to_PC_Light;
                        PLC_SIG_to_PC_LightAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_PLC_Ready_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_PLC_Ready = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_PLC_ReadyAlert = IO_feedback.PLC_SIG_to_PLC_Ready;
                        PLC_SIG_to_PLC_ReadyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_HeaterON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_HeaterON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_HeaterONAlert = IO_feedback.PLC_SIG_to_HeaterON;
                        PLC_SIG_to_HeaterONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_GloveDoorOpen_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_GloveDoorOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_GloveDoorOpenAlert = IO_feedback.PLC_SIG_to_GloveDoorOpen;
                        PLC_SIG_to_GloveDoorOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_PC_DoorClose_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_PC_DoorClose = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_PC_DoorCloseAlert = IO_feedback.PLC_SIG_to_PC_DoorClose;
                        PLC_SIG_to_PC_DoorCloseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_GloveDoorOpen_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_GloveDoorOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_GloveDoorOpenAlert = IO_feedback.PLC_SIG_to_GloveDoorOpen;
                        PLC_SIG_to_GloveDoorOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_JobStart_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_JobStart = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_JobStartAlert = IO_feedback.PLC_SIG_to_JobStart;
                        PLC_SIG_to_JobStartAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Safe_BlowerON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Safe_BlowerON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Safe_BlowerONAlert = IO_feedback.PLC_SIG_to_Safe_BlowerON;
                        PLC_SIG_to_Safe_BlowerONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_ServiceAccessSwitchON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_ServiceAccessSwitchON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_ServiceAccessSwitchONAlert = IO_feedback.PLC_SIG_to_ServiceAccessSwitchON;
                        PLC_SIG_to_ServiceAccessSwitchONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_ServiceAccessSwitchON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_ServiceAccessSwitchON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_ServiceAccessSwitchONAlert = IO_feedback.PLC_SIG_to_ServiceAccessSwitchON;
                        PLC_SIG_to_ServiceAccessSwitchONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_HighFloodingValveON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_HighFloodingValveON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_HighFloodingValveONAlert = IO_feedback.PLC_SIG_to_HighFloodingValveON;
                        PLC_SIG_to_HighFloodingValveONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_RFS_ValveON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_RFS_ValveON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_RFS_ValveONAlert = IO_feedback.PLC_SIG_to_RFS_ValveON;
                        PLC_SIG_to_RFS_ValveONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_LowFloodingValveON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_LowFloodingValveON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_LowFloodingValveONAlert = IO_feedback.PLC_SIG_to_LowFloodingValveON;
                        PLC_SIG_to_LowFloodingValveONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_PCo2ExhaustON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_PCo2ExhaustON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_PCo2ExhaustONAlert = IO_feedback.PLC_SIG_to_PCo2ExhaustON;
                        PLC_SIG_to_PCo2ExhaustONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_PC_PressureExhaustON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_PC_PressureExhaustON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_PC_PressureExhaustONAlert = IO_feedback.PLC_SIG_to_PC_PressureExhaustON;
                        PLC_SIG_to_PC_PressureExhaustONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_ScannerComAirON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_ScannerComAirON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_ScannerComAirONAlert = IO_feedback.PLC_SIG_to_ScannerComAirON;
                        PLC_SIG_to_ScannerComAirONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_N2_External_SupplyON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_N2_External_SupplyON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_N2_External_SupplyONAlert = IO_feedback.PLC_SIG_to_N2_External_SupplyON;
                        PLC_SIG_to_N2_External_SupplyONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_GreenLED_ON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_GreenLED_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_GreenLED_ONAlert = IO_feedback.PLC_SIG_to_GreenLED_ON;
                        PLC_SIG_to_GreenLED_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_YellowLED_ON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_YellowLED_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_YellowLED_ONAlert = IO_feedback.PLC_SIG_to_YellowLED_ON;
                        PLC_SIG_to_YellowLED_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_RedLED_ON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_RedLED_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_RedLED_ONAlert = IO_feedback.PLC_SIG_to_RedLED_ON;
                        PLC_SIG_to_RedLED_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Buzzer_ON_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Buzzer_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Buzzer_ONAlert = IO_feedback.PLC_SIG_to_Buzzer_ON;
                        PLC_SIG_to_Buzzer_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Single_Filter_Selected_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Single_Filter_Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Single_Filter_SelectedAlert = IO_feedback.PLC_SIG_to_Single_Filter_Selected;
                        PLC_SIG_to_Single_Filter_SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Dual_Filter_Selected_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Dual_Filter_Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Dual_Filter_SelectedAlert = IO_feedback.PLC_SIG_to_Dual_Filter_Selected;
                        PLC_SIG_to_Dual_Filter_SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Filter_1_Inlet_Open_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Filter_1_Inlet_Open = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Filter_1_Inlet_OpenAlert = IO_feedback.PLC_SIG_to_Filter_1_Inlet_Open;
                        PLC_SIG_to_Filter_1_Inlet_OpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Filter_1_Outlet_Open_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Filter_1_Outlet_Open = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Filter_1_Outlet_OpenAlert = IO_feedback.PLC_SIG_to_Filter_1_Outlet_Open;
                        PLC_SIG_to_Filter_1_Outlet_OpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Filter_2_Inlet_Open_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Filter_2_Inlet_Open = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Filter_2_Inlet_OpenAlert = IO_feedback.PLC_SIG_to_Filter_2_Inlet_Open;
                        PLC_SIG_to_Filter_2_Inlet_OpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Filter_2_Outlet_Open_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Filter_2_Outlet_Open = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Filter_2_Outlet_OpenAlert = IO_feedback.PLC_SIG_to_Filter_2_Outlet_Open;
                        PLC_SIG_to_Filter_2_Outlet_OpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Single_Filter_Select_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Single_Filter_Select = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Single_Filter_SelectAlert = IO_feedback.PLC_SIG_to_Single_Filter_Select;
                        PLC_SIG_to_Single_Filter_SelectAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Control_Voltage_Out_OK_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Control_Voltage_Out_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Control_Voltage_Out_OKAlert = IO_feedback.PLC_SIG_to_Control_Voltage_Out_OK;
                        PLC_SIG_to_Control_Voltage_Out_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_DoorLock_Out_OK_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_DoorLock_Out_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_DoorLock_Out_OKAlert = IO_feedback.PLC_SIG_to_DoorLock_Out_OK;
                        PLC_SIG_to_DoorLock_Out_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Heater_Out_OK_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Heater_Out_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Heater_Out_OKAlert = IO_feedback.PLC_SIG_to_Heater_Out_OK;
                        PLC_SIG_to_Heater_Out_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Laser_Out_OK_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Laser_Out_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Laser_Out_OKAlert = IO_feedback.PLC_SIG_to_Laser_Out_OK;
                        PLC_SIG_to_Laser_Out_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_Oxygen_Out_OK_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_Oxygen_Out_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_Oxygen_Out_OKAlert = IO_feedback.PLC_SIG_to_Oxygen_Out_OK;
                        PLC_SIG_to_Oxygen_Out_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.PLC_SIG_to_InrtGas_Select_Connect)
                {
                    try
                    {
                        IO_feedback.PLC_SIG_to_InrtGas_Select = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.PLC_SIG_to_InrtGas_SelectAlert = IO_feedback.PLC_SIG_to_InrtGas_Select;
                        PLC_SIG_to_InrtGas_SelectAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.EP_DoorClosed_Connect)
                {
                    try
                    {
                        IO_feedback.EP_DoorClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EP_DoorClosedAlert = IO_feedback.EP_DoorClosed;
                        EP_DoorClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == IO_feedback_Connect.SafetyIsIN_Run_Connect)
                {
                    try
                    {
                        IO_feedback.SafetyIsIN_Run = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.SafetyIsIN_RunAlert = IO_feedback.SafetyIsIN_Run;
                        SafetyIsIN_RunAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                #endregion
                #region Ios_Notification
                else if (e.NotificationHandle == Ios_Connect.gDi_ScannerSupply_Ok_Connect)
                {
                    try
                    {
                        Ios.gDi_ScannerSupply_Ok = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_ScannerSupply_OkAlert = Ios.gDi_ScannerSupply_Ok;
                        gDi_ScannerSupply_OkAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_ControlVoltageIsOn_Connect)
                {
                    try
                    {
                        Ios.gDi_ControlVoltageIsOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_ControlVoltageIsOnAlert = Ios.gDi_ControlVoltageIsOn;
                        gDi_ControlVoltageIsOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_48vSupply_OK_Connect)
                {
                    try
                    {
                        Ios.gDi_48vSupply_OK = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_48vSupply_OKAlert = Ios.gDi_48vSupply_OK;
                        gDi_48vSupply_OKAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Machine_Reboot_Connect)
                {
                    try
                    {
                        Ios.gDi_Machine_Reboot = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Machine_RebootAlert = Ios.gDi_Machine_Reboot;
                        gDi_Machine_RebootAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_R_LeftLS_Connect)
                {
                    try
                    {
                        Ios.gDi_R_LeftLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_R_LeftLSAlert = Ios.gDi_R_LeftLS;
                        gDi_R_LeftLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_R_RightLS_Connect)
                {
                    try
                    {
                        Ios.gDi_R_RightLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_R_RightLSAlert = Ios.gDi_R_RightLS;
                        gDi_R_RightLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_R_LeftBackUp_Connect)
                {
                    try
                    {
                        Ios.gDi_R_LeftBackUp = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_R_LeftBackUpAlert = Ios.gDi_R_LeftBackUp;
                        gDi_R_LeftBackUpAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_R_RightBackUp_Connect)
                {
                    try
                    {
                        Ios.gDi_R_RightBackUp = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_R_RightBackUpAlert = Ios.gDi_R_RightBackUp;
                        gDi_R_RightBackUpAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Disp_TopLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Disp_TopLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Disp_TopLSAlert = Ios.gDi_Disp_TopLS;
                        gDi_Disp_TopLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Disp_BottomLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Disp_BottomLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Disp_BottomLSAlert = Ios.gDi_Disp_BottomLS;
                        gDi_Disp_BottomLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Disp_BottomBackupLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Disp_BottomBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Disp_BottomBackupLSAlert = Ios.gDi_Disp_BottomBackupLS;
                        gDi_Disp_BottomBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Disp_TopBackupLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Disp_TopBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Disp_TopBackupLSAlert = Ios.gDi_Disp_TopBackupLS;
                        gDi_Disp_TopBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Z_TopLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Z_TopLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Z_TopLSAlert = Ios.gDi_Z_TopLS;
                        gDi_Z_TopLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Z_BottomLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Z_BottomLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Z_BottomLSAlert = Ios.gDi_Z_BottomLS;
                        gDi_Z_BottomLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Z_BottomBackupLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Z_BottomBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Z_BottomBackupLSAlert = Ios.gDi_Z_BottomBackupLS;
                        gDi_Z_BottomBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Z_TopBackupLS_Connect)
                {
                    try
                    {
                        Ios.gDi_Z_TopBackupLS = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Z_TopBackupLSAlert = Ios.gDi_Z_TopBackupLS;
                        gDi_Z_TopBackupLSAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_1_InletOpen_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_1_InletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_1_InletOpenAlert = Ios.gDi_Filter_1_InletOpen;
                        gDi_Filter_1_InletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_1_OutletOpen_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_1_OutletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_1_OutletOpenAlert = Ios.gDi_Filter_1_OutletOpen;
                        gDi_Filter_1_OutletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_2_InletOpen_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_2_InletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_2_InletOpenAlert = Ios.gDi_Filter_2_InletOpen;
                        gDi_Filter_2_InletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_2_OutletOpen_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_2_OutletOpen = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_2_OutletOpenAlert = Ios.gDi_Filter_2_OutletOpen;
                        gDi_Filter_2_OutletOpenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter1Selected_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter1Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter1SelectedAlert = Ios.gDi_Filter1Selected;
                        gDi_Filter1SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_CollectorTankfull_Connect)
                {
                    try
                    {
                        Ios.gDi_CollectorTankfull = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_CollectorTankfullAlert = Ios.gDi_CollectorTankfull;
                        gDi_CollectorTankfullAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_AirOutletFixed_Connect)
                {
                    try
                    {
                        Ios.gDi_AirOutletFixed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_AirOutletFixedAlert = Ios.gDi_AirOutletFixed;
                        gDi_AirOutletFixedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_FiltrationSupply_ok_Connect)
                {
                    try
                    {
                        Ios.gDi_FiltrationSupply_ok = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_FiltrationSupply_okAlert = Ios.gDi_FiltrationSupply_ok;
                        gDi_FiltrationSupply_okAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_LaserSupply_ok_Connect)
                {
                    try
                    {
                        Ios.gDi_LaserSupply_ok = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_LaserSupply_okAlert = Ios.gDi_LaserSupply_ok;
                        gDi_LaserSupply_okAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_LaserPSReady_Connect)
                {
                    try
                    {
                        Ios.gDi_LaserPSReady = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_LaserPSReadyAlert = Ios.gDi_LaserPSReady;
                        gDi_LaserPSReadyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_LaserEmissionON_Connect)
                {
                    try
                    {
                        Ios.gDi_LaserEmissionON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_LaserEmissionONAlert = Ios.gDi_LaserEmissionON;
                        gDi_LaserEmissionONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_LaserIsInError_Connect)
                {
                    try
                    {
                        Ios.gDi_LaserIsInError = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_LaserIsInErrorAlert = Ios.gDi_LaserIsInError;
                        gDi_LaserIsInErrorAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_PC_Monitor_PS_Fuse_Connect)
                {
                    try
                    {
                        Ios.gDi_PC_Monitor_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_PC_Monitor_PS_FuseAlert = Ios.gDi_PC_Monitor_PS_Fuse;
                        gDi_PC_Monitor_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Ios_Connect.gDi_PneumaticValves_PS_Fuse_Connect)
                {
                    try
                    {
                        Ios.gDi_PneumaticValves_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_PneumaticValves_PS_FuseAlert = Ios.gDi_PneumaticValves_PS_Fuse;
                        gDi_PneumaticValves_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Sensors_PS_Fuse_Connect)
                {
                    try
                    {
                        Ios.gDi_Sensors_PS_Fuse = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Sensors_PS_FuseAlert = Ios.gDi_Sensors_PS_Fuse;
                        gDi_Sensors_PS_FuseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_ChillerSupply_ok_Connect)
                {
                    try
                    {
                        Ios.gDi_ChillerSupply_ok = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_ChillerSupply_okAlert = Ios.gDi_ChillerSupply_ok;
                        gDi_ChillerSupply_okAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_1_InletClosed_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_1_InletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_1_InletClosedAlert = Ios.gDi_Filter_1_InletClosed;
                        gDi_Filter_1_InletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_1_OutletClosed_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_1_OutletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_1_OutletClosedAlert = Ios.gDi_Filter_1_OutletClosed;
                        gDi_Filter_1_OutletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_2_InletClosed_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_2_InletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_2_InletClosedAlert = Ios.gDi_Filter_2_InletClosed;
                        gDi_Filter_2_InletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_2_OutletClosed_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_2_OutletClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_2_OutletClosedAlert = Ios.gDi_Filter_2_OutletClosed;
                        gDi_Filter_2_OutletClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Dual_Filter_Selected_Connect)
                {
                    try
                    {
                        Ios.gDi_Dual_Filter_Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Dual_Filter_SelectedAlert = Ios.gDi_Dual_Filter_Selected;
                        gDi_Dual_Filter_SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Collector_Tank_1_Placed_Connect)
                {
                    try
                    {
                        Ios.gDi_Collector_Tank_1_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Collector_Tank_1_PlacedAlert = Ios.gDi_Collector_Tank_1_Placed;
                        gDi_Collector_Tank_1_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Collector_Tank_2_Placed_Connect)
                {
                    try
                    {
                        Ios.gDi_Collector_Tank_2_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Collector_Tank_2_PlacedAlert = Ios.gDi_Collector_Tank_2_Placed;
                        gDi_Collector_Tank_2_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_15VDC_PowerSupply_1_ON_Connect)
                {
                    try
                    {
                        Ios.gDi_15VDC_PowerSupply_1_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_15VDC_PowerSupply_1_ONAlert = Ios.gDi_15VDC_PowerSupply_1_ON;
                        gDi_15VDC_PowerSupply_1_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_15VDC_PowerSupply_2_ON_Connect)
                {
                    try
                    {
                        Ios.gDi_15VDC_PowerSupply_2_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_15VDC_PowerSupply_2_ONAlert = Ios.gDi_15VDC_PowerSupply_2_ON;
                        gDi_15VDC_PowerSupply_2_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_1_Placed_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_1_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_1_PlacedAlert = Ios.gDi_Filter_1_Placed;
                        gDi_Filter_1_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_Filter_2_Placed_Connect)
                {
                    try
                    {
                        Ios.gDi_Filter_2_Placed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_Filter_2_PlacedAlert = Ios.gDi_Filter_2_Placed;
                        gDi_Filter_2_PlacedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDi_EP_DoorClosed_Connect)
                {
                    try
                    {
                        Ios.gDi_EP_DoorClosed = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDi_EP_DoorClosedAlert = Ios.gDi_EP_DoorClosed;
                        gDi_EP_DoorClosedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Ios_Connect.gDo_IlluminationOn_Connect)
                {
                    try
                    {
                        Ios.gDo_IlluminationOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_IlluminationOnAlert = Ios.gDo_IlluminationOn;
                        gDo_IlluminationOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_PLC_Ready_Connect)
                {
                    try
                    {
                        Ios.gDo_PLC_Ready = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_PLC_ReadyAlert = Ios.gDo_PLC_Ready;
                        gDo_PLC_ReadyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Laser_in_Ready_Connect)
                {
                    try
                    {
                        Ios.gDo_Laser_in_Ready = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Laser_in_ReadyAlert = Ios.gDo_Laser_in_Ready;
                        gDo_Laser_in_ReadyAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_HeaterOn_Connect)
                {
                    try
                    {
                        Ios.gDo_HeaterOn = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_HeaterOnAlert = Ios.gDo_HeaterOn;
                        gDo_HeaterOnAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_ProgramResetted_Connect)
                {
                    try
                    {
                        Ios.gDo_ProgramResetted = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_ProgramResettedAlert = Ios.gDo_ProgramResetted;
                        gDo_ProgramResettedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_PCDoor_Close_Connect)
                {
                    try
                    {
                        Ios.gDo_PCDoor_Close = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_PCDoor_CloseAlert = Ios.gDo_PCDoor_Close;
                        gDo_PCDoor_CloseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_GloveDoor_Close_Connect)
                {
                    try
                    {
                        Ios.gDo_GloveDoor_Close = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_GloveDoor_CloseAlert = Ios.gDo_GloveDoor_Close;
                        gDo_GloveDoor_CloseAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_JobStart_Connect)
                {
                    try
                    {
                        Ios.gDo_JobStart = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_JobStartAlert = Ios.gDo_JobStart;
                        gDo_JobStartAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Safe_Blower_ON_Connect)
                {
                    try
                    {
                        Ios.gDo_Safe_Blower_ON = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Safe_Blower_ONAlert = Ios.gDo_Safe_Blower_ON;
                        gDo_Safe_Blower_ONAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_ServiceAxisSwitch_Connect)
                {
                    try
                    {
                        Ios.gDo_ServiceAxisSwitch = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_ServiceAxisSwitchAlert = Ios.gDo_ServiceAxisSwitch;
                        gDo_ServiceAxisSwitchAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_PCfloodingValve1HP_Connect)
                {
                    try
                    {
                        Ios.gDo_PCfloodingValve1HP = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_PCfloodingValve1HPAlert = Ios.gDo_PCfloodingValve1HP;
                        gDo_PCfloodingValve1HPAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_RFSFlooding_Connect)
                {
                    try
                    {
                        Ios.gDo_RFSFlooding = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_RFSFloodingAlert = Ios.gDo_RFSFlooding;
                        gDo_RFSFloodingAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_PCfloodingValve1LP_Connect)
                {
                    try
                    {
                        Ios.gDo_PCfloodingValve1LP = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_PCfloodingValve1LPAlert = Ios.gDo_PCfloodingValve1LP;
                        gDo_PCfloodingValve1LPAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Ios_Connect.gDo_InertGasSelection_Connect)
                {
                    try
                    {
                        Ios.gDo_InertGasSelection = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_InertGasSelectionAlert = Ios.gDo_InertGasSelection;
                        gDo_InertGasSelectionAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_PCpressureExhaust_Connect)
                {
                    try
                    {
                        Ios.gDo_PCpressureExhaust = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_PCpressureExhaustAlert = Ios.gDo_PCpressureExhaust;
                        gDo_PCpressureExhaustAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_ScannerCompressedAir_Connect)
                {
                    try
                    {
                        Ios.gDo_ScannerCompressedAir = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_ScannerCompressedAirAlert = Ios.gDo_ScannerCompressedAir;
                        gDo_ScannerCompressedAirAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_InertGasFlooding_Connect)
                {
                    try
                    {
                        Ios.gDo_InertGasFlooding = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_InertGasFloodingAlert = Ios.gDo_InertGasFlooding;
                        gDo_InertGasFloodingAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_LaserErrorReset_Connect)
                {
                    try
                    {
                        Ios.gDo_LaserErrorReset = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_LaserErrorResetAlert = Ios.gDo_LaserErrorReset;
                        gDo_LaserErrorResetAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_LED_Green_Connect)
                {
                    try
                    {
                        Ios.gDo_LED_Green = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_LED_GreenAlert = Ios.gDo_LED_Green;
                        gDo_LED_GreenAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_LED_Yellow_Connect)
                {
                    try
                    {
                        Ios.gDo_LED_Yellow = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_LED_YellowAlert = Ios.gDo_LED_Yellow;
                        gDo_LED_YellowAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_LED_Red_Connect)
                {
                    try
                    {
                        Ios.gDo_LED_Red = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_LED_RedAlert = Ios.gDo_LED_Red;
                        gDo_LED_RedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_TL_Buzzer_Connect)
                {
                    try
                    {
                        Ios.gDo_TL_Buzzer = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_TL_BuzzerAlert = Ios.gDo_TL_Buzzer;
                        gDo_TL_BuzzerAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Single_Filter_Selected_Connect)
                {
                    try
                    {
                        Ios.gDo_Single_Filter_Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Single_Filter_SelectedAlert = Ios.gDo_Single_Filter_Selected;
                        gDo_Single_Filter_SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Dual_Filter_Selected_Connect)
                {
                    try
                    {
                        Ios.gDo_Dual_Filter_Selected = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Dual_Filter_SelectedAlert = Ios.gDo_Dual_Filter_Selected;
                        gDo_Dual_Filter_SelectedAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Filter_1_Inlet_Valve_Connect)
                {
                    try
                    {
                        Ios.gDo_Filter_1_Inlet_Valve = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Filter_1_Inlet_ValveAlert = Ios.gDo_Filter_1_Inlet_Valve;
                        gDo_Filter_1_Inlet_ValveAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Filter_1_Outlet_Valve_Connect)
                {
                    try
                    {
                        Ios.gDo_Filter_1_Outlet_Valve = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Filter_1_Outlet_ValveAlert = Ios.gDo_Filter_1_Outlet_Valve;
                        gDo_Filter_1_Outlet_ValveAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Filter_2_Inlet_Valve_Connect)
                {
                    try
                    {
                        Ios.gDo_Filter_2_Inlet_Valve = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Filter_2_Inlet_ValveAlert = Ios.gDo_Filter_2_Inlet_Valve;
                        gDo_Filter_2_Inlet_ValveAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Filter_2_Outlet_Valve_Connect)
                {
                    try
                    {
                        Ios.gDo_Filter_2_Outlet_Valve = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Filter_2_Outlet_ValveAlert = Ios.gDo_Filter_2_Outlet_Valve;
                        gDo_Filter_2_Outlet_ValveAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Ios_Connect.gDo_Single_Filter_Selection_Valve_Connect)
                {
                    try
                    {
                        Ios.gDo_Single_Filter_Selection_Valve = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.gDo_Single_Filter_Selection_ValveAlert = Ios.gDo_Single_Filter_Selection_Valve;
                        gDo_Single_Filter_Selection_ValveAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }


                #endregion
                #region Safety variables
                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_E_stop_Ch2_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_E_stop_Ch2_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_E_stop_Ch2_StatusAlert = Safetyvariables.sDi_E_stop_Ch2_Status;
                        sDi_E_stop_Ch2_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Control_Voltage_ON_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Control_Voltage_ON_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Control_Voltage_ON_StatusAlert = Safetyvariables.sDi_Control_Voltage_ON_Status;
                        sDi_Control_Voltage_ON_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Control_Voltage_OFF_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Control_Voltage_OFF_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Control_Voltage_OFF_StatusAlert = Safetyvariables.sDi_Control_Voltage_OFF_Status;
                        sDi_Control_Voltage_OFF_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_bE_Reset_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_bE_Reset_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_bE_Reset_StatusAlert = Safetyvariables.sDi_bE_Reset_Status;
                        sDi_bE_Reset_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_M_DoorLock_Ch2_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_M_DoorLock_Ch2_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_M_DoorLock_Ch2_StatusAlert = Safetyvariables.sDi_M_DoorLock_Ch2_Status;
                        sDi_M_DoorLock_Ch2_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Door_RFID_Ch1_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Door_RFID_Ch1_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Door_RFID_Ch1_StatusAlert = Safetyvariables.sDi_Door_RFID_Ch1_Status;
                        sDi_Door_RFID_Ch1_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Door_RFID_Ch2_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Door_RFID_Ch2_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Door_RFID_Ch2_StatusAlert = Safetyvariables.sDi_Door_RFID_Ch2_Status;
                        sDi_Door_RFID_Ch2_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Laser_RFID_ch1_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Laser_RFID_ch1_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Laser_RFID_ch1_StatusAlert = Safetyvariables.sDi_Laser_RFID_ch1_Status;
                        sDi_Laser_RFID_ch1_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Laser_RFID_ch2_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Laser_RFID_ch2_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Laser_RFID_ch2_StatusAlert = Safetyvariables.sDi_Laser_RFID_ch2_Status;
                        sDi_Laser_RFID_ch2_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_Heart_Thermo_Safety_Switch_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_Heart_Thermo_Safety_Switch_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_Heart_Thermo_Safety_Switch_StatusAlert = Safetyvariables.sDi_Heart_Thermo_Safety_Switch_Status;
                        sDi_Heart_Thermo_Safety_Switch_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.EL3022_Oxygen_Sensor_1_Connect)
                {
                    try
                    {
                        Safetyvariables.EL3022_Oxygen_Sensor_1 = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EL3022_Oxygen_Sensor_1Alert = Safetyvariables.EL3022_Oxygen_Sensor_1;
                        EL3022_Oxygen_Sensor_1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.EL3022_Oxygen_Sensor_2_Connect)
                {
                    try
                    {
                        Safetyvariables.EL3022_Oxygen_Sensor_2 = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EL3022_Oxygen_Sensor_2Alert = Safetyvariables.EL3022_Oxygen_Sensor_2;
                        EL3022_Oxygen_Sensor_2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.EL3312_Heater_Thermocouple_1_Connect)
                {
                    try
                    {
                        Safetyvariables.EL3312_Heater_Thermocouple_1 = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EL3312_Heater_Thermocouple_1Alert = Safetyvariables.EL3312_Heater_Thermocouple_1;
                        EL3312_Heater_Thermocouple_1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.EL3312_Heater_Thermocouple_2_Connect)
                {
                    try
                    {
                        Safetyvariables.EL3312_Heater_Thermocouple_2 = Adsreader.ReadDouble().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.EL3312_Heater_Thermocouple_2Alert = Safetyvariables.EL3312_Heater_Thermocouple_2;
                        EL3312_Heater_Thermocouple_2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_EDM_Control_Voltage_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_EDM_Control_Voltage_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_EDM_Control_Voltage_Out_OK_StatusAlert = Safetyvariables.sDi_EDM_Control_Voltage_Out_OK_Status;
                        sDi_EDM_Control_Voltage_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_EDM_DoorLock_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_EDM_DoorLock_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_EDM_DoorLock_Out_OK_StatusAlert = Safetyvariables.sDi_EDM_DoorLock_Out_OK_Status;
                        sDi_EDM_DoorLock_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_EDM_Oxygen_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_EDM_Oxygen_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_EDM_Oxygen_Out_OK_StatusAlert = Safetyvariables.sDi_EDM_Oxygen_Out_OK_Status;
                        sDi_EDM_Oxygen_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_EDM_Laser_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_EDM_Laser_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_EDM_Laser_Out_OK_StatusAlert = Safetyvariables.sDi_EDM_Laser_Out_OK_Status;
                        sDi_EDM_Laser_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDi_EDM_Heater_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDi_EDM_Heater_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDi_EDM_Heater_Out_OK_StatusAlert = Safetyvariables.sDi_EDM_Heater_Out_OK_Status;
                        sDi_EDM_Heater_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDo_Control_Voltage_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDo_Control_Voltage_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDo_Control_Voltage_Out_OK_StatusAlert = Safetyvariables.sDo_Control_Voltage_Out_OK_Status;
                        sDo_Control_Voltage_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDo_DoorLock_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDo_DoorLock_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDo_DoorLock_Out_OK_StatusAlert = Safetyvariables.sDo_DoorLock_Out_OK_Status;
                        sDo_DoorLock_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDo_Heater_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDo_Heater_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDo_Heater_Out_OK_StatusAlert = Safetyvariables.sDo_Heater_Out_OK_Status;
                        sDo_Heater_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDo_Laser_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDo_Laser_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDo_Laser_Out_OK_StatusAlert = Safetyvariables.sDo_Laser_Out_OK_Status;
                        sDo_Laser_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Safetyvariables_Connect.sDo_Oxygen_Out_OK_Status_Connect)
                {
                    try
                    {
                        Safetyvariables.sDo_Oxygen_Out_OK_Status = Adsreader.ReadBoolean().ToString();
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.sDo_Oxygen_Out_OK_StatusAlert = Safetyvariables.sDo_Oxygen_Out_OK_Status;
                        sDo_Oxygen_Out_OK_StatusAlert(new object(), alertEventArgs);
                    }
                    catch { }
                }


                #endregion
                #region:: Error_Code_Variables_Notification

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[1])
                {
                    try
                    {
                        Error_code_variables.Error[1] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error1Alert = Error_code_variables.Error[1].Substring(0, Error_code_variables.Error[1].IndexOf('\0'));
                        Error1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[2])
                {
                    try
                    {
                        Error_code_variables.Error[2] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error2Alert = Error_code_variables.Error[2].Substring(0, Error_code_variables.Error[2].IndexOf('\0'));
                        Error2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[3])
                {
                    try
                    {
                        Error_code_variables.Error[3] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error3Alert = Error_code_variables.Error[3].Substring(0, Error_code_variables.Error[3].IndexOf('\0'));
                        Error3Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[4])
                {
                    try
                    {
                        Error_code_variables.Error[4] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error4Alert = Error_code_variables.Error[4].Substring(0, Error_code_variables.Error[4].IndexOf('\0'));
                        Error4Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[5])
                {
                    try
                    {
                        Error_code_variables.Error[5] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error5Alert = Error_code_variables.Error[5].Substring(0, Error_code_variables.Error[5].IndexOf('\0'));
                        Error5Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[6])
                {
                    try
                    {
                        Error_code_variables.Error[6] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error6Alert = Error_code_variables.Error[6].Substring(0, Error_code_variables.Error[6].IndexOf('\0'));
                        Error6Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[7])
                {
                    try
                    {
                        Error_code_variables.Error[7] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error7Alert = Error_code_variables.Error[7].Substring(0, Error_code_variables.Error[7].IndexOf('\0'));
                        Error7Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[8])
                {
                    try
                    {
                        Error_code_variables.Error[8] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error8Alert = Error_code_variables.Error[8].Substring(0, Error_code_variables.Error[8].IndexOf('\0'));
                        Error8Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[9])
                {
                    try
                    {
                        Error_code_variables.Error[9] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error9Alert = Error_code_variables.Error[9].Substring(0, Error_code_variables.Error[9].IndexOf('\0'));
                        Error9Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[10])
                {
                    try
                    {
                        Error_code_variables.Error[10] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error10Alert = Error_code_variables.Error[10].Substring(0, Error_code_variables.Error[10].IndexOf('\0'));
                        Error10Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[11])
                {
                    try
                    {
                        Error_code_variables.Error[11] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error11Alert = Error_code_variables.Error[11].Substring(0, Error_code_variables.Error[11].IndexOf('\0'));
                        Error11Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[12])
                {
                    try
                    {
                        Error_code_variables.Error[12] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error12Alert = Error_code_variables.Error[12].Substring(0, Error_code_variables.Error[12].IndexOf('\0'));
                        Error12Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[13])
                {
                    try
                    {
                        Error_code_variables.Error[13] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error13Alert = Error_code_variables.Error[13].Substring(0, Error_code_variables.Error[13].IndexOf('\0'));
                        Error13Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[14])
                {
                    try
                    {
                        Error_code_variables.Error[14] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error14Alert = Error_code_variables.Error[14].Substring(0, Error_code_variables.Error[14].IndexOf('\0'));
                        Error14Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[15])
                {
                    try
                    {
                        Error_code_variables.Error[15] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error15Alert = Error_code_variables.Error[15].Substring(0, Error_code_variables.Error[15].IndexOf('\0'));
                        Error15Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[16])
                {
                    try
                    {
                        Error_code_variables.Error[16] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error16Alert = Error_code_variables.Error[16].Substring(0, Error_code_variables.Error[16].IndexOf('\0'));
                        Error16Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[17])
                {
                    try
                    {
                        Error_code_variables.Error[17] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error17Alert = Error_code_variables.Error[17].Substring(0, Error_code_variables.Error[17].IndexOf('\0'));
                        Error17Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[18])
                {
                    try
                    {
                        Error_code_variables.Error[18] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error18Alert = Error_code_variables.Error[18].Substring(0, Error_code_variables.Error[18].IndexOf('\0'));
                        Error18Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[19])
                {
                    try
                    {
                        Error_code_variables.Error[19] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error19Alert = Error_code_variables.Error[19].Substring(0, Error_code_variables.Error[19].IndexOf('\0'));
                        Error19Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[20])
                {
                    try
                    {
                        Error_code_variables.Error[20] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error20Alert = Error_code_variables.Error[20].Substring(0, Error_code_variables.Error[20].IndexOf('\0'));
                        Error20Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[21])
                {
                    try
                    {
                        Error_code_variables.Error[21] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error21Alert = Error_code_variables.Error[21].Substring(0, Error_code_variables.Error[21].IndexOf('\0'));
                        Error21Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[22])
                {
                    try
                    {
                        Error_code_variables.Error[22] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error22Alert = Error_code_variables.Error[22].Substring(0, Error_code_variables.Error[22].IndexOf('\0'));
                        Error22Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[23])
                {
                    try
                    {
                        Error_code_variables.Error[23] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error23Alert = Error_code_variables.Error[23].Substring(0, Error_code_variables.Error[23].IndexOf('\0'));
                        Error23Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[24])
                {
                    try
                    {
                        Error_code_variables.Error[24] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error24Alert = Error_code_variables.Error[24].Substring(0, Error_code_variables.Error[24].IndexOf('\0'));
                        Error24Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[25])
                {
                    try
                    {
                        Error_code_variables.Error[25] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error25Alert = Error_code_variables.Error[25].Substring(0, Error_code_variables.Error[25].IndexOf('\0'));
                        Error25Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[26])
                {
                    try
                    {
                        Error_code_variables.Error[26] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error26Alert = Error_code_variables.Error[26].Substring(0, Error_code_variables.Error[26].IndexOf('\0'));
                        Error26Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[27])
                {
                    try
                    {
                        Error_code_variables.Error[27] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error27Alert = Error_code_variables.Error[27].Substring(0, Error_code_variables.Error[27].IndexOf('\0'));
                        Error27Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[28])
                {
                    try
                    {
                        Error_code_variables.Error[28] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error28Alert = Error_code_variables.Error[28].Substring(0, Error_code_variables.Error[28].IndexOf('\0'));
                        Error28Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[29])
                {
                    try
                    {
                        Error_code_variables.Error[29] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error29Alert = Error_code_variables.Error[29].Substring(0, Error_code_variables.Error[29].IndexOf('\0'));
                        Error29Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[30])
                {
                    try
                    {
                        Error_code_variables.Error[30] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error30Alert = Error_code_variables.Error[30].Substring(0, Error_code_variables.Error[30].IndexOf('\0'));
                        Error30Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[31])
                {
                    try
                    {
                        Error_code_variables.Error[31] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error31Alert = Error_code_variables.Error[31].Substring(0, Error_code_variables.Error[31].IndexOf('\0'));
                        Error31Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[32])
                {
                    try
                    {
                        Error_code_variables.Error[32] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error32Alert = Error_code_variables.Error[32].Substring(0, Error_code_variables.Error[32].IndexOf('\0'));
                        Error32Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[33])
                {
                    try
                    {
                        Error_code_variables.Error[33] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error33Alert = Error_code_variables.Error[33].Substring(0, Error_code_variables.Error[33].IndexOf('\0'));
                        Error33Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[34])
                {
                    try
                    {
                        Error_code_variables.Error[34] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error34Alert = Error_code_variables.Error[34].Substring(0, Error_code_variables.Error[34].IndexOf('\0'));
                        Error34Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[35])
                {
                    try
                    {
                        Error_code_variables.Error[35] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error35Alert = Error_code_variables.Error[35].Substring(0, Error_code_variables.Error[35].IndexOf('\0'));
                        Error35Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[36])
                {
                    try
                    {
                        Error_code_variables.Error[36] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error36Alert = Error_code_variables.Error[36].Substring(0, Error_code_variables.Error[36].IndexOf('\0'));
                        Error36Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[37])
                {
                    try
                    {
                        Error_code_variables.Error[37] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error37Alert = Error_code_variables.Error[37].Substring(0, Error_code_variables.Error[37].IndexOf('\0'));
                        Error37Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[38])
                {
                    try
                    {
                        Error_code_variables.Error[38] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error38Alert = Error_code_variables.Error[38].Substring(0, Error_code_variables.Error[38].IndexOf('\0'));
                        Error38Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[39])
                {
                    try
                    {
                        Error_code_variables.Error[39] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error39Alert = Error_code_variables.Error[39].Substring(0, Error_code_variables.Error[39].IndexOf('\0'));
                        Error39Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[40])
                {
                    try
                    {
                        Error_code_variables.Error[40] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error40Alert = Error_code_variables.Error[40].Substring(0, Error_code_variables.Error[40].IndexOf('\0'));
                        Error40Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[41])
                {
                    try
                    {
                        Error_code_variables.Error[41] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error41Alert = Error_code_variables.Error[41].Substring(0, Error_code_variables.Error[41].IndexOf('\0'));
                        Error41Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[42])
                {
                    try
                    {
                        Error_code_variables.Error[42] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error42Alert = Error_code_variables.Error[42].Substring(0, Error_code_variables.Error[42].IndexOf('\0'));
                        Error42Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[43])
                {
                    try
                    {
                        Error_code_variables.Error[43] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error43Alert = Error_code_variables.Error[43].Substring(0, Error_code_variables.Error[43].IndexOf('\0'));
                        Error43Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[44])
                {
                    try
                    {
                        Error_code_variables.Error[44] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error44Alert = Error_code_variables.Error[44].Substring(0, Error_code_variables.Error[44].IndexOf('\0'));
                        Error44Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[45])
                {
                    try
                    {
                        Error_code_variables.Error[45] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error45Alert = Error_code_variables.Error[45].Substring(0, Error_code_variables.Error[45].IndexOf('\0'));
                        Error45Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[46])
                {
                    try
                    {
                        Error_code_variables.Error[46] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error46Alert = Error_code_variables.Error[46].Substring(0, Error_code_variables.Error[46].IndexOf('\0'));
                        Error46Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[47])
                {
                    try
                    {
                        Error_code_variables.Error[47] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error47Alert = Error_code_variables.Error[47].Substring(0, Error_code_variables.Error[47].IndexOf('\0'));
                        Error47Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[48])
                {
                    try
                    {
                        Error_code_variables.Error[48] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error48Alert = Error_code_variables.Error[48].Substring(0, Error_code_variables.Error[48].IndexOf('\0'));
                        Error48Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[49])
                {
                    try
                    {
                        Error_code_variables.Error[49] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error49Alert = Error_code_variables.Error[49].Substring(0, Error_code_variables.Error[49].IndexOf('\0'));
                        Error49Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[50])
                {
                    try
                    {
                        Error_code_variables.Error[50] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error50Alert = Error_code_variables.Error[50].Substring(0, Error_code_variables.Error[50].IndexOf('\0'));
                        Error50Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[51])
                {
                    try
                    {
                        Error_code_variables.Error[51] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error51Alert = Error_code_variables.Error[51].Substring(0, Error_code_variables.Error[51].IndexOf('\0'));
                        Error51Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[52])
                {
                    try
                    {
                        Error_code_variables.Error[52] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error52Alert = Error_code_variables.Error[52].Substring(0, Error_code_variables.Error[52].IndexOf('\0'));
                        Error52Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[53])
                {
                    try
                    {
                        Error_code_variables.Error[53] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error53Alert = Error_code_variables.Error[53].Substring(0, Error_code_variables.Error[53].IndexOf('\0'));
                        Error53Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[54])
                {
                    try
                    {
                        Error_code_variables.Error[54] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error54Alert = Error_code_variables.Error[54].Substring(0, Error_code_variables.Error[54].IndexOf('\0'));
                        Error54Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[55])
                {
                    try
                    {
                        Error_code_variables.Error[55] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error55Alert = Error_code_variables.Error[55].Substring(0, Error_code_variables.Error[55].IndexOf('\0'));
                        Error55Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[56])
                {
                    try
                    {
                        Error_code_variables.Error[56] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error56Alert = Error_code_variables.Error[56].Substring(0, Error_code_variables.Error[56].IndexOf('\0'));
                        Error56Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[57])
                {
                    try
                    {
                        Error_code_variables.Error[57] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error57Alert = Error_code_variables.Error[57].Substring(0, Error_code_variables.Error[57].IndexOf('\0'));
                        Error57Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[58])
                {
                    try
                    {
                        Error_code_variables.Error[58] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error58Alert = Error_code_variables.Error[58].Substring(0, Error_code_variables.Error[58].IndexOf('\0'));
                        Error58Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[59])
                {
                    try
                    {
                        Error_code_variables.Error[59] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error59Alert = Error_code_variables.Error[59].Substring(0, Error_code_variables.Error[59].IndexOf('\0'));
                        Error59Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[60])
                {
                    try
                    {
                        Error_code_variables.Error[60] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error60Alert = Error_code_variables.Error[60].Substring(0, Error_code_variables.Error[60].IndexOf('\0'));
                        Error60Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[61])
                {
                    try
                    {
                        Error_code_variables.Error[61] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error61Alert = Error_code_variables.Error[61].Substring(0, Error_code_variables.Error[61].IndexOf('\0'));
                        Error61Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[62])
                {
                    try
                    {
                        Error_code_variables.Error[62] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error62Alert = Error_code_variables.Error[62].Substring(0, Error_code_variables.Error[62].IndexOf('\0'));
                        Error62Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[63])
                {
                    try
                    {
                        Error_code_variables.Error[63] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error63Alert = Error_code_variables.Error[63].Substring(0, Error_code_variables.Error[63].IndexOf('\0'));
                        Error63Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[64])
                {
                    try
                    {
                        Error_code_variables.Error[64] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error64Alert = Error_code_variables.Error[64].Substring(0, Error_code_variables.Error[64].IndexOf('\0'));
                        Error64Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[65])
                {
                    try
                    {
                        Error_code_variables.Error[65] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error65Alert = Error_code_variables.Error[65].Substring(0, Error_code_variables.Error[65].IndexOf('\0'));
                        Error65Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[66])
                {
                    try
                    {
                        Error_code_variables.Error[66] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error66Alert = Error_code_variables.Error[66].Substring(0, Error_code_variables.Error[66].IndexOf('\0'));
                        Error66Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[67])
                {
                    try
                    {
                        Error_code_variables.Error[67] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error67Alert = Error_code_variables.Error[67].Substring(0, Error_code_variables.Error[67].IndexOf('\0'));
                        Error67Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[68])
                {
                    try
                    {
                        Error_code_variables.Error[68] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error68Alert = Error_code_variables.Error[68].Substring(0, Error_code_variables.Error[68].IndexOf('\0'));
                        Error68Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[69])
                {
                    try
                    {
                        Error_code_variables.Error[69] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error69Alert = Error_code_variables.Error[69].Substring(0, Error_code_variables.Error[69].IndexOf('\0'));
                        Error69Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[70])
                {
                    try
                    {
                        Error_code_variables.Error[70] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error70Alert = Error_code_variables.Error[70].Substring(0, Error_code_variables.Error[70].IndexOf('\0'));
                        Error70Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[71])
                {
                    try
                    {
                        Error_code_variables.Error[71] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error71Alert = Error_code_variables.Error[71].Substring(0, Error_code_variables.Error[71].IndexOf('\0'));
                        Error71Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[72])
                {
                    try
                    {
                        Error_code_variables.Error[72] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error72Alert = Error_code_variables.Error[72].Substring(0, Error_code_variables.Error[72].IndexOf('\0'));
                        Error72Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[73])
                {
                    try
                    {
                        Error_code_variables.Error[73] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error73Alert = Error_code_variables.Error[73].Substring(0, Error_code_variables.Error[73].IndexOf('\0'));
                        Error73Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[74])
                {
                    try
                    {
                        Error_code_variables.Error[74] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error74Alert = Error_code_variables.Error[74].Substring(0, Error_code_variables.Error[74].IndexOf('\0'));
                        Error74Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[75])
                {
                    try
                    {
                        Error_code_variables.Error[75] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error75Alert = Error_code_variables.Error[75].Substring(0, Error_code_variables.Error[75].IndexOf('\0'));
                        Error75Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[76])
                {
                    try
                    {
                        Error_code_variables.Error[76] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error76Alert = Error_code_variables.Error[76].Substring(0, Error_code_variables.Error[76].IndexOf('\0'));
                        Error76Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[77])
                {
                    try
                    {
                        Error_code_variables.Error[77] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error77Alert = Error_code_variables.Error[77].Substring(0, Error_code_variables.Error[77].IndexOf('\0'));
                        Error77Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[78])
                {
                    try
                    {
                        Error_code_variables.Error[78] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error78Alert = Error_code_variables.Error[78].Substring(0, Error_code_variables.Error[78].IndexOf('\0'));
                        Error78Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[79])
                {
                    try
                    {
                        Error_code_variables.Error[79] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error79Alert = Error_code_variables.Error[79].Substring(0, Error_code_variables.Error[79].IndexOf('\0'));
                        Error79Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[80])
                {
                    try
                    {
                        Error_code_variables.Error[80] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error80Alert = Error_code_variables.Error[80].Substring(0, Error_code_variables.Error[80].IndexOf('\0'));
                        Error80Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[81])
                {
                    try
                    {
                        Error_code_variables.Error[81] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error81Alert = Error_code_variables.Error[81].Substring(0, Error_code_variables.Error[81].IndexOf('\0'));
                        Error81Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[82])
                {
                    try
                    {
                        Error_code_variables.Error[82] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error82Alert = Error_code_variables.Error[82].Substring(0, Error_code_variables.Error[82].IndexOf('\0'));
                        Error82Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[83])
                {
                    try
                    {
                        Error_code_variables.Error[83] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error83Alert = Error_code_variables.Error[83].Substring(0, Error_code_variables.Error[83].IndexOf('\0'));
                        Error83Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[84])
                {
                    try
                    {
                        Error_code_variables.Error[84] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error84Alert = Error_code_variables.Error[84].Substring(0, Error_code_variables.Error[84].IndexOf('\0'));
                        Error84Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[85])
                {
                    try
                    {
                        Error_code_variables.Error[85] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error85Alert = Error_code_variables.Error[85].Substring(0, Error_code_variables.Error[85].IndexOf('\0'));
                        Error85Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Error[86])
                {
                    try
                    {
                        Error_code_variables.Error[86] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error86Alert = Error_code_variables.Error[86].Substring(0, Error_code_variables.Error[86].IndexOf('\0'));
                        Error86Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }  else if (e.NotificationHandle == Error_Code_variables_Connect.Error[87])
                {
                    try
                    {
                        Error_code_variables.Error[87] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error87Alert = Error_code_variables.Error[87].Substring(0, Error_code_variables.Error[87].IndexOf('\0'));
                        Error87Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }  else if (e.NotificationHandle == Error_Code_variables_Connect.Error[88])
                {
                    try
                    {
                        Error_code_variables.Error[88] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error88Alert = Error_code_variables.Error[88].Substring(0, Error_code_variables.Error[88].IndexOf('\0'));
                        Error88Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }  else if (e.NotificationHandle == Error_Code_variables_Connect.Error[89])
                {
                    try
                    {
                        Error_code_variables.Error[89] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Error89Alert = Error_code_variables.Error[89].Substring(0, Error_code_variables.Error[89].IndexOf('\0'));
                        Error89Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[1])
                {
                    try
                    {
                        Error_code_variables.Warning[1] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning1Alert = Error_code_variables.Warning[1].Substring(0, Error_code_variables.Warning[1].IndexOf('\0'));
                        Warning1Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[2])
                {
                    try
                    {
                        Error_code_variables.Warning[2] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning2Alert = Error_code_variables.Warning[2].Substring(0, Error_code_variables.Warning[2].IndexOf('\0'));
                        Warning2Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[3])
                {
                    try
                    {
                        Error_code_variables.Warning[3] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning3Alert = Error_code_variables.Warning[3].Substring(0, Error_code_variables.Warning[3].IndexOf('\0'));
                        Warning3Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[4])
                {
                    try
                    {
                        Error_code_variables.Warning[4] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning4Alert = Error_code_variables.Warning[4].Substring(0, Error_code_variables.Warning[4].IndexOf('\0'));
                        Warning4Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[5])
                {
                    try
                    {
                        Error_code_variables.Warning[5] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning5Alert = Error_code_variables.Warning[5].Substring(0, Error_code_variables.Warning[5].IndexOf('\0'));
                        Warning5Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[6])
                {
                    try
                    {
                        Error_code_variables.Warning[6] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning6Alert = Error_code_variables.Warning[6].Substring(0, Error_code_variables.Warning[6].IndexOf('\0'));
                        Warning6Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[7])
                {
                    try
                    {
                        Error_code_variables.Warning[7] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning7Alert = Error_code_variables.Warning[7].Substring(0, Error_code_variables.Warning[7].IndexOf('\0'));
                        Warning7Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[8])
                {
                    try
                    {
                        Error_code_variables.Warning[8] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning8Alert = Error_code_variables.Warning[8].Substring(0, Error_code_variables.Warning[8].IndexOf('\0'));
                        Warning8Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[9])
                {
                    try
                    {
                        Error_code_variables.Warning[9] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning9Alert = Error_code_variables.Warning[9].Substring(0, Error_code_variables.Warning[9].IndexOf('\0'));
                        Warning9Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[10])
                {
                    try
                    {
                        Error_code_variables.Warning[10] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning10Alert = Error_code_variables.Warning[10].Substring(0, Error_code_variables.Warning[10].IndexOf('\0'));
                        Warning10Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[11])
                {
                    try
                    {
                        Error_code_variables.Warning[11] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning11Alert = Error_code_variables.Warning[11].Substring(0, Error_code_variables.Warning[11].IndexOf('\0'));
                        Warning11Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[12])
                {
                    try
                    {
                        Error_code_variables.Warning[12] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning12Alert = Error_code_variables.Warning[12].Substring(0, Error_code_variables.Warning[12].IndexOf('\0'));
                        Warning12Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }

                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[13])
                {
                    try
                    {
                        Error_code_variables.Warning[13] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning13Alert = Error_code_variables.Warning[13].Substring(0, Error_code_variables.Warning[13].IndexOf('\0'));
                        Warning13Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[14])
                {
                    try
                    {
                        Error_code_variables.Warning[14] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning14Alert = Error_code_variables.Warning[14].Substring(0, Error_code_variables.Warning[14].IndexOf('\0'));
                        Warning14Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[15])
                {
                    try
                    {
                        Error_code_variables.Warning[15] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning15Alert = Error_code_variables.Warning[15].Substring(0, Error_code_variables.Warning[15].IndexOf('\0'));
                        Warning15Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[16])
                {
                    try
                    {
                        Error_code_variables.Warning[16] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning16Alert = Error_code_variables.Warning[16].Substring(0, Error_code_variables.Warning[16].IndexOf('\0'));
                        Warning16Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }
                else if (e.NotificationHandle == Error_Code_variables_Connect.Warning[17])
                {
                    try
                    {
                        Error_code_variables.Warning[17] = new string(Adsreader.ReadChars(5)) + "\0";
                        alertEventArgs = new AlertEventArgs();
                        alertEventArgs.Warning17Alert = Error_code_variables.Warning[17].Substring(0, Error_code_variables.Warning[17].IndexOf('\0'));
                        Warning17Alert(new object(), alertEventArgs);
                    }
                    catch { }
                }


                #endregion

            }

            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(e.NotificationHandle.ToString(), "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                System.Windows.Forms.MessageBox.Show(Convert.ToString(e.NotificationHandle), "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);

            }
        }

        #endregion

        #region::Input_To_PLC

        public bool PlcControlInputs(string value, bool Flag)
        {
            try
            {

                foreach (var field in typeof(gHmiControl).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(ghmiControl).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);

                    }


                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool PlcParamInputs(string value, double Flag)
        {
            try
            {

                foreach (var field in typeof(gHmiParam).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(ghmiParam).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);

                    }


                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool PlcLoopParamInputs(string value, double Flag)
        {
            try
            {

                foreach (var field in typeof(LoopParameters).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(loopParameters).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);

                    }


                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool PlcLoopParamInputs(string value, bool Flag)
        {
            try
            {

                foreach (var field in typeof(LoopParameters).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(loopParameters).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);

                    }


                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        #endregion

        #region::Writing_Func_Button
        public bool writeHmiControlvalues(string value, bool Flag)
        {
            try
            {

                foreach (var field in typeof(gHmiControlHandler).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(ghmicontrolHandler).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);
                        break;
                    }


                }
                return true;
            }
            catch (TwinCAT.Ads.AdsErrorException ex)
            {

                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }
            catch (Exception ex1)
            {

                System.Windows.Forms.MessageBox.Show(ex1.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }


        }

        public bool writeHmiParamvalues(string value, double Flag)
        {
            try
            {

                foreach (var field in typeof(gHmiParamHandler).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(ghmiparamHandler).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);
                        break;
                    }
                }
                return true;
            }
            catch (TwinCAT.Ads.AdsErrorException ex)
            {

                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }
            catch (Exception ex1)
            {
                System.Windows.Forms.MessageBox.Show(ex1.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }

        }

        public bool writeLoopControlvalues(string value, bool Flag)
        {
            try
            {

                foreach (var field in typeof(LoopParametersHandler).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(loopparametersHandler).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);
                        break;
                    }
                }
                return true;
            }
            catch (TwinCAT.Ads.AdsErrorException ex)
            {

                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }
            catch (Exception ex1)
            {
                System.Windows.Forms.MessageBox.Show(ex1.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }
        }

        public bool writeLoopControlvalues1(string value, Int16 Flag)
        {
            try
            {

                tcClient.WriteAny(loopparametersHandler.CountDownValueHandler, Flag);
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool writeLoopControlvalues(string value, double Flag)
        {
            try
            {

                foreach (var field in typeof(LoopParametersHandler).GetFields(BindingFlags.Instance |
                                                 BindingFlags.NonPublic |
                                                 BindingFlags.Public))
                {
                    Int32 Ivalue = Int32.Parse(value);

                    if (field.GetValue(loopparametersHandler).Equals(Ivalue))
                    {
                        tcClient.WriteAny(Ivalue, Flag);
                        break;
                    }
                }
                return true;
            }
            catch (TwinCAT.Ads.AdsErrorException ex)
            {

                System.Windows.Forms.MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }
            catch (Exception ex1)
            {
                System.Windows.Forms.MessageBox.Show(ex1.Message, "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                return false;
            }
        }

        #endregion

        #region::IPC_Disconnect
        public void disconnect()
        {
            tcClient.Dispose();
        }
        #endregion

    }
}

#region::Alert_Events

public class AlertEventArgs : EventArgs
{
    #region::gAgSensorReadOut

    private string _PC_PressureAlert;
    private string _Inertgas_PressureAlert;
    private string _PC_Oxygen_LevelAlert;
    private string _Filt_O2_LevelAlert;
    private string _Thermocouple_ReadingAlert;
    private string _Thermocouple_Reading_2Alert;
    private string _Compressor_Pressure_LevelAlert;
    private string _ScannerTemperatureAlert;
    private string _Blower_PressureAlert;
    private string _Blower_AirflowAlert;
    private string _DiffPressure_F1Alert;
    private string _DiffPressure_F2Alert;
    private string _PC_TemperatureAlert;
    private string _Inertgas_AirflowAlert;

    #endregion

    #region::gAxisFeedback

    private string _Axes_PoweredAlert;
    private string _Recoater_Homing_DoneAlert;
    private string _RecoaterRight_Homing_DoneAlert;
    private string _Z_Homing_DoneAlert;
    private string _Z_BottomHomedAlert;
    private string _Disp_HomedAlert;
    private string _Reset_DoneAlert;
    private string _AxisInErrorAlert;
    private string _ZenableErrorAlert;
    private string _RecoenableErrorAlert;
    private string _DispenableErrorAlert;
    private string _Disp_BottomHomedAlert;
    private string _Error_Ack_DoneAlert;
    private string _Error_Reset_DoneAlert;
    private string _Z_ReadPositionAlert;
    private string _R_ReadPositionAlert;
    private string _D_ReadPositionAlert;
    private string _Z_ReadTorqueAlert;
    private string _R_ReadTorqueAlert;
    private string _D_ReadTorqueAlert;
    private string _Z_Motor_TemperatureAlert;
    private string _R_Motor_TemperatureAlert;
    private string _D_Motor_TemperatureAlert;
    private string _ZaxisErrIDAlert;
    private string _DispaxisErrIDAlert;
    private string _RecoaxisErrIDAlert;

    private string _Z_BB_TriggeredAlert;
    private string _D_BB_TriggeredAlert;
    private string _R_RH_TriggeredAlert;
    private string _Z_TB_TriggeredAlert;
    private string _R_LH_TriggeredAlert;
    private string _D_TB_TriggeredAlert;
    private string _All_Error_OkAlert;
    private string _Z_NcAxisErrorAlert;
    private string _R_NcAxisErrorAlert;
    private string _D_NcAxisErrorAlert;
    private string _Z_AxisStatusAlert;
    private string _D_AxisStatusAlert;
    private string _R_AxisStatusAlert;
    private string _All_Filtration_Valvs_OKAlert;
    private string _Filter_1_CloggedAlert;
    private string _Filter_2_CloggedAlert;
    private string _PowderEmptyAlert;

    private string _RFS_Flooding_ONAlert;
    private string _PC_FloodingHP_ONAlert;
    private string _PC_FloodingLP_ONAlert;
    private string _ScannerAirSupply_ONAlert;
    private string _ScannerCoolingFan_ONAlert;
    private string _InflatableSeal_ONAlert;
    private string _PC_O2Exhaust_ONAlert;
    private string _PC_PressureExhaust_ONAlert;
    private string _O2_Below_2Alert;
    private string _Z_In_ReadyModeAlert;
    private string _Disp_In_ReadyModeAlert;
    private string _Reco_In_ReadyModeAlert;
    private string _Pc_De_PressurizedAlert;
    private string _Filter_1_Clogging_Alert_Alert;
    private string _Filter_2_Clogging_Alert_Alert;
    private string _PC_Glove_DoorClosed_Alert;
    private string _PC_Main_Door_Closed_Alert;
    private string _start_sintering_Alert;
    private string _Inert_gas_selection_not_done_Alert;
    private string _filter_selection_not_done_Alert;
    #endregion

    #region::gHmiControl

    private string _ZaxisHomeAlert;
    private string _Z_JogPosAlert;
    private string _Z_JogNegAlert;
    private string _Z_PJogbyPosAlert;
    private string _Z_NJogbyPosAlert;
    private string _StopAxisAlert;
    private string _Z_HaltAlert;
    private string _Z_StopAlert;
    private string _DispHomeAlert;
    private string _DispJogPosAlert;
    private string _DispJogNegAlert;
    private string _DispPJog_by_PosAlert;
    private string _DispNJog_by_PosAlert;
    private string _StopAxisDispAlert;
    private string _DispHaltAlert;
    private string _DispStopAlert;
    private string _RecoLeftHomeAlert;
    private string _RecoRightHomeAlert;
    private string _RecoJogPosAlert;
    private string _RecoJogNegAlert;
    private string _RecoPJog_by_PosAlert;
    private string _RecoNJog_by_PosAlert;
    private string _StopAxisRecoAlert;
    private string _RecoHaltAlert;
    private string _PCIlluminationAlert;
    private string _PC_CoolingFanAlert;
    private string _ControlVoltageOnAlert;
    private string _HeaterOnAlert;
    private string _AxisReleaseAlert;
    private string _ServAxisReleaseAlert;
    private string _ArgonBottleOnAlert;
    private string _InertGasFloodAlert;
    private string _SievingUnit_InertGasFloodAlert;
    private string _Platform_LevelingAlert;
    private string _RFS_FloodingAlert;
    private string _All_Flooding_OnAlert;
    private string _ServAll_Flooding_OFFAlert;
    private string _AckAxisErrorAlert;
    private string _Loop_Conditions_OkAlert;
    private string _DoorLockAlert;
    private string _StartPrintAlert;
    private string _StopPrintAlert;
    private string _Reset_AllAlert;
    private string _Pause_PrintAlert;
    private string _Resume_PrintAlert;
    private string _Hard_StopAlert;
    private string _CancelStartAlert;
    private string _Z_BB_To_BHAlert;
    private string _Z_TB_To_THAlert;
    private string _Bypass_OxySafetyAlert;
    private string _Drive_ResetAlert;
    private string _ManualLaserOnAlert;
    private string _BlowerOnAlert;
    private string _HomeAllAlert;
    private string _GloveDoorLockAlert;
    private string _R_RB_To_RHAlert;
    private string _R_LB_To_LHAlert;
    private string _D_BB_To_BHAlert;
    private string _D_TB_To_THAlert;
    private string _PCflooding_At_HPAlert;
    private string _PCflooding_At_LPAlert;
    private string _ScannerAirSupplayAlert;
    private string _PC_O2_exhaustONAlert;
    private string _PC_Pressure_exhaustONAlert;
    private string _InflatableSealAirONAlert;
    private string _JobPreparationAlert;
    private string _OxLt2Alert;
    private string _OxLt5Alert;
    private string _OxLt17Alert;
    private string _OxLt19Alert;
    private string _Heater_ON_AfterBuildAlert;
    private string _Blower_ON_AfterBuildAlert;
    private string _Flooding_ON_AfterBuildAlert;
    private string _Auto_Blower_ControlAlert;

    private string _ADS_Build_TopLimAlert;
    private string _ADS_Build_BottomLimAlert;
    private string _ADS_Dispenser_TopLimAlert;
    private string _ADS_Dispenser_BottomLimAlert;
    private string _ADS_Recoater_LeftLimAlert;
    private string _ADS_Recoater_RightLimAlert;

    private string _PC_De_DepressurizeAlert;
    private string _PowderCleaningAlert;

    private string _SingleFilterAlert;
    private string _DualFilterAlert;

    private string _N2GasSelectedAlert;
    private string _ArgonGasSelectedAlert;

    private string _layer_execution_ended;
    private string _layer_execution_started;

    private string _ActivateConfigurationAlert;
    #endregion

    #region::gHmiParam

    private string _ZaxVelocityAlert;
    private string _DispVelocityAlert;
    private string _RecoVelocityAlert;
    private string _ZaxJogPosparamAlert;
    private string _DispJogPosparamAlert;
    private string _RecoJogPosparamAlert;
    private string _Heater_TempAlert;
    private string _PCpressureValueAlert;
    private string _PCoxyThresholdValueAlert;
    private string _TimeDelayAlert;
    private string _BlowerSpeedAlert;
    private string _SetOxygenAlert;
    private string _Z_TorqueLimitAlert;
    private string _R_TorqueLimitAlert;
    private string _D_TorqueLimitAlert;
    private string _PC_DoorThresholdValueAlert;

    private string _Ads_Build_TopLimPosAlert;
    private string _Ads_Build_BottomLimPosAlert;
    private string _Ads_Dispenser_TopLimPosAlert;
    private string _Ads_Dispenser_BottomLimPosAlert;
    private string _Ads_Recoater_LeftLimPosAlert;
    private string _Ads_Recoater_RightLimPosAlert;
    private string _SetPowderEmptyWarningAlert;
    private string _Z_BL_CompensationAlert;
    private string _Disp_BL_CompensationAlert;
    private string _Reco_BL_CompensationAlert;

    private string _Filter_Clogging_PressureAlert;
    private string _Filter_Clogged_PressureAlert;
    private string _Safe_DoorOpen_tempAlert;
    private string _Safe_DoorOpen_OxyAlert;
    private string _PC_Temp_ThresholdValueAlert;
    private string _BlowerONlimitAlert;
    private string _BlowerOFFlimitAlert;
    private string _MaxVelocityAlert;
    private string _MinVelocitylert;
    private string _RecoMaxVelocityAlert;
    private string _RecoSafeVelocityAlert;
    private string _Z_axisDevAlert;
    private string _D_axisDevAlert;
    private string _R_axisDevAlert;

    #endregion

    #region::LoopParameters

    private string _PowderDosageAlert;
    private string _LayerStartAlert;
    private string _Leveling_DoneAlert;
    private string _Layer_ThicknessAlert;
    private string _Z_VelocityAlert;
    private string _D_VelocityAlert;
    private string _R_VelocityAlert;
    private string _RR_VelocityAlert;
    private string _Reco_LevelingVelAlert;
    private string _Process_AbortedAlert;
    private string _Process_PausedAlert;
    private string _Reset_DoneLoopAlert;
    private string _CountDownValueAlert;
    private string _TimeUpAlert;
    private string _LogDataAlert;
    private string _LayerEndAlert;
    private string _R_LoopDistanceAlert;
    private string _Print_StoppedAlert;
    private string _Z_bufferDistanceAlert;
    private string _D_bufferDistanceAlert;
    private string _Selected_PowderAlert;
    private string _HMI_ClosedAlert;

    #endregion

    #region::IO_Feedback

    private string _DCsupply_OKAlert;
    private string _Dc_48vSupply_OKAlert;
    private string _ScannerSupply_OKAlert;
    private string _AxesFuseSupply_OKAlert;
    private string _AxesMainSupply_OKAlert;
    private string _SievingUnitSupply_OKAlert;
    private string _R_LeftLSAlert;
    private string _R_RightLSAlert;
    private string _R_LeftBackUpLSAlert;
    private string _R_RightBackUpLSAlert;
    private string _Disp_TopLSAlert;
    private string _Disp_BottomLSAlert;
    private string _Disp_BottomBackupLSAlert;
    private string _Disp_TopBackupLSAlert;
    private string _Z_TopLSAlert;
    private string _Z_BottomLSAlert;
    private string _Z_BottomBackupLSAlert;
    private string _Z_TopBackupLSAlert;
    private string _Filter2OutletClosedAlert;
    private string _GloveDoorOpen_M_feedbackAlert;
    private string _GloveDoorClosedAlert;
    private string _ScannerCompressedAirAlert;
    private string _EP_coolingFanAlert;
    private string _PC_Monitor_PS_FuseAlert;
    private string _PneumaticValves_PS_FuseAlert;
    private string _LaserPSReadyAlert;
    private string _ControlVoltageOnStatusAlert;



    private string _Filter_1_InletClosedAlert;
    private string _Filter_1_OutletClosedAlert;
    private string _Filter_2_InletClosedAlert;
    private string _Filter_2_OutletClosedAlert;
    private string _Filter1SelectedAlert;
    private string _Filter2SelectedAlert;
    private string _CollectorTank_1_PlacedAlert;
    private string _CollectorTank_2_PlacedAlert;
    private string _PowerSupply_15VDC_1_ONAlert;
    private string _PowerSupply_15VDC_2_ONAlert;
    private string _Filter_1_PlacedAlert;
    private string _Filter_2_PlacedAlert;
    private string _CollectorTankfullAlert;
    private string _AirOutletFixedAlert;
    private string _FiltrationSupply_OKAlert;
    private string _LaserSupply_OKAlert;
    private string _LaserIs_ReadyAlert;
    private string _LaserEmissionONAlert;
    private string _LaserIsInErrorAlert;
    private string _PC_Monito_Scanner_PS_FuseAlert;
    private string _PnematicValves_PS_FuseAlert;
    private string _Sensors_PS_FuseAlert;
    private string _ChillerSupply_OKAlert;
    private string _E_stop_Ch1_SIGAlert;
    private string _E_stop_Ch2_SIGAlert;
    private string _Control_Voltage_OFFAlert;
    private string _E_DoorLock_Ch1Alert;
    private string _E_DoorLock_Ch2Alert;

    private string _Door_RFID_Ch1Alert;
    private string _Door_RFID_Ch2Alert;
    private string _Laser_RFID_Ch1Alert;
    private string _Laser_RFID_Ch2Alert;
    private string _EDM_Control_Voltage_Out_OKAlert;
    private string _EDM_DoorLock_Out_OK_StatusAlert;
    private string _EDM_Oxygen_Out_OK_StatusAlert;
    private string _EDM_Laser_Out_OK_StatusAlert;
    private string _EDM_Heater_Out_OK_StatusAlert;

    private string _PLC_SIG_to_PC_LightAlert;
    private string _PLC_SIG_to_PLC_ReadyAlert;
    private string _PLC_SIG_to_HeaterONAlert;
    private string _PLC_SIG_to_PC_DoorCloseAlert;
    private string _PLC_SIG_to_GloveDoorOpenAlert;
    private string _PLC_SIG_to_JobStartAlert;
    private string _PLC_SIG_to_Safe_BlowerONAlert;
    private string _PLC_SIG_to_ServiceAccessSwitchONAlert;
    private string _PLC_SIG_to_HighFloodingValveONAlert;
    private string _PLC_SIG_to_RFS_ValveONAlert;
    private string _PLC_SIG_to_LowFloodingValveONAlert;
    private string _PLC_SIG_to_PCo2ExhaustONAlert;
    private string _PLC_SIG_to_PC_PressureExhaustONAlert;
    private string _PLC_SIG_to_ScannerComAirONAlert;
    private string _PLC_SIG_to_N2_External_SupplyONsAlert;
    private string _PLC_SIG_to_GreenLED_ONAlert;
    private string _PLC_SIG_to_YellowLED_ONAlert;
    private string _PLC_SIG_to_RedLED_ONAlert;
    private string _PLC_SIG_to_Buzzer_ONAlert;
    private string _PLC_SIG_to_Single_Filter_SelectedAlert;
    private string _PLC_SIG_to_Dual_Filter_SelectedAlert;
    private string _PLC_SIG_to_Filter_1_Inlet_OpenAlert;
    private string _PLC_SIG_to_Filter_1_Outlet_OpenAlert;
    private string _PLC_SIG_to_Filter_2_Inlet_OpenAlert;
    private string _PLC_SIG_to_Filter_2_Outlet_OpenAlert;
    private string _PLC_SIG_to_Single_Filter_SelectAlert;
    private string _PLC_SIG_to_Control_Voltage_Out_OKAlert;
    private string _PLC_SIG_to_DoorLock_Out_OKAlert;
    private string _PLC_SIG_to_Heater_Out_OKAlert;
    private string _PLC_SIG_to_Laser_Out_OKAlert;
    private string _PLC_SIG_to_Oxygen_Out_OKAlert;
    private string _PLC_SIG_to_InrtGas_SelectAlert;

    private string _Filter_1_InletOpenAlert;
    private string _Filter_1_OutletOpenAlert;
    private string _Filter_2_InletOpenAlert;
    private string _Filter_2_OutletOpenAlert;
    private string _EP_DoorClosedAlert;
    private string _safetyIsIN_RunAlert;

    private string _gDi_ScannerSupply_OkAlert;
    private string _gDi_ControlVoltageIsOnAlert;
    private string _gDi_48vSupply_OKAlert;
    private string _gDi_Machine_RebootAlert;
    private string _gDi_R_LeftLSAlert;
    private string _gDi_R_RightLSAlert;
    private string _gDi_R_LeftBackUpAlert;
    private string _gDi_R_RightBackUpAlert;
    private string _gDi_Disp_TopLSAlert;
    private string _gDi_Disp_BottomLSAlert;
    private string _gDi_Disp_BottomBackupLSAlert;
    private string _gDi_Disp_TopBackupLSAlert;
    private string _gDi_Z_TopLSAlert;

    private string _gDi_Z_BottomLSAlert;
    private string _gDi_Z_BottomBackupLSAlert;
    private string _gDi_Z_TopBackupLSAlert;
    private string _gDi_Filter_1_InletOpenAlert;
    private string _gDi_Filter_1_OutletOpenAlert;
    private string _gDi_Filter_2_InletOpenAlert;
    private string _gDi_Filter_2_OutletOpenAlert;
    private string _gDi_Filter1SelectedAlert;
    private string _gDi_CollectorTankfullAlert;
    private string _gDi_AirOutletFixedAlert;
    private string _gDi_FiltrationSupply_okAlert;
    private string _gDi_LaserSupply_okAlert;
    private string _gDi_LaserPSReadyAlert;
    private string _gDi_LaserEmissionONAlert;
    private string _gDi_LaserIsInErrorAlert;
    private string _gDi_PC_Monitor_PS_FuseAlert;

    private string _gDi_PneumaticValves_PS_FuseAlert;
    private string _gDi_Sensors_PS_FuseAlert;
    private string _gDi_ChillerSupply_okAlert;
    private string _gDi_Filter_1_InletClosedAlert;
    private string _gDi_Filter_1_OutletClosedAlert;
    private string _gDi_Filter_2_InletClosedAlert;
    private string _gDi_Filter_2_OutletClosedAlert;
    private string _gDi_Dual_Filter_SelectedAlert;
    private string _gDi_Collector_Tank_1_PlacedAlert;
    private string _gDi_Collector_Tank_2_PlacedAlert;
    private string _gDi_15VDC_PowerSupply_1_ONAlert;
    private string _gDi_15VDC_PowerSupply_2_ONAlert;
    private string _gDi_Filter_1_PlacedAlert;
    private string _gDi_Filter_2_PlacedAlert;
    private string _gDi_EP_DoorClosedAlert;

    private string _gDo_IlluminationOnAlert;
    private string _gDo_PLC_ReadyAlert;
    private string _gDo_Laser_in_ReadyAlert;
    private string _gDo_HeaterOnAlert;
    private string _gDo_ProgramResettedAlert;
    private string _gDo_PCDoor_CloseAlert;
    private string _gDo_GloveDoor_CloseAlert;
    private string _gDo_JobStartAlert;
    private string _gDo_Safe_Blower_ONAlert;
    private string _gDo_ServiceAxisSwitchAlert;
    private string _gDo_PCfloodingValve1HPAlert;
    private string _gDo_RFSFloodingAlert;
    private string _gDo_PCfloodingValve1LPAlert;

    private string _gDo_InertGasSelectionAlert;
    private string _gDo_PCpressureExhaustAlert;
    private string _gDo_ScannerCompressedAirAlert;
    private string _gDo_InertGasFloodingAlert;
    private string _gDo_LaserErrorResetAlert;
    private string _gDo_LED_GreenAlert;
    private string _gDo_LED_YellowAlert;
    private string _gDo_LED_RedAlert;
    private string _gDo_TL_BuzzerAlert;
    private string _gDo_Single_Filter_SelectedAlert;
    private string _gDo_Dual_Filter_SelectedAlert;
    private string _gDo_Filter_1_Inlet_ValveAlert;
    private string _gDo_Filter_1_Outlet_ValveAlert;
    private string _gDo_Filter_2_Inlet_ValveAlert;
    private string _gDo_Filter_2_Outlet_ValveAlert;
    private string _gDo_Single_Filter_Selection_ValveAlert;

    #endregion

    #region
    private string _sDi_E_stop_Ch1_StatusAlert;
    private string _sDi_E_stop_Ch2_StatusAlert;
    private string _sDi_Control_Voltage_ON_StatusAlert;
    private string _sDi_Control_Voltage_OFF_StatusAlert;
    private string _sDi_bE_Reset_StatusAlert;
    private string _sDi_M_DoorLock_Ch2_StatusAlert;
    private string _sDi_Door_RFID_Ch1_StatusAlert;
    private string _sDi_Door_RFID_Ch2_StatusAlert;
    private string _sDi_Laser_RFID_ch1_StatusAlert;
    private string _sDi_Laser_RFID_ch2_StatusAlert;
    private string _sDi_Heart_Thermo_Safety_Switch_StatusAlert;

    private string _EL3022_Oxygen_Sensor_1Alert;
    private string _EL3022_Oxygen_Sensor_2Alert;
    private string _EL3312_Heater_Thermocouple_1Alert;
    private string _EL3312_Heater_Thermocouple_2Alert;

    private string _sDi_EDM_Control_Voltage_Out_OK_StatusAlert;
    private string _sDi_EDM_DoorLock_Out_OK_StatusAlert;
    private string _sDi_EDM_Oxygen_Out_OK_StatusAlert;
    private string _sDi_EDM_Laser_Out_OK_StatusAlert;
    private string _sDi_EDM_Heater_Out_OK_StatusAlert;

    private string _sDo_Control_Voltage_Out_OK_StatusAlert;
    private string _sDo_DoorLock_Out_OK_StatusAlert;
    private string _sDo_Heater_Out_OK_StatusAlert;
    private string _sDo_Laser_Out_OK_StatusAlert;
    private string _sDo_Oxygen_Out_OK_StatusAlert;

    #endregion

    #region Error_Code_Variables

    private string _Error1;
    private string _Error2;
    private string _Error3;
    private string _Error4;
    private string _Error5;
    private string _Error6;
    private string _Error7;
    private string _Error8;
    private string _Error9;
    private string _Error10;
    private string _Error11;
    private string _Error12;
    private string _Error13;
    private string _Error14;
    private string _Error15;
    private string _Error16;
    private string _Error17;
    private string _Error18;
    private string _Error19;
    private string _Error20;
    private string _Error21;
    private string _Error22;
    private string _Error23;
    private string _Error24;
    private string _Error25;
    private string _Error26;
    private string _Error27;
    private string _Error28;
    private string _Error29;
    private string _Error30;
    private string _Error31;
    private string _Error32;
    private string _Error33;
    private string _Error34;
    private string _Error35;
    private string _Error36;
    private string _Error37;
    private string _Error38;
    private string _Error39;
    private string _Error40;
    private string _Error41;
    private string _Error42;
    private string _Error43;
    private string _Error44;
    private string _Error45;
    private string _Error46;
    private string _Error47;
    private string _Error48;
    private string _Error49;
    private string _Error50;
    private string _Error51;
    private string _Error52;
    private string _Error53;
    private string _Error54;
    private string _Error55;
    private string _Error56;
    private string _Error57;
    private string _Error58;
    private string _Error59;
    private string _Error60;
    private string _Error61;
    private string _Error62;
    private string _Error63;
    private string _Error64;
    private string _Error65;
    private string _Error66;
    private string _Error67;
    private string _Error68;
    private string _Error69;
    private string _Error70;
    private string _Error71;
    private string _Error72;
    private string _Error73;
    private string _Error74;
    private string _Error75;
    private string _Error76;
    private string _Error77;
    private string _Error78;
    private string _Error79;
    private string _Error80;
    private string _Error81;
    private string _Error82;
    private string _Error83;
    private string _Error84;
    private string _Error85;
    private string _Error86;
    private string _Error87;
    private string _Error88;
    private string _Error89;


    private string _Warning1;
    private string _Warning2;
    private string _Warning3;
    private string _Warning4;
    private string _Warning5;
    private string _Warning6;
    private string _Warning7;
    private string _Warning8;
    private string _Warning9;
    private string _Warning10;
    private string _Warning11;
    private string _Warning12;
    private string _Warning13;
    private string _Warning14;
    private string _Warning15;
    private string _Warning16;
    private string _Warning17;



    #endregion

    #region Get/Set Properties

    #region::gAgSensorReadOut

    public string PC_PressureAlert
    {
        get { return _PC_PressureAlert; }
        set { _PC_PressureAlert = value; }
    }

    public string Inertgas_PressureAlert
    {
        get { return _Inertgas_PressureAlert; }
        set { _Inertgas_PressureAlert = value; }
    }

    public string PC_Oxygen_LevelAlert
    {
        get { return _PC_Oxygen_LevelAlert; }
        set { _PC_Oxygen_LevelAlert = value; }
    }

    public string Filt_O2_LevelAlert
    {
        get { return _Filt_O2_LevelAlert; }
        set { _Filt_O2_LevelAlert = value; }
    }

    public string Thermocouple_ReadingAlert
    {
        get { return _Thermocouple_ReadingAlert; }
        set { _Thermocouple_ReadingAlert = value; }
    }
    public string Thermocouple_Reading_2Alert
    {
        get { return _Thermocouple_Reading_2Alert; }
        set { _Thermocouple_Reading_2Alert = value; }
    }

    public string Compressor_Pressure_LevelAlert
    {
        get { return _Compressor_Pressure_LevelAlert; }
        set { _Compressor_Pressure_LevelAlert = value; }
    }

    public string ScannerTemperatureAlert
    {
        get { return _ScannerTemperatureAlert; }
        set { _ScannerTemperatureAlert = value; }
    }

    public string Blower_PressureAlert
    {
        get { return _Blower_PressureAlert; }
        set { _Blower_PressureAlert = value; }
    }

    public string Blower_AirflowAlert
    {
        get { return _Blower_AirflowAlert; }
        set { _Blower_AirflowAlert = value; }
    }

    public string DiffPressure_F1Alert
    {
        get { return _DiffPressure_F1Alert; }
        set { _DiffPressure_F1Alert = value; }
    }

    public string DiffPressure_F2Alert
    {
        get { return _DiffPressure_F2Alert; }
        set { _DiffPressure_F2Alert = value; }
    }

    public string PC_TemperatureAlert
    {
        get { return _PC_TemperatureAlert; }
        set { _PC_TemperatureAlert = value; }
    }

    public string Inertgas_AirflowAlert
    {
        get { return _Inertgas_AirflowAlert; }
        set { _Inertgas_AirflowAlert = value; }
    }

    #endregion

    #region::gAxisFeedback

    public string start_sintering_Alert
    {
        get { return _start_sintering_Alert; }
        set { _start_sintering_Alert = value; }
    }
    
        public string Inert_gas_selection_not_done_Alert
    {
        get { return _Inert_gas_selection_not_done_Alert; }
        set { _Inert_gas_selection_not_done_Alert = value; }
    }
    public string filter_selection_not_done_Alert
    {
        get { return _filter_selection_not_done_Alert; }
        set { _filter_selection_not_done_Alert = value; }
    }
    
    public string Axes_PoweredAlert
    {
        get { return _Axes_PoweredAlert; }
        set { _Axes_PoweredAlert = value; }
    }

    public string Recoater_Homing_DoneAlert
    {
        get { return _Recoater_Homing_DoneAlert; }
        set { _Recoater_Homing_DoneAlert = value; }
    }

    public string RecoaterRight_Homing_DoneAlert
    {
        get { return _RecoaterRight_Homing_DoneAlert; }
        set { _RecoaterRight_Homing_DoneAlert = value; }
    }

    public string Z_Homing_DoneAlert
    {
        get { return _Z_Homing_DoneAlert; }
        set { _Z_Homing_DoneAlert = value; }
    }

    public string Z_BottomHomedAlert
    {
        get { return _Z_BottomHomedAlert; }
        set { _Z_BottomHomedAlert = value; }
    }

    public string Disp_HomedAlert
    {
        get { return _Disp_HomedAlert; }
        set { _Disp_HomedAlert = value; }
    }

    public string Reset_DoneAlert
    {
        get { return _Reset_DoneAlert; }
        set { _Reset_DoneAlert = value; }
    }

    public string AxisInErrorAlert
    {
        get { return _AxisInErrorAlert; }
        set { _AxisInErrorAlert = value; }
    }

    public string ZenableErrorAlert
    {
        get { return _ZenableErrorAlert; }
        set { _ZenableErrorAlert = value; }
    }

    public string RecoenableErrorAlert
    {
        get { return _RecoenableErrorAlert; }
        set { _RecoenableErrorAlert = value; }
    }

    public string DispenableErrorAlert
    {
        get { return _DispenableErrorAlert; }
        set { _DispenableErrorAlert = value; }
    }

    public string Disp_BottomHomedAlert
    {
        get { return _Disp_BottomHomedAlert; }
        set { _Disp_BottomHomedAlert = value; }
    }

    public string Error_Ack_DoneAlert
    {
        get { return _Error_Ack_DoneAlert; }
        set { _Error_Ack_DoneAlert = value; }
    }

    public string Error_Reset_DoneAlert
    {
        get { return _Error_Reset_DoneAlert; }
        set { _Error_Reset_DoneAlert = value; }
    }

    public string Z_ReadPositionAlert
    {
        get { return _Z_ReadPositionAlert; }
        set { _Z_ReadPositionAlert = value; }
    }

    public string R_ReadPositionAlert
    {
        get { return _R_ReadPositionAlert; }
        set { _R_ReadPositionAlert = value; }
    }

    public string D_ReadPositionAlert
    {
        get { return _D_ReadPositionAlert; }
        set { _D_ReadPositionAlert = value; }
    }

    public string Z_ReadTorqueAlert
    {
        get { return _Z_ReadTorqueAlert; }
        set { _Z_ReadTorqueAlert = value; }
    }

    public string R_ReadTorqueAlert
    {
        get { return _R_ReadTorqueAlert; }
        set { _R_ReadTorqueAlert = value; }
    }

    public string D_ReadTorqueAlert
    {
        get { return _D_ReadTorqueAlert; }
        set { _D_ReadTorqueAlert = value; }
    }

    public string Z_Motor_TemperatureAlert
    {
        get { return _Z_Motor_TemperatureAlert; }
        set { _Z_Motor_TemperatureAlert = value; }
    }

    public string R_Motor_TemperatureAlert
    {
        get { return _R_Motor_TemperatureAlert; }
        set { _R_Motor_TemperatureAlert = value; }
    }

    public string D_Motor_TemperatureAlert
    {
        get { return _D_Motor_TemperatureAlert; }
        set { _D_Motor_TemperatureAlert = value; }
    }

    public string ZaxisErrIDAlert
    {
        get { return _ZaxisErrIDAlert; }
        set { _ZaxisErrIDAlert = value; }
    }

    public string DispaxisErrIDAlert
    {
        get { return _DispaxisErrIDAlert; }
        set { _DispaxisErrIDAlert = value; }
    }

    public string RecoaxisErrIDAlert
    {
        get { return _RecoaxisErrIDAlert; }
        set { _RecoaxisErrIDAlert = value; }
    }

    public string Z_BB_TriggeredAlert
    {
        get { return _Z_BB_TriggeredAlert; }
        set { _Z_BB_TriggeredAlert = value; }
    }

    public string D_BB_TriggeredAlert
    {
        get { return _D_BB_TriggeredAlert; }
        set { _D_BB_TriggeredAlert = value; }
    }

    public string R_RH_TriggeredAlert
    {
        get { return _R_RH_TriggeredAlert; }
        set { _R_RH_TriggeredAlert = value; }
    }

    public string Z_TB_TriggeredAlert
    {
        get { return _Z_TB_TriggeredAlert; }
        set { _Z_TB_TriggeredAlert = value; }
    }

    public string R_LH_TriggeredAlert
    {
        get { return _R_LH_TriggeredAlert; }
        set { _R_LH_TriggeredAlert = value; }
    }

    public string D_TB_TriggeredAlert
    {
        get { return _D_TB_TriggeredAlert; }
        set { _D_TB_TriggeredAlert = value; }
    }

    public string All_Error_OKAlert
    {
        get { return _All_Error_OkAlert; }
        set { _All_Error_OkAlert = value; }
    }

    public string Z_NcAxisErrorAlert
    {
        get { return _Z_NcAxisErrorAlert; }
        set { _Z_NcAxisErrorAlert = value; }
    }

    public string R_NcAxisErrorAlert
    {
        get { return _R_NcAxisErrorAlert; }
        set { _R_NcAxisErrorAlert = value; }
    }

    public string D_NcAxisErrorAlert
    {
        get { return _D_NcAxisErrorAlert; }
        set { _D_NcAxisErrorAlert = value; }
    }

    public string Z_AxisStatusAlert
    {
        get { return _Z_AxisStatusAlert; }
        set { _Z_AxisStatusAlert = value; }
    }

    public string D_AxisStatusAlert
    {
        get { return _D_AxisStatusAlert; }
        set { _D_AxisStatusAlert = value; }
    }

    public string R_AxisStatusAlert
    {
        get { return _R_AxisStatusAlert; }
        set { _R_AxisStatusAlert = value; }
    }

    public string All_Filtration_Valvs_OKAlert
    {
        get { return _All_Filtration_Valvs_OKAlert; }
        set { _All_Filtration_Valvs_OKAlert = value; }
    }

    public string Filter_1_CloggedAlert
    {
        get { return _Filter_1_CloggedAlert; }
        set { _Filter_1_CloggedAlert = value; }
    }

    public string Filter_2_CloggedAlert
    {
        get { return _Filter_2_CloggedAlert; }
        set { _Filter_2_CloggedAlert = value; }
    }
    public string PowderEmptyAlert
    {
        get { return _PowderEmptyAlert; }
        set { _PowderEmptyAlert = value; }
    }

    public string RFS_Flooding_ONAlert
    {
        get { return _RFS_Flooding_ONAlert; }
        set { _RFS_Flooding_ONAlert = value; }
    }

    public string PC_FloodingHP_ONAlert
    {
        get { return _PC_FloodingHP_ONAlert; }
        set { _PC_FloodingHP_ONAlert = value; }
    }

    public string PC_FloodingLP_ONAlert
    {
        get { return _PC_FloodingLP_ONAlert; }
        set { _PC_FloodingLP_ONAlert = value; }
    }

    public string ScannerAirSupply_ONAlert
    {
        get { return _ScannerAirSupply_ONAlert; }
        set { _ScannerAirSupply_ONAlert = value; }
    }

    public string ScannerCoolingFan_ONAlert
    {
        get { return _ScannerCoolingFan_ONAlert; }
        set { _ScannerCoolingFan_ONAlert = value; }
    }

    public string InflatableSeal_ONAlert
    {
        get { return _InflatableSeal_ONAlert; }
        set { _InflatableSeal_ONAlert = value; }
    }

    public string PC_O2Exhaust_ONAlert
    {
        get { return _PC_O2Exhaust_ONAlert; }
        set { _PC_O2Exhaust_ONAlert = value; }
    }
    public string PC_PressureExhaust_ONAlert
    {
        get { return _PC_PressureExhaust_ONAlert; }
        set { _PC_PressureExhaust_ONAlert = value; }
    }
    public string O2_Below_2Alert
    {
        get { return _O2_Below_2Alert; }
        set { _O2_Below_2Alert = value; }
    }

    public string Z_In_ReadyModeAlert
    {
        get { return _Z_In_ReadyModeAlert; }
        set { _Z_In_ReadyModeAlert = value; }
    }
    public string Disp_In_ReadyModeAlert
    {
        get { return _Disp_In_ReadyModeAlert; }
        set { _Disp_In_ReadyModeAlert = value; }
    }
    public string Reco_In_ReadyModeAlert
    {
        get { return _Reco_In_ReadyModeAlert; }
        set { _Reco_In_ReadyModeAlert = value; }
    }

    public string Pc_DepressurizedAlert
    {
        get { return _Pc_De_PressurizedAlert; }
        set { _Pc_De_PressurizedAlert = value; }
    }

    public string Filter_1_Clogging_Alert_Alert
    {
        get { return _Filter_1_Clogging_Alert_Alert; }
        set { _Filter_1_Clogging_Alert_Alert = value; }
    }

    public string Filter_2_Clogging_Alert_Alert
    {
        get { return _Filter_2_Clogging_Alert_Alert; }
        set { _Filter_2_Clogging_Alert_Alert = value; }
    }

    public string PC_Glove_Door_Closed_Alert
    {
        get { return _PC_Glove_DoorClosed_Alert; }
        set { _PC_Glove_DoorClosed_Alert = value; }
    }

    public string PC_Main_Door_Closed_Alert
    {
        get { return _PC_Main_Door_Closed_Alert; }
        set { _PC_Main_Door_Closed_Alert = value; }
    }

    #endregion

    #region::gHmiControl


    public string layer_execution_ended
    {
        get { return _layer_execution_ended; }
        set { _layer_execution_ended = value; }
    }
    public string layer_execution_started
    {
        get { return _layer_execution_started; }
        set { _layer_execution_started = value; }
    }
    public string ZaxisHomeAlert
    {
        get { return _ZaxisHomeAlert; }
        set { _ZaxisHomeAlert = value; }
    }

    public string Z_JogPosAlert
    {
        get { return _Z_JogPosAlert; }
        set { _Z_JogPosAlert = value; }
    }

    public string Z_JogNegAlert
    {
        get { return _Z_JogNegAlert; }
        set { _Z_JogNegAlert = value; }
    }

    public string Z_PJogbyPosAlert
    {
        get { return _Z_PJogbyPosAlert; }
        set { _Z_PJogbyPosAlert = value; }
    }

    public string Z_NJogbyPosAlert
    {
        get { return _Z_NJogbyPosAlert; }
        set { _Z_NJogbyPosAlert = value; }
    }

    public string StopAxisAlert
    {
        get { return _StopAxisAlert; }
        set { _StopAxisAlert = value; }
    }

    public string Z_HaltAlert
    {
        get { return _Z_HaltAlert; }
        set { _Z_HaltAlert = value; }
    }

    public string Z_StopAlert
    {
        get { return _Z_StopAlert; }
        set { _Z_StopAlert = value; }
    }

    public string DispHomeAlert
    {
        get { return _DispHomeAlert; }
        set { _DispHomeAlert = value; }
    }

    public string DispJogPosAlert
    {
        get { return _DispJogPosAlert; }
        set { _DispJogPosAlert = value; }
    }

    public string DispJogNegAlert
    {
        get { return _DispJogNegAlert; }
        set { _DispJogNegAlert = value; }
    }

    public string DispPJog_by_PosAlert
    {
        get { return _DispPJog_by_PosAlert; }
        set { _DispPJog_by_PosAlert = value; }
    }

    public string DispNJog_by_PosAlert
    {
        get { return _DispNJog_by_PosAlert; }
        set { _DispNJog_by_PosAlert = value; }
    }

    public string StopAxisDispAlert
    {
        get { return _StopAxisDispAlert; }
        set { _StopAxisDispAlert = value; }
    }

    public string DispHaltAlert
    {
        get { return _DispHaltAlert; }
        set { _DispHaltAlert = value; }
    }

    public string DispStopAlert
    {
        get { return _DispStopAlert; }
        set { _DispStopAlert = value; }
    }

    public string RecoLeftHomeAlert
    {
        get { return _RecoLeftHomeAlert; }
        set { _RecoLeftHomeAlert = value; }
    }

    public string RecoRightHomeAlert
    {
        get { return _RecoRightHomeAlert; }
        set { _RecoRightHomeAlert = value; }
    }

    public string RecoJogPosAlert
    {
        get { return _RecoJogPosAlert; }
        set { _RecoJogPosAlert = value; }
    }

    public string RecoJogNegAlert
    {
        get { return _RecoJogNegAlert; }
        set { _RecoJogNegAlert = value; }
    }

    public string RecoPJog_by_PosAlert
    {
        get { return _RecoPJog_by_PosAlert; }
        set { _RecoPJog_by_PosAlert = value; }
    }

    public string RecoNJog_by_PosAlert
    {
        get { return _RecoNJog_by_PosAlert; }
        set { _RecoNJog_by_PosAlert = value; }
    }

    public string StopAxisRecoAlert
    {
        get { return _StopAxisRecoAlert; }
        set { _StopAxisRecoAlert = value; }
    }

    public string RecoHaltAlert
    {
        get { return _RecoHaltAlert; }
        set { _RecoHaltAlert = value; }
    }

    public string PCIlluminationAlert
    {
        get { return _PCIlluminationAlert; }
        set { _PCIlluminationAlert = value; }
    }

    public string PC_CoolingFanAlert
    {
        get { return _PC_CoolingFanAlert; }
        set { _PC_CoolingFanAlert = value; }
    }

    public string ControlVoltageOnAlert
    {
        get { return _ControlVoltageOnAlert; }
        set { _ControlVoltageOnAlert = value; }
    }

    public string HeaterOnAlert
    {
        get { return _HeaterOnAlert; }
        set { _HeaterOnAlert = value; }
    }

    public string AxisReleaseAlert
    {
        get { return _AxisReleaseAlert; }
        set { _AxisReleaseAlert = value; }
    }

    public string ServAxisReleaseAlert
    {
        get { return _ServAxisReleaseAlert; }
        set { _ServAxisReleaseAlert = value; }
    }

    public string ArgonBottleOnAlert
    {
        get { return _ArgonBottleOnAlert; }
        set { _ArgonBottleOnAlert = value; }
    }

    public string InertGasFloodAlert
    {
        get { return _InertGasFloodAlert; }
        set { _InertGasFloodAlert = value; }
    }

    public string SievingUnit_InertGasFloodAlert
    {
        get { return _SievingUnit_InertGasFloodAlert; }
        set { _SievingUnit_InertGasFloodAlert = value; }
    }

    public string Platform_LevelingAlert
    {
        get { return _Platform_LevelingAlert; }
        set { _Platform_LevelingAlert = value; }
    }

    public string RFS_FloodingAlert
    {
        get { return _RFS_FloodingAlert; }
        set { _RFS_FloodingAlert = value; }
    }

    public string All_Flooding_OnAlert
    {
        get { return _All_Flooding_OnAlert; }
        set { _All_Flooding_OnAlert = value; }
    }

    public string ServAll_Flooding_OFFAlert
    {
        get { return _ServAll_Flooding_OFFAlert; }
        set { _ServAll_Flooding_OFFAlert = value; }
    }

    public string AckAxisErrorAlert
    {
        get { return _AckAxisErrorAlert; }
        set { _AckAxisErrorAlert = value; }
    }

    public string Loop_Conditions_OkAlert
    {
        get { return _Loop_Conditions_OkAlert; }
        set { _Loop_Conditions_OkAlert = value; }
    }
    public string DoorLockAlert
    {
        get { return _DoorLockAlert; }
        set { _DoorLockAlert = value; }
    }

    public string StartPrintAlert
    {
        get { return _StartPrintAlert; }
        set { _StartPrintAlert = value; }
    }

    public string StopPrintAlert
    {
        get { return _StopPrintAlert; }
        set { _StopPrintAlert = value; }
    }

    public string Reset_AllAlert
    {
        get { return _Reset_AllAlert; }
        set { _Reset_AllAlert = value; }
    }

    public string Pause_PrintAlert
    {
        get { return _Pause_PrintAlert; }
        set { _Pause_PrintAlert = value; }
    }

    public string Resume_PrintAlert
    {
        get { return _Resume_PrintAlert; }
        set { _Resume_PrintAlert = value; }
    }

    public string Hard_StopAlert
    {
        get { return _Hard_StopAlert; }
        set { _Hard_StopAlert = value; }
    }

    public string CancelStartAlert
    {
        get { return _CancelStartAlert; }
        set { _CancelStartAlert = value; }
    }

    public string Z_BB_To_BHAlert
    {
        get { return _Z_BB_To_BHAlert; }
        set { _Z_BB_To_BHAlert = value; }
    }

    public string Z_TB_To_THAlert
    {
        get { return _Z_TB_To_THAlert; }
        set { _Z_TB_To_THAlert = value; }
    }

    public string Bypass_OxySafetyAlert
    {
        get { return _Bypass_OxySafetyAlert; }
        set { _Bypass_OxySafetyAlert = value; }
    }

    public string Drive_ResetAlert
    {
        get { return _Drive_ResetAlert; }
        set { _Drive_ResetAlert = value; }
    }

    public string ManualLaserOnAlert
    {
        get { return _ManualLaserOnAlert; }
        set { _ManualLaserOnAlert = value; }
    }

    public string BlowerOnAlert
    {
        get { return _BlowerOnAlert; }
        set { _BlowerOnAlert = value; }
    }

    public string HomeAllAlert
    {
        get { return _HomeAllAlert; }
        set { _HomeAllAlert = value; }
    }

    public string GloveDoorLockAlert
    {
        get { return _GloveDoorLockAlert; }
        set { _GloveDoorLockAlert = value; }
    }

    public string R_RB_To_RHAlert
    {
        get { return _R_RB_To_RHAlert; }
        set { _R_RB_To_RHAlert = value; }
    }

    public string R_LB_To_LHAlert
    {
        get { return _R_LB_To_LHAlert; }
        set { _R_LB_To_LHAlert = value; }
    }

    public string D_BB_To_BHAlert
    {
        get { return _D_BB_To_BHAlert; }
        set { _D_BB_To_BHAlert = value; }
    }

    public string D_TB_To_THAlert
    {
        get { return _D_TB_To_THAlert; }
        set { _D_TB_To_THAlert = value; }
    }

    public string PCflooding_At_HPAlert
    {
        get { return _PCflooding_At_HPAlert; }
        set { _PCflooding_At_HPAlert = value; }
    }

    public string PCflooding_At_LPAlert
    {
        get { return _PCflooding_At_LPAlert; }
        set { _PCflooding_At_LPAlert = value; }
    }

    public string ScannerAirSupplayAlert
    {
        get { return _ScannerAirSupplayAlert; }
        set { _ScannerAirSupplayAlert = value; }
    }

    public string PC_O2_exhaustONAlert
    {
        get { return _PC_O2_exhaustONAlert; }
        set { _PC_O2_exhaustONAlert = value; }
    }

    public string PC_Pressure_exhaustONAlert
    {
        get { return _PC_Pressure_exhaustONAlert; }
        set { _PC_Pressure_exhaustONAlert = value; }
    }

    public string InflatableSealAirONAlert
    {
        get { return _InflatableSealAirONAlert; }
        set { _InflatableSealAirONAlert = value; }
    }

    public string JobPreparationAlert
    {
        get { return _JobPreparationAlert; }
        set { _JobPreparationAlert = value; }
    }

    public string OxLt2Alert
    {
        get { return _OxLt2Alert; }
        set { _OxLt2Alert = value; }
    }

    public string OxLt5Alert
    {
        get { return _OxLt5Alert; }
        set { _OxLt5Alert = value; }
    }

    public string OxLt17Alert
    {
        get { return _OxLt17Alert; }
        set { _OxLt17Alert = value; }
    }

    public string OxLt19Alert
    {
        get { return _OxLt19Alert; }
        set { _OxLt19Alert = value; }
    }

    public string Heater_ON_AfterBuildAlert
    {
        get { return _Heater_ON_AfterBuildAlert; }
        set { _Heater_ON_AfterBuildAlert = value; }
    }

    public string Blower_ON_AfterBuildAlert
    {
        get { return _Blower_ON_AfterBuildAlert; }
        set { _Blower_ON_AfterBuildAlert = value; }
    }
    
            public string Flooding_ON_AfterBuildAlert
    {
        get { return _Flooding_ON_AfterBuildAlert; }
        set { _Flooding_ON_AfterBuildAlert = value; }
    }

    public string Auto_Blower_ControlAlert
    {
        get { return _Auto_Blower_ControlAlert; }
        set { _Auto_Blower_ControlAlert = value; }
    }

    public string ADS_Build_TopLimAlert
    {
        get { return _ADS_Build_TopLimAlert; }
        set { _ADS_Build_TopLimAlert = value; }
    }

    public string ADS_Build_BottomLimAlert
    {
        get { return _ADS_Build_BottomLimAlert; }
        set { _ADS_Build_BottomLimAlert = value; }
    }

    public string ADS_Dispenser_TopLimAlert
    {
        get { return _ADS_Dispenser_TopLimAlert; }
        set { _ADS_Dispenser_TopLimAlert = value; }
    }

    public string ADS_Dispenser_BottomLimAlert
    {
        get { return _ADS_Dispenser_BottomLimAlert; }
        set { _ADS_Dispenser_BottomLimAlert = value; }
    }

    public string ADS_Recoater_LeftLimAlert
    {
        get { return _ADS_Recoater_LeftLimAlert; }
        set { _ADS_Recoater_LeftLimAlert = value; }
    }

    public string ADS_Recoater_RightLimAlert
    {
        get { return _ADS_Recoater_RightLimAlert; }
        set { _ADS_Recoater_RightLimAlert = value; }
    }

    public string PC_DedepressurizeAlert
    {
        get { return _PC_De_DepressurizeAlert; }
        set { _PC_De_DepressurizeAlert = value; }
    }

    public string PowderCleaningAlert
    {
        get { return _PowderCleaningAlert; }
        set { _PowderCleaningAlert = value; }
    }


    public string SingleFilterAlert
    {
        get { return _SingleFilterAlert; }
        set { _SingleFilterAlert = value; }
    }

    public string DualFilterAlert
    {
        get { return _DualFilterAlert; }
        set { _DualFilterAlert = value; }
    }

    public string N2GasSelectedAlert
    {
        get { return _N2GasSelectedAlert; }
        set { _N2GasSelectedAlert = value; }
    }

    public string ArgonGasSelectedAlert
    {
        get { return _ArgonGasSelectedAlert; }
        set { _ArgonGasSelectedAlert = value; }
    }
    public string ActivateConfigurationAlert
    {
        get { return _ActivateConfigurationAlert; }
        set { _ActivateConfigurationAlert = value; }
    }
    #endregion

    #region::gHmiParam

    public string ZaxVelocityAlert
    {
        get { return _ZaxVelocityAlert; }
        set { _ZaxVelocityAlert = value; }
    }

    public string DispVelocityAlert
    {
        get { return _DispVelocityAlert; }
        set { _DispVelocityAlert = value; }
    }

    public string RecoVelocityAlert
    {
        get { return _RecoVelocityAlert; }
        set { _RecoVelocityAlert = value; }
    }

    public string ZaxJogPosparamAlert
    {
        get { return _ZaxJogPosparamAlert; }
        set { _ZaxJogPosparamAlert = value; }
    }

    public string DispJogPosparamAlert
    {
        get { return _DispJogPosparamAlert; }
        set { _DispJogPosparamAlert = value; }
    }

    public string RecoJogPosparamAlert
    {
        get { return _RecoJogPosparamAlert; }
        set { _RecoJogPosparamAlert = value; }
    }

    public string Heater_TempAlert
    {
        get { return _Heater_TempAlert; }
        set { _Heater_TempAlert = value; }
    }

    public string PCpressureValueAlert
    {
        get { return _PCpressureValueAlert; }
        set { _PCpressureValueAlert = value; }
    }

    public string PCoxyThresholdValueAlert
    {
        get { return _PCoxyThresholdValueAlert; }
        set { _PCoxyThresholdValueAlert = value; }
    }

    public string TimeDelayAlert
    {
        get { return _TimeDelayAlert; }
        set { _TimeDelayAlert = value; }
    }

    public string BlowerSpeedAlert
    {
        get { return _BlowerSpeedAlert; }
        set { _BlowerSpeedAlert = value; }
    }

    public string SetOxygenAlert
    {
        get { return _SetOxygenAlert; }
        set { _SetOxygenAlert = value; }
    }

    public string Z_TorqueLimitAlert
    {
        get { return _Z_TorqueLimitAlert; }
        set { _Z_TorqueLimitAlert = value; }
    }

    public string R_TorqueLimitAlert
    {
        get { return _R_TorqueLimitAlert; }
        set { _R_TorqueLimitAlert = value; }
    }

    public string D_TorqueLimitAlert
    {
        get { return _D_TorqueLimitAlert; }
        set { _D_TorqueLimitAlert = value; }
    }

    public string PC_DoorThresholdValueAlert
    {
        get { return _PC_DoorThresholdValueAlert; }
        set { _PC_DoorThresholdValueAlert = value; }
    }

    public string Ads_Build_TopLimPosAlert
    {
        get { return _Ads_Build_TopLimPosAlert; }
        set { _Ads_Build_TopLimPosAlert = value; }
    }

    public string Ads_Build_BottomLimPosAlert
    {
        get { return _Ads_Build_BottomLimPosAlert; }
        set { _Ads_Build_BottomLimPosAlert = value; }
    }

    public string Ads_Dispenser_TopLimPosAlert
    {
        get { return _Ads_Dispenser_TopLimPosAlert; }
        set { _Ads_Dispenser_TopLimPosAlert = value; }
    }

    public string Ads_Dispenser_BottomLimPosAlert
    {
        get { return _Ads_Dispenser_BottomLimPosAlert; }
        set { _Ads_Dispenser_BottomLimPosAlert = value; }
    }

    public string Ads_Recoater_LeftLimPosAlert
    {
        get { return _Ads_Recoater_LeftLimPosAlert; }
        set { _Ads_Recoater_LeftLimPosAlert = value; }
    }

    public string Ads_Recoater_RightLimPosAlert
    {
        get { return _Ads_Recoater_RightLimPosAlert; }
        set { _Ads_Recoater_RightLimPosAlert = value; }
    }

    public string SetPowderEmptyWarningAlert
    {
        get { return _SetPowderEmptyWarningAlert; }
        set { _SetPowderEmptyWarningAlert = value; }
    }

    public string Z_BL_CompensationAlert
    {
        get { return _Z_BL_CompensationAlert; }
        set { _Z_BL_CompensationAlert = value; }
    }

    public string Disp_BL_CompensationAlert
    {
        get { return _Disp_BL_CompensationAlert; }
        set { _Disp_BL_CompensationAlert = value; }
    }

    public string Reco_BL_CompensationAlert
    {
        get { return _Reco_BL_CompensationAlert; }
        set { _Reco_BL_CompensationAlert = value; }
    }
    public string Filter_Clogging_PressureAlert
    {
        get { return _Filter_Clogging_PressureAlert; }
        set { _Filter_Clogging_PressureAlert = value; }
    }

    public string Filter_Clogged_PressureAlert
    {
        get { return _Filter_Clogged_PressureAlert; }
        set { _Filter_Clogged_PressureAlert = value; }
    }

    public string Safe_DoorOpen_tempAlert
    {
        get { return _Safe_DoorOpen_tempAlert; }
        set { _Safe_DoorOpen_tempAlert = value; }
    }

    public string Safe_DoorOpen_OxyAlert
    {
        get { return _Safe_DoorOpen_OxyAlert; }
        set { _Safe_DoorOpen_OxyAlert = value; }
    }

    public string PC_Temp_ThresholdValueAlert
    {
        get { return _PC_Temp_ThresholdValueAlert; }
        set { _PC_Temp_ThresholdValueAlert = value; }
    }

    public string BlowerONlimitAlert
    {
        get { return _BlowerONlimitAlert; }
        set { _BlowerONlimitAlert = value; }
    }

    public string BlowerOFFlimitAlert
    {
        get { return _BlowerOFFlimitAlert; }
        set { _BlowerOFFlimitAlert = value; }
    }

    public string MaxVelocityAlert
    {
        get { return _MaxVelocityAlert; }
        set { _MaxVelocityAlert = value; }
    }

    public string MinVelocityAlert
    {
        get { return _MinVelocitylert; }
        set { _MinVelocitylert = value; }
    }

    public string RecoMaxVelocityAlert
    {
        get { return _RecoMaxVelocityAlert; }
        set { _RecoMaxVelocityAlert = value; }
    }

    public string RecoSafeVelocityAlert
    {
        get { return _RecoSafeVelocityAlert; }
        set { _RecoSafeVelocityAlert = value; }
    }

    public string Z_axisDevAlert
    {
        get { return _Z_axisDevAlert; }
        set { _Z_axisDevAlert = value; }
    }
    public string D_axisDevAlert
    {
        get { return _D_axisDevAlert; }
        set { _D_axisDevAlert = value; }
    }
    public string R_axisDevAlert
    {
        get { return _R_axisDevAlert; }
        set { _R_axisDevAlert = value; }
    }

    #endregion

    #region::LoopParameters

    public string PowderDosageAlert
    {
        get { return _PowderDosageAlert; }
        set { _PowderDosageAlert = value; }
    }

    public string LayerStartAlert
    {
        get { return _LayerStartAlert; }
        set { _LayerStartAlert = value; }
    }

    public string Leveling_DoneAlert
    {
        get { return _Leveling_DoneAlert; }
        set { _Leveling_DoneAlert = value; }
    }

    public string Layer_ThicknessAlert
    {
        get { return _Layer_ThicknessAlert; }
        set { _Layer_ThicknessAlert = value; }
    }

    public string Z_VelocityAlert
    {
        get { return _Z_VelocityAlert; }
        set { _Z_VelocityAlert = value; }
    }

    public string D_VelocityAlert
    {
        get { return _D_VelocityAlert; }
        set { _D_VelocityAlert = value; }
    }

    public string R_VelocityAlert
    {
        get { return _R_VelocityAlert; }
        set { _R_VelocityAlert = value; }
    }

    public string RR_VelocityAlert
    {
        get { return _RR_VelocityAlert; }
        set { _RR_VelocityAlert = value; }
    }

    public string Reco_LevelingVelAlert
    {
        get { return _Reco_LevelingVelAlert; }
        set { _Reco_LevelingVelAlert = value; }
    }

    public string Process_AbortedAlert
    {
        get { return _Process_AbortedAlert; }
        set { _Process_AbortedAlert = value; }
    }

    public string Process_PausedAlert
    {
        get { return _Process_PausedAlert; }
        set { _Process_PausedAlert = value; }
    }

    public string Reset_DoneLoopAlert
    {
        get { return _Reset_DoneLoopAlert; }
        set { _Reset_DoneLoopAlert = value; }
    }

    public string CountDownValueAlert
    {
        get { return _CountDownValueAlert; }
        set { _CountDownValueAlert = value; }
    }

    public string TimeUpAlert
    {
        get { return _TimeUpAlert; }
        set { _TimeUpAlert = value; }
    }

    public string LogDataAlert
    {
        get { return _LogDataAlert; }
        set { _LogDataAlert = value; }
    }

    public string LayerEndAlert
    {
        get { return _LayerEndAlert; }
        set { _LayerEndAlert = value; }
    }

    public string R_LoopDistanceAlert
    {
        get { return _R_LoopDistanceAlert; }
        set { _R_LoopDistanceAlert = value; }
    }

    public string Print_StoppedAlert
    {
        get { return _Print_StoppedAlert; }
        set { _Print_StoppedAlert = value; }
    }

    public string Z_bufferDistanceAlert
    {
        get { return _Z_bufferDistanceAlert; }
        set { _Z_bufferDistanceAlert = value; }
    }

    public string D_bufferDistanceAlert
    {
        get { return _D_bufferDistanceAlert; }
        set { _D_bufferDistanceAlert = value; }
    }

    public string Selected_PowderAlert
    {
        get { return _Selected_PowderAlert; }
        set { _Selected_PowderAlert = value; }
    }
    public string HMI_ClosedAlert
    {
        get { return _HMI_ClosedAlert; }
        set { _HMI_ClosedAlert = value; }
    }
    #endregion

    #region::IO_Feedback

    public string DCsupply_OKAlert
    {
        get { return _DCsupply_OKAlert; }
        set { _DCsupply_OKAlert = value; }
    }

    public string Dc_48vSupply_OKAlert
    {
        get { return _Dc_48vSupply_OKAlert; }
        set { _Dc_48vSupply_OKAlert = value; }
    }

    public string ScannerSupply_OKAlert
    {
        get { return _ScannerSupply_OKAlert; }
        set { _ScannerSupply_OKAlert = value; }
    }

    public string AxesFuseSupply_OKAlert
    {
        get { return _AxesFuseSupply_OKAlert; }
        set { _AxesFuseSupply_OKAlert = value; }
    }


    public string AxesMainSupply_OKAlert
    {
        get { return _AxesMainSupply_OKAlert; }
        set { _AxesMainSupply_OKAlert = value; }
    }

    public string SievingUnitSupply_OKAlert
    {
        get { return _SievingUnitSupply_OKAlert; }
        set { _SievingUnitSupply_OKAlert = value; }
    }

    ////public string GloveDoorStatusAlert
    ////{
    ////    get { return _GloveDoorStatusAlert; }
    ////    set { _GloveDoorStatusAlert = value; }
    ////}

    ////public string GloveDoorlatchedAlert
    ////{
    ////    get { return _GloveDoorlatchedAlert; }
    ////    set { _GloveDoorlatchedAlert = value; }
    ////}
    ///
    public string ControlVoltageOnStatusAlert
    {
        get { return _ControlVoltageOnStatusAlert; }
        set { _ControlVoltageOnStatusAlert = value; }
    }


    public string R_LeftLSAlert
    {
        get { return _R_LeftLSAlert; }
        set { _R_LeftLSAlert = value; }
    }

    public string R_RightLSAlert
    {
        get { return _R_RightLSAlert; }
        set { _R_RightLSAlert = value; }
    }

    public string R_LeftBackUpLSAlert
    {
        get { return _R_LeftBackUpLSAlert; }
        set { _R_LeftBackUpLSAlert = value; }
    }

    public string R_RightBackUpLSAlert
    {
        get { return _R_RightBackUpLSAlert; }
        set { _R_RightBackUpLSAlert = value; }
    }

    public string Disp_TopLSAlert
    {
        get { return _Disp_TopLSAlert; }
        set { _Disp_TopLSAlert = value; }
    }

    public string Disp_BottomLSAlert
    {
        get { return _Disp_BottomLSAlert; }
        set { _Disp_BottomLSAlert = value; }
    }

    public string Disp_BottomBackupLSAlert
    {
        get { return _Disp_BottomBackupLSAlert; }
        set { _Disp_BottomBackupLSAlert = value; }
    }

    public string Disp_TopBackupLSAlert
    {
        get { return _Disp_TopBackupLSAlert; }
        set { _Disp_TopBackupLSAlert = value; }
    }

    public string Z_TopLSAlert
    {
        get { return _Z_TopLSAlert; }
        set { _Z_TopLSAlert = value; }
    }

    public string Z_BottomLSAlert
    {
        get { return _Z_BottomLSAlert; }
        set { _Z_BottomLSAlert = value; }
    }

    public string Z_BottomBackupLSAlert
    {
        get { return _Z_BottomBackupLSAlert; }
        set { _Z_BottomBackupLSAlert = value; }
    }

    public string Z_TopBackupLSAlert
    {
        get { return _Z_TopBackupLSAlert; }
        set { _Z_TopBackupLSAlert = value; }
    }

    public string Filter2OutletClosedAlert
    {
        get { return _Filter2OutletClosedAlert; }
        set { _Filter2OutletClosedAlert = value; }
    }

    public string GloveDoorOpen_M_feedbackAlert
    {
        get { return _GloveDoorOpen_M_feedbackAlert; }
        set { _GloveDoorOpen_M_feedbackAlert = value; }
    }

    public string GloveDoorClosedAlert
    {
        get { return _GloveDoorClosedAlert; }
        set { _GloveDoorClosedAlert = value; }
    }

    public string ScannerCompressedAirAlert
    {
        get { return _ScannerCompressedAirAlert; }
        set { _ScannerCompressedAirAlert = value; }
    }

    public string EP_coolingFanAlert
    {
        get { return _EP_coolingFanAlert; }
        set { _EP_coolingFanAlert = value; }
    }

    public string PC_Monitor_PS_FuseAlert
    {
        get { return _PC_Monitor_PS_FuseAlert; }
        set { _PC_Monitor_PS_FuseAlert = value; }
    }

    public string PneumaticValves_PS_FuseAlert
    {
        get { return _PneumaticValves_PS_FuseAlert; }
        set { _PneumaticValves_PS_FuseAlert = value; }
    }

    public string LaserPSReadyAlert
    {
        get { return _LaserPSReadyAlert; }
        set { _LaserPSReadyAlert = value; }
    }

    public string LaserIsInErrorAlert
    {
        get { return _LaserIsInErrorAlert; }
        set { _LaserIsInErrorAlert = value; }
    }

    public string Filter_1_InletClosedAlert
    {
        get { return _Filter_1_InletClosedAlert; }
        set { _Filter_1_InletClosedAlert = value; }
    }

    public string Filter_1_OutletClosedAlert
    {
        get { return _Filter_1_OutletClosedAlert; }
        set { _Filter_1_OutletClosedAlert = value; }
    }

    public string Filter_2_InletClosedAlert
    {
        get { return _Filter_2_InletClosedAlert; }
        set { _Filter_2_InletClosedAlert = value; }
    }

    public string Filter_2_OutletClosedAlert
    {
        get { return _Filter_2_OutletClosedAlert; }
        set { _Filter_2_OutletClosedAlert = value; }
    }

    public string Filter1SelectedAlert
    {
        get { return _Filter1SelectedAlert; }
        set { _Filter1SelectedAlert = value; }
    }

    public string Filter2SelectedAlert
    {
        get { return _Filter2SelectedAlert; }
        set { _Filter2SelectedAlert = value; }
    }

    public string CollectorTank_1_PlacedAlert
    {
        get { return _CollectorTank_1_PlacedAlert; }
        set { _CollectorTank_1_PlacedAlert = value; }
    }

    public string CollectorTank_2_PlacedAlert
    {
        get { return _CollectorTank_2_PlacedAlert; }
        set { _CollectorTank_2_PlacedAlert = value; }
    }

    public string PowerSupply_15VDC_1_ONAlert
    {
        get { return _PowerSupply_15VDC_1_ONAlert; }
        set { _PowerSupply_15VDC_1_ONAlert = value; }
    }

    public string PowerSupply_15VDC_2_ONAlert
    {
        get { return _PowerSupply_15VDC_2_ONAlert; }
        set { _PowerSupply_15VDC_2_ONAlert = value; }
    }

    public string Filter_1_PlacedAlert
    {
        get { return _Filter_1_PlacedAlert; }
        set { _Filter_1_PlacedAlert = value; }
    }

    public string Filter_2_PlacedAlert
    {
        get { return _Filter_2_PlacedAlert; }
        set { _Filter_2_PlacedAlert = value; }
    }

    public string CollectorTankfullAlert
    {
        get { return _CollectorTankfullAlert; }
        set { _CollectorTankfullAlert = value; }
    }

    public string AirOutletFixedAlert
    {
        get { return _AirOutletFixedAlert; }
        set { _AirOutletFixedAlert = value; }
    }

    public string FiltrationSupply_OKAlert
    {
        get { return _FiltrationSupply_OKAlert; }
        set { _FiltrationSupply_OKAlert = value; }
    }

    public string LaserSupply_OKAlert
    {
        get { return _LaserSupply_OKAlert; }
        set { _LaserSupply_OKAlert = value; }
    }

    public string LaserIs_ReadyAlert
    {
        get { return _LaserIs_ReadyAlert; }
        set { _LaserIs_ReadyAlert = value; }
    }

    public string LaserEmissionONAlert
    {
        get { return _LaserEmissionONAlert; }
        set { _LaserEmissionONAlert = value; }
    }

    public string LaserIsInError
    {
        get { return _LaserIsInErrorAlert; }
        set { _LaserIsInErrorAlert = value; }
    }

    public string PC_Monito_Scanner_PS_FuseAlert
    {
        get { return _PC_Monito_Scanner_PS_FuseAlert; }
        set { _PC_Monito_Scanner_PS_FuseAlert = value; }
    }

    public string PnematicValves_PS_FuseAlert
    {
        get { return _PnematicValves_PS_FuseAlert; }
        set { _PnematicValves_PS_FuseAlert = value; }
    }

    public string Sensors_PS_FuseAlert
    {
        get { return _Sensors_PS_FuseAlert; }
        set { _Sensors_PS_FuseAlert = value; }
    }

    public string ChillerSupply_OKAlert
    {
        get { return _ChillerSupply_OKAlert; }
        set { _ChillerSupply_OKAlert = value; }
    }

    public string E_stop_Ch1_SIGAlert
    {
        get { return _E_stop_Ch1_SIGAlert; }
        set { _E_stop_Ch1_SIGAlert = value; }
    }

    public string E_stop_Ch2_SIGAlert
    {
        get { return _E_stop_Ch2_SIGAlert; }
        set { _E_stop_Ch2_SIGAlert = value; }
    }

    public string Control_Voltage_OFFAlert
    {
        get { return _Control_Voltage_OFFAlert; }
        set { _Control_Voltage_OFFAlert = value; }
    }

    public string E_DoorLock_Ch1Alert
    {
        get { return _E_DoorLock_Ch1Alert; }
        set { _E_DoorLock_Ch1Alert = value; }
    }

    public string E_DoorLock_Ch2Alert
    {
        get { return _E_DoorLock_Ch2Alert; }
        set { _E_DoorLock_Ch2Alert = value; }
    }

    public string Door_RFID_Ch1Alert
    {
        get { return _Door_RFID_Ch1Alert; }
        set { _Door_RFID_Ch1Alert = value; }
    }

    public string Door_RFID_Ch2Alert
    {
        get { return _Door_RFID_Ch2Alert; }
        set { _Door_RFID_Ch2Alert = value; }
    }

    public string Laser_RFID_Ch1Alert
    {
        get { return _Laser_RFID_Ch1Alert; }
        set { _Laser_RFID_Ch1Alert = value; }
    }

    public string Laser_RFID_Ch2Alert
    {
        get { return _Laser_RFID_Ch2Alert; }
        set { _Laser_RFID_Ch2Alert = value; }
    }

    public string EDM_Control_Voltage_Out_OKAlert
    {
        get { return _EDM_Control_Voltage_Out_OKAlert; }
        set { _EDM_Control_Voltage_Out_OKAlert = value; }
    }

    public string EDM_DoorLock_Out_OK_StatusAlert
    {
        get { return _EDM_DoorLock_Out_OK_StatusAlert; }
        set { _EDM_DoorLock_Out_OK_StatusAlert = value; }
    }

    public string EDM_Oxygen_Out_OK_StatusAlert
    {
        get { return _EDM_Oxygen_Out_OK_StatusAlert; }
        set { _EDM_Oxygen_Out_OK_StatusAlert = value; }
    }

    public string EDM_Laser_Out_OK_StatusAlert
    {
        get { return _EDM_Laser_Out_OK_StatusAlert; }
        set { _EDM_Laser_Out_OK_StatusAlert = value; }
    }

    public string EDM_Heater_Out_OK_StatusAlert
    {
        get { return _EDM_Heater_Out_OK_StatusAlert; }
        set { _EDM_Heater_Out_OK_StatusAlert = value; }
    }

    public string PLC_SIG_to_PC_LightAlert
    {
        get { return _PLC_SIG_to_PC_LightAlert; }
        set { _PLC_SIG_to_PC_LightAlert = value; }
    }

    public string PLC_SIG_to_PLC_ReadyAlert
    {
        get { return _PLC_SIG_to_PLC_ReadyAlert; }
        set { _PLC_SIG_to_PLC_ReadyAlert = value; }
    }

    public string PLC_SIG_to_HeaterONAlert
    {
        get { return _PLC_SIG_to_HeaterONAlert; }
        set { _PLC_SIG_to_HeaterONAlert = value; }
    }

    public string PLC_SIG_to_PC_DoorCloseAlert
    {
        get { return _PLC_SIG_to_PC_DoorCloseAlert; }
        set { _PLC_SIG_to_PC_DoorCloseAlert = value; }
    }

    public string PLC_SIG_to_GloveDoorOpenAlert
    {
        get { return _PLC_SIG_to_GloveDoorOpenAlert; }
        set { _PLC_SIG_to_GloveDoorOpenAlert = value; }
    }

    public string PLC_SIG_to_JobStartAlert
    {
        get { return _PLC_SIG_to_JobStartAlert; }
        set { _PLC_SIG_to_JobStartAlert = value; }
    }

    public string PLC_SIG_to_Safe_BlowerONAlert
    {
        get { return _PLC_SIG_to_Safe_BlowerONAlert; }
        set { _PLC_SIG_to_Safe_BlowerONAlert = value; }
    }

    public string PLC_SIG_to_ServiceAccessSwitchONAlert
    {
        get { return _PLC_SIG_to_ServiceAccessSwitchONAlert; }
        set { _PLC_SIG_to_ServiceAccessSwitchONAlert = value; }
    }

    public string PLC_SIG_to_HighFloodingValveONAlert
    {
        get { return _PLC_SIG_to_HighFloodingValveONAlert; }
        set { _PLC_SIG_to_HighFloodingValveONAlert = value; }
    }

    public string PLC_SIG_to_RFS_ValveONAlert
    {
        get { return _PLC_SIG_to_RFS_ValveONAlert; }
        set { _PLC_SIG_to_RFS_ValveONAlert = value; }
    }

    public string PLC_SIG_to_LowFloodingValveONAlert
    {
        get { return _PLC_SIG_to_LowFloodingValveONAlert; }
        set { _PLC_SIG_to_LowFloodingValveONAlert = value; }
    }

    public string PLC_SIG_to_PCo2ExhaustONAlert
    {
        get { return _PLC_SIG_to_PCo2ExhaustONAlert; }
        set { _PLC_SIG_to_PCo2ExhaustONAlert = value; }
    }

    public string PLC_SIG_to_PC_PressureExhaustONAlert
    {
        get { return _PLC_SIG_to_PC_PressureExhaustONAlert; }
        set { _PLC_SIG_to_PC_PressureExhaustONAlert = value; }
    }

    public string PLC_SIG_to_ScannerComAirONAlert
    {
        get { return _PLC_SIG_to_ScannerComAirONAlert; }
        set { _PLC_SIG_to_ScannerComAirONAlert = value; }
    }

    public string PLC_SIG_to_N2_External_SupplyONAlert
    {
        get { return _PLC_SIG_to_N2_External_SupplyONsAlert; }
        set { _PLC_SIG_to_N2_External_SupplyONsAlert = value; }
    }

    public string PLC_SIG_to_GreenLED_ONAlert
    {
        get { return _PLC_SIG_to_GreenLED_ONAlert; }
        set { _PLC_SIG_to_GreenLED_ONAlert = value; }
    }

    public string PLC_SIG_to_YellowLED_ONAlert
    {
        get { return _PLC_SIG_to_YellowLED_ONAlert; }
        set { _PLC_SIG_to_YellowLED_ONAlert = value; }
    }

    public string PLC_SIG_to_RedLED_ONAlert
    {
        get { return _PLC_SIG_to_RedLED_ONAlert; }
        set { _PLC_SIG_to_RedLED_ONAlert = value; }
    }

    public string PLC_SIG_to_Buzzer_ONAlert
    {
        get { return _PLC_SIG_to_Buzzer_ONAlert; }
        set { _PLC_SIG_to_Buzzer_ONAlert = value; }
    }

    public string PLC_SIG_to_Single_Filter_SelectedAlert
    {
        get { return _PLC_SIG_to_Single_Filter_SelectedAlert; }
        set { _PLC_SIG_to_Single_Filter_SelectedAlert = value; }
    }

    public string PLC_SIG_to_Dual_Filter_SelectedAlert
    {
        get { return _PLC_SIG_to_Dual_Filter_SelectedAlert; }
        set { _PLC_SIG_to_Dual_Filter_SelectedAlert = value; }
    }

    public string PLC_SIG_to_Filter_1_Inlet_OpenAlert
    {
        get { return _PLC_SIG_to_Filter_1_Inlet_OpenAlert; }
        set { _PLC_SIG_to_Filter_1_Inlet_OpenAlert = value; }
    }

    public string PLC_SIG_to_Filter_1_Outlet_OpenAlert
    {
        get { return _PLC_SIG_to_Filter_1_Outlet_OpenAlert; }
        set { _PLC_SIG_to_Filter_1_Outlet_OpenAlert = value; }
    }

    public string PLC_SIG_to_Filter_2_Inlet_OpenAlert
    {
        get { return _PLC_SIG_to_Filter_2_Inlet_OpenAlert; }
        set { _PLC_SIG_to_Filter_2_Inlet_OpenAlert = value; }
    }

    public string PLC_SIG_to_Filter_2_Outlet_OpenAlert
    {
        get { return _PLC_SIG_to_Filter_2_Outlet_OpenAlert; }
        set { _PLC_SIG_to_Filter_2_Outlet_OpenAlert = value; }
    }

    public string PLC_SIG_to_Single_Filter_SelectAlert
    {
        get { return _PLC_SIG_to_Single_Filter_SelectAlert; }
        set { _PLC_SIG_to_Single_Filter_SelectAlert = value; }
    }

    public string PLC_SIG_to_Control_Voltage_Out_OKAlert
    {
        get { return _PLC_SIG_to_Control_Voltage_Out_OKAlert; }
        set { _PLC_SIG_to_Control_Voltage_Out_OKAlert = value; }
    }

    public string PLC_SIG_to_DoorLock_Out_OKAlert
    {
        get { return _PLC_SIG_to_DoorLock_Out_OKAlert; }
        set { _PLC_SIG_to_DoorLock_Out_OKAlert = value; }
    }

    public string PLC_SIG_to_Heater_Out_OKAlert
    {
        get { return _PLC_SIG_to_Heater_Out_OKAlert; }
        set { _PLC_SIG_to_Heater_Out_OKAlert = value; }
    }

    public string PLC_SIG_to_Laser_Out_OKAlert
    {
        get { return _PLC_SIG_to_Laser_Out_OKAlert; }
        set { _PLC_SIG_to_Laser_Out_OKAlert = value; }
    }

    public string PLC_SIG_to_Oxygen_Out_OKAlert
    {
        get { return _PLC_SIG_to_Oxygen_Out_OKAlert; }
        set { _PLC_SIG_to_Oxygen_Out_OKAlert = value; }
    }

    public string PLC_SIG_to_InrtGas_SelectAlert
    {
        get { return _PLC_SIG_to_InrtGas_SelectAlert; }
        set { _PLC_SIG_to_InrtGas_SelectAlert = value; }
    }

    public string Filter_1_InletOpenAlert
    {
        get { return _Filter_1_InletOpenAlert; }
        set { _Filter_1_InletOpenAlert = value; }
    }

    public string Filter_1_OutletOpenAlert
    {
        get { return _Filter_1_OutletOpenAlert; }
        set { _Filter_1_OutletOpenAlert = value; }
    }

    public string Filter_2_InletOpenAlert
    {
        get { return _Filter_2_InletOpenAlert; }
        set { _Filter_2_InletOpenAlert = value; }
    }

    public string Filter_2_OutletOpenAlert
    {
        get { return _Filter_2_OutletOpenAlert; }
        set { _Filter_2_OutletOpenAlert = value; }
    }

    public string EP_DoorClosedAlert
    {
        get { return _EP_DoorClosedAlert; }
        set { _EP_DoorClosedAlert = value; }
    }
    public string SafetyIsIN_RunAlert
    {
        get { return _safetyIsIN_RunAlert; }
        set { _safetyIsIN_RunAlert = value; }
    }
    public string gDi_ScannerSupply_OkAlert
    {
        get { return _gDi_ScannerSupply_OkAlert; }
        set { _gDi_ScannerSupply_OkAlert = value; ; }
    }

    public string gDi_ControlVoltageIsOnAlert
    {
        get { return _gDi_ControlVoltageIsOnAlert; }
        set { _gDi_ControlVoltageIsOnAlert = value; ; }
    }

    public string gDi_48vSupply_OKAlert
    {
        get { return _gDi_48vSupply_OKAlert; }
        set { _gDi_48vSupply_OKAlert = value; ; }
    }

    public string gDi_Machine_RebootAlert
    {
        get { return _gDi_Machine_RebootAlert; }
        set { _gDi_Machine_RebootAlert = value; ; }
    }

    public string gDi_R_LeftLSAlert
    {
        get { return _gDi_R_LeftLSAlert; }
        set { _gDi_R_LeftLSAlert = value; ; }
    }

    public string gDi_R_RightLSAlert
    {
        get { return _gDi_R_RightLSAlert; }
        set { _gDi_R_RightLSAlert = value; ; }
    }

    public string gDi_R_LeftBackUpAlert
    {
        get { return _gDi_R_LeftBackUpAlert; }
        set { _gDi_R_LeftBackUpAlert = value; ; }
    }

    public string gDi_R_RightBackUpAlert
    {
        get { return _gDi_R_RightBackUpAlert; }
        set { _gDi_R_RightBackUpAlert = value; ; }
    }

    public string gDi_Disp_TopLSAlert
    {
        get { return _gDi_Disp_TopLSAlert; }
        set { _gDi_Disp_TopLSAlert = value; ; }
    }

    public string gDi_Disp_BottomLSAlert
    {
        get { return _gDi_Disp_BottomLSAlert; }
        set { _gDi_Disp_BottomLSAlert = value; ; }
    }

    public string gDi_Disp_BottomBackupLSAlert
    {
        get { return _gDi_Disp_BottomBackupLSAlert; }
        set { _gDi_Disp_BottomBackupLSAlert = value; ; }
    }

    public string gDi_Disp_TopBackupLSAlert
    {
        get { return _gDi_Disp_TopBackupLSAlert; }
        set { _gDi_Disp_TopBackupLSAlert = value; ; }
    }

    public string gDi_Z_TopLSAlert
    {
        get { return _gDi_Z_TopLSAlert; }
        set { _gDi_Z_TopLSAlert = value; ; }
    }

    public string gDi_Z_BottomLSAlert
    {
        get { return _gDi_Z_BottomLSAlert; }
        set { _gDi_Z_BottomLSAlert = value; ; }
    }

    public string gDi_Z_BottomBackupLSAlert
    {
        get { return _gDi_Z_BottomBackupLSAlert; }
        set { _gDi_Z_BottomBackupLSAlert = value; ; }
    }

    public string gDi_Z_TopBackupLSAlert
    {
        get { return _gDi_Z_TopBackupLSAlert; }
        set { _gDi_Z_TopBackupLSAlert = value; ; }
    }

    public string gDi_Filter_1_InletOpenAlert
    {
        get { return _gDi_Filter_1_InletOpenAlert; }
        set { _gDi_Filter_1_InletOpenAlert = value; ; }
    }

    public string gDi_Filter_1_OutletOpenAlert
    {
        get { return _gDi_Filter_1_OutletOpenAlert; }
        set { _gDi_Filter_1_OutletOpenAlert = value; ; }
    }

    public string gDi_Filter_2_InletOpenAlert
    {
        get { return _gDi_Filter_2_InletOpenAlert; }
        set { _gDi_Filter_2_InletOpenAlert = value; ; }
    }

    public string gDi_Filter_2_OutletOpenAlert
    {
        get { return _gDi_Filter_2_OutletOpenAlert; }
        set { _gDi_Filter_2_OutletOpenAlert = value; ; }
    }

    public string gDi_Filter1SelectedAlert
    {
        get { return _gDi_Filter1SelectedAlert; }
        set { _gDi_Filter1SelectedAlert = value; ; }
    }

    public string gDi_CollectorTankfullAlert
    {
        get { return _gDi_CollectorTankfullAlert; }
        set { _gDi_CollectorTankfullAlert = value; ; }
    }

    public string gDi_AirOutletFixedAlert
    {
        get { return _gDi_AirOutletFixedAlert; }
        set { _gDi_AirOutletFixedAlert = value; ; }
    }

    public string gDi_FiltrationSupply_okAlert
    {
        get { return _gDi_FiltrationSupply_okAlert; }
        set { _gDi_FiltrationSupply_okAlert = value; ; }
    }

    public string gDi_LaserSupply_okAlert
    {
        get { return _gDi_LaserSupply_okAlert; }
        set { _gDi_LaserSupply_okAlert = value; ; }
    }

    public string gDi_LaserPSReadyAlert
    {
        get { return _gDi_LaserPSReadyAlert; }
        set { _gDi_LaserPSReadyAlert = value; ; }
    }

    public string gDi_LaserEmissionONAlert
    {
        get { return _gDi_LaserEmissionONAlert; }
        set { _gDi_LaserEmissionONAlert = value; ; }
    }

    public string gDi_LaserIsInErrorAlert
    {
        get { return _gDi_LaserIsInErrorAlert; }
        set { _gDi_LaserIsInErrorAlert = value; ; }
    }

    public string gDi_PC_Monitor_PS_FuseAlert
    {
        get { return _gDi_PC_Monitor_PS_FuseAlert; }
        set { _gDi_PC_Monitor_PS_FuseAlert = value; ; }
    }

    public string gDi_PneumaticValves_PS_FuseAlert
    {
        get { return _gDi_PneumaticValves_PS_FuseAlert; }
        set { _gDi_PneumaticValves_PS_FuseAlert = value; ; }
    }

    public string gDi_Sensors_PS_FuseAlert
    {
        get { return _gDi_Sensors_PS_FuseAlert; }
        set { _gDi_Sensors_PS_FuseAlert = value; ; }
    }

    public string gDi_ChillerSupply_okAlert
    {
        get { return _gDi_ChillerSupply_okAlert; }
        set { _gDi_ChillerSupply_okAlert = value; ; }
    }

    public string gDi_Filter_1_InletClosedAlert
    {
        get { return _gDi_Filter_1_InletClosedAlert; }
        set { _gDi_Filter_1_InletClosedAlert = value; ; }
    }

    public string gDi_Filter_1_OutletClosedAlert
    {
        get { return _gDi_Filter_1_OutletClosedAlert; }
        set { _gDi_Filter_1_OutletClosedAlert = value; ; }
    }

    public string gDi_Filter_2_InletClosedAlert
    {
        get { return _gDi_Filter_2_InletClosedAlert; }
        set { _gDi_Filter_2_InletClosedAlert = value; ; }
    }

    public string gDi_Filter_2_OutletClosedAlert
    {
        get { return _gDi_Filter_2_OutletClosedAlert; }
        set { _gDi_Filter_2_OutletClosedAlert = value; ; }
    }

    public string gDi_Dual_Filter_SelectedAlert
    {
        get { return _gDi_Dual_Filter_SelectedAlert; }
        set { _gDi_Dual_Filter_SelectedAlert = value; ; }
    }

    public string gDi_Collector_Tank_1_PlacedAlert
    {
        get { return _gDi_Collector_Tank_1_PlacedAlert; }
        set { _gDi_Collector_Tank_1_PlacedAlert = value; ; }
    }

    public string gDi_Collector_Tank_2_PlacedAlert
    {
        get { return _gDi_Collector_Tank_2_PlacedAlert; }
        set { _gDi_Collector_Tank_2_PlacedAlert = value; ; }
    }

    public string gDi_15VDC_PowerSupply_1_ONAlert
    {
        get { return _gDi_15VDC_PowerSupply_1_ONAlert; }
        set { _gDi_15VDC_PowerSupply_1_ONAlert = value; ; }
    }

    public string gDi_15VDC_PowerSupply_2_ONAlert
    {
        get { return _gDi_15VDC_PowerSupply_2_ONAlert; }
        set { _gDi_15VDC_PowerSupply_2_ONAlert = value; ; }
    }

    public string gDi_Filter_1_PlacedAlert
    {
        get { return _gDi_Filter_1_PlacedAlert; }
        set { _gDi_Filter_1_PlacedAlert = value; ; }
    }

    public string gDi_Filter_2_PlacedAlert
    {
        get { return _gDi_Filter_2_PlacedAlert; }
        set { _gDi_Filter_2_PlacedAlert = value; ; }
    }

    public string gDi_EP_DoorClosedAlert
    {
        get { return _gDi_EP_DoorClosedAlert; }
        set { _gDi_EP_DoorClosedAlert = value; ; }
    }
    public string gDo_IlluminationOnAlert
    {
        get { return _gDo_IlluminationOnAlert; }
        set { _gDo_IlluminationOnAlert = value; ; }
    }

    public string gDo_PLC_ReadyAlert
    {
        get { return _gDo_PLC_ReadyAlert; }
        set { _gDo_PLC_ReadyAlert = value; ; }
    }

    public string gDo_Laser_in_ReadyAlert
    {
        get { return _gDo_Laser_in_ReadyAlert; }
        set { _gDo_Laser_in_ReadyAlert = value; ; }
    }

    public string gDo_HeaterOnAlert
    {
        get { return _gDo_HeaterOnAlert; }
        set { _gDo_HeaterOnAlert = value; ; }
    }

    public string gDo_ProgramResettedAlert
    {
        get { return _gDo_ProgramResettedAlert; }
        set { _gDo_ProgramResettedAlert = value; ; }
    }

    public string gDo_PCDoor_CloseAlert
    {
        get { return _gDo_PCDoor_CloseAlert; }
        set { _gDo_PCDoor_CloseAlert = value; ; }
    }

    public string gDo_GloveDoor_CloseAlert
    {
        get { return _gDo_GloveDoor_CloseAlert; }
        set { _gDo_GloveDoor_CloseAlert = value; ; }
    }

    public string gDo_JobStartAlert
    {
        get { return _gDo_JobStartAlert; }
        set { _gDo_JobStartAlert = value; ; }
    }

    public string gDo_Safe_Blower_ONAlert
    {
        get { return _gDo_Safe_Blower_ONAlert; }
        set { _gDo_Safe_Blower_ONAlert = value; ; }
    }

    public string gDo_ServiceAxisSwitchAlert
    {
        get { return _gDo_ServiceAxisSwitchAlert; }
        set { _gDo_ServiceAxisSwitchAlert = value; ; }
    }

    public string gDo_PCfloodingValve1HPAlert
    {
        get { return _gDo_PCfloodingValve1HPAlert; }
        set { _gDo_PCfloodingValve1HPAlert = value; ; }
    }

    public string gDo_RFSFloodingAlert
    {
        get { return _gDo_RFSFloodingAlert; }
        set { _gDo_RFSFloodingAlert = value; ; }
    }

    public string gDo_PCfloodingValve1LPAlert
    {
        get { return _gDo_PCfloodingValve1LPAlert; }
        set { _gDo_PCfloodingValve1LPAlert = value; ; }
    }

    public string gDo_InertGasSelectionAlert
    {
        get { return _gDo_InertGasSelectionAlert; }
        set { _gDo_InertGasSelectionAlert = value; ; }
    }

    public string gDo_PCpressureExhaustAlert
    {
        get { return _gDo_PCpressureExhaustAlert; }
        set { _gDo_PCpressureExhaustAlert = value; ; }
    }

    public string gDo_ScannerCompressedAirAlert
    {
        get { return _gDo_ScannerCompressedAirAlert; }
        set { _gDo_ScannerCompressedAirAlert = value; ; }
    }

    public string gDo_InertGasFloodingAlert
    {
        get { return _gDo_InertGasFloodingAlert; }
        set { _gDo_InertGasFloodingAlert = value; ; }
    }

    public string gDo_LaserErrorResetAlert
    {
        get { return _gDo_LaserErrorResetAlert; }
        set { _gDo_LaserErrorResetAlert = value; ; }
    }

    public string gDo_LED_GreenAlert
    {
        get { return _gDo_LED_GreenAlert; }
        set { _gDo_LED_GreenAlert = value; ; }
    }

    public string gDo_LED_YellowAlert
    {
        get { return _gDo_LED_YellowAlert; }
        set { _gDo_LED_YellowAlert = value; ; }
    }

    public string gDo_LED_RedAlert
    {
        get { return _gDo_LED_RedAlert; }
        set { _gDo_LED_RedAlert = value; ; }
    }

    public string gDo_TL_BuzzerAlert
    {
        get { return _gDo_TL_BuzzerAlert; }
        set { _gDo_TL_BuzzerAlert = value; ; }
    }

    public string gDo_Single_Filter_SelectedAlert
    {
        get { return _gDo_Single_Filter_SelectedAlert; }
        set { _gDo_Single_Filter_SelectedAlert = value; ; }
    }

    public string gDo_Dual_Filter_SelectedAlert
    {
        get { return _gDo_Dual_Filter_SelectedAlert; }
        set { _gDo_Dual_Filter_SelectedAlert = value; ; }
    }

    public string gDo_Filter_1_Inlet_ValveAlert
    {
        get { return _gDo_Filter_1_Inlet_ValveAlert; }
        set { _gDo_Filter_1_Inlet_ValveAlert = value; ; }
    }

    public string gDo_Filter_1_Outlet_ValveAlert
    {
        get { return _gDo_Filter_1_Outlet_ValveAlert; }
        set { _gDo_Filter_1_Outlet_ValveAlert = value; ; }
    }

    public string gDo_Filter_2_Inlet_ValveAlert
    {
        get { return _gDo_Filter_2_Inlet_ValveAlert; }
        set { _gDo_Filter_2_Inlet_ValveAlert = value; ; }
    }

    public string gDo_Filter_2_Outlet_ValveAlert
    {
        get { return _gDo_Filter_2_Outlet_ValveAlert; }
        set { _gDo_Filter_2_Outlet_ValveAlert = value; ; }
    }

    public string gDo_Single_Filter_Selection_ValveAlert
    {
        get { return _gDo_Single_Filter_Selection_ValveAlert; }
        set { _gDo_Single_Filter_Selection_ValveAlert = value; ; }
    }


    #endregion
    #region Safety Variables
    public string sDi_E_stop_Ch1_StatusAlert
    {
        get { return _sDi_E_stop_Ch1_StatusAlert; }
        set { _sDi_E_stop_Ch1_StatusAlert = value; }
    }

    public string sDi_E_stop_Ch2_StatusAlert
    {
        get { return _sDi_E_stop_Ch2_StatusAlert; }
        set { _sDi_E_stop_Ch2_StatusAlert = value; }
    }

    public string sDi_Control_Voltage_ON_StatusAlert
    {
        get { return _sDi_Control_Voltage_ON_StatusAlert; }
        set { _sDi_Control_Voltage_ON_StatusAlert = value; }
    }

    public string sDi_Control_Voltage_OFF_StatusAlert
    {
        get { return _sDi_Control_Voltage_OFF_StatusAlert; }
        set { _sDi_Control_Voltage_OFF_StatusAlert = value; }
    }

    public string sDi_bE_Reset_StatusAlert
    {
        get { return _sDi_bE_Reset_StatusAlert; }
        set { _sDi_bE_Reset_StatusAlert = value; }
    }

    public string sDi_M_DoorLock_Ch2_StatusAlert
    {
        get { return _sDi_M_DoorLock_Ch2_StatusAlert; }
        set { _sDi_M_DoorLock_Ch2_StatusAlert = value; }
    }

    public string sDi_Door_RFID_Ch1_StatusAlert
    {
        get { return _sDi_Door_RFID_Ch1_StatusAlert; }
        set { _sDi_Door_RFID_Ch1_StatusAlert = value; }
    }

    public string sDi_Door_RFID_Ch2_StatusAlert
    {
        get { return _sDi_Door_RFID_Ch2_StatusAlert; }
        set { _sDi_Door_RFID_Ch2_StatusAlert = value; }
    }

    public string sDi_Laser_RFID_ch1_StatusAlert
    {
        get { return _sDi_Laser_RFID_ch1_StatusAlert; }
        set { _sDi_Laser_RFID_ch1_StatusAlert = value; }
    }

    public string sDi_Laser_RFID_ch2_StatusAlert
    {
        get { return _sDi_Laser_RFID_ch2_StatusAlert; }
        set { _sDi_Laser_RFID_ch2_StatusAlert = value; }
    }

    public string sDi_Heart_Thermo_Safety_Switch_StatusAlert
    {
        get { return _sDi_Heart_Thermo_Safety_Switch_StatusAlert; }
        set { _sDi_Heart_Thermo_Safety_Switch_StatusAlert = value; }
    }

    public string EL3022_Oxygen_Sensor_1Alert
    {
        get { return _EL3022_Oxygen_Sensor_1Alert; }
        set { _EL3022_Oxygen_Sensor_1Alert = value; }
    }

    public string EL3022_Oxygen_Sensor_2Alert
    {
        get { return _EL3022_Oxygen_Sensor_2Alert; }
        set { _EL3022_Oxygen_Sensor_2Alert = value; }
    }

    public string EL3312_Heater_Thermocouple_1Alert
    {
        get { return _EL3312_Heater_Thermocouple_1Alert; }
        set { _EL3312_Heater_Thermocouple_1Alert = value; }
    }

    public string EL3312_Heater_Thermocouple_2Alert
    {
        get { return _EL3312_Heater_Thermocouple_2Alert; }
        set { _EL3312_Heater_Thermocouple_2Alert = value; }
    }

    public string sDi_EDM_Control_Voltage_Out_OK_StatusAlert
    {
        get { return _sDi_EDM_Control_Voltage_Out_OK_StatusAlert; }
        set { _sDi_EDM_Control_Voltage_Out_OK_StatusAlert = value; }
    }

    public string sDi_EDM_DoorLock_Out_OK_StatusAlert
    {
        get { return _sDi_EDM_DoorLock_Out_OK_StatusAlert; }
        set { _sDi_EDM_DoorLock_Out_OK_StatusAlert = value; }
    }

    public string sDi_EDM_Oxygen_Out_OK_StatusAlert
    {
        get { return _sDi_EDM_Oxygen_Out_OK_StatusAlert; }
        set { _sDi_EDM_Oxygen_Out_OK_StatusAlert = value; }
    }

    public string sDi_EDM_Laser_Out_OK_StatusAlert
    {
        get { return _sDi_EDM_Laser_Out_OK_StatusAlert; }
        set { _sDi_EDM_Laser_Out_OK_StatusAlert = value; }
    }

    public string sDi_EDM_Heater_Out_OK_StatusAlert
    {
        get { return _sDi_EDM_Heater_Out_OK_StatusAlert; }
        set { _sDi_EDM_Heater_Out_OK_StatusAlert = value; }
    }

    public string sDo_Control_Voltage_Out_OK_StatusAlert
    {
        get { return _sDo_Control_Voltage_Out_OK_StatusAlert; }
        set { _sDo_Control_Voltage_Out_OK_StatusAlert = value; }
    }

    public string sDo_DoorLock_Out_OK_StatusAlert
    {
        get { return _sDo_DoorLock_Out_OK_StatusAlert; }
        set { _sDo_DoorLock_Out_OK_StatusAlert = value; }
    }

    public string sDo_Heater_Out_OK_StatusAlert
    {
        get { return _sDo_Heater_Out_OK_StatusAlert; }
        set { _sDo_Heater_Out_OK_StatusAlert = value; }
    }

    public string sDo_Laser_Out_OK_StatusAlert
    {
        get { return _sDo_Laser_Out_OK_StatusAlert; }
        set { _sDo_Laser_Out_OK_StatusAlert = value; }
    }

    public string sDo_Oxygen_Out_OK_StatusAlert
    {
        get { return _sDo_Oxygen_Out_OK_StatusAlert; }
        set { _sDo_Oxygen_Out_OK_StatusAlert = value; }
    }



    #endregion
    #region Error_Code_Variables

    public string Error1Alert
    {
        get { return _Error1; }
        set { _Error1 = value; }
    }
    public string Error2Alert
    {
        get { return _Error2; }
        set { _Error2 = value; }
    }
    public string Error3Alert
    {
        get { return _Error3; }
        set { _Error3 = value; }
    }
    public string Error4Alert
    {
        get { return _Error4; }
        set { _Error4 = value; }
    }
    public string Error5Alert
    {
        get { return _Error5; }
        set { _Error5 = value; }
    }
    public string Error6Alert
    {
        get { return _Error6; }
        set { _Error6 = value; }
    }
    public string Error7Alert
    {
        get { return _Error7; }
        set { _Error7 = value; }
    }
    public string Error8Alert
    {
        get { return _Error8; }
        set { _Error8 = value; }
    }
    public string Error9Alert
    {
        get { return _Error9; }
        set { _Error9 = value; }
    }
    public string Error10Alert
    {
        get { return _Error10; }
        set { _Error10 = value; }
    }
    public string Error11Alert
    {
        get { return _Error11; }
        set { _Error11 = value; }
    }
    public string Error12Alert
    {
        get { return _Error12; }
        set { _Error12 = value; }
    }
    public string Error13Alert
    {
        get { return _Error13; }
        set { _Error13 = value; }
    }
    public string Error14Alert
    {
        get { return _Error14; }
        set { _Error14 = value; }
    }
    public string Error15Alert
    {
        get { return _Error15; }
        set { _Error15 = value; }
    }
    public string Error16Alert
    {
        get { return _Error16; }
        set { _Error16 = value; }
    }
    public string Error17Alert
    {
        get { return _Error17; }
        set { _Error17 = value; }
    }
    public string Error18Alert
    {
        get { return _Error18; }
        set { _Error18 = value; }
    }
    public string Error19Alert
    {
        get { return _Error19; }
        set { _Error19 = value; }
    }
    public string Error20Alert
    {
        get { return _Error20; }
        set { _Error20 = value; }
    }
    public string Error21Alert
    {
        get { return _Error21; }
        set { _Error21 = value; }
    }
    public string Error22Alert
    {
        get { return _Error22; }
        set { _Error22 = value; }
    }
    public string Error23Alert
    {
        get { return _Error23; }
        set { _Error23 = value; }
    }
    public string Error24Alert
    {
        get { return _Error24; }
        set { _Error24 = value; }
    }
    public string Error25Alert
    {
        get { return _Error25; }
        set { _Error25 = value; }
    }
    public string Error26Alert
    {
        get { return _Error26; }
        set { _Error26 = value; }
    }
    public string Error27Alert
    {
        get { return _Error27; }
        set { _Error27 = value; }
    }
    public string Error28Alert
    {
        get { return _Error28; }
        set { _Error28 = value; }
    }
    public string Error29Alert
    {
        get { return _Error29; }
        set { _Error29 = value; }
    }
    public string Error30Alert
    {
        get { return _Error30; }
        set { _Error30 = value; }
    }
    public string Error31Alert
    {
        get { return _Error31; }
        set { _Error31 = value; }
    }
    public string Error32Alert
    {
        get { return _Error32; }
        set { _Error32 = value; }
    }
    public string Error33Alert
    {
        get { return _Error33; }
        set { _Error33 = value; }
    }
    public string Error34Alert
    {
        get { return _Error34; }
        set { _Error34 = value; }
    }
    public string Error35Alert
    {
        get { return _Error35; }
        set { _Error35 = value; }
    }
    public string Error36Alert
    {
        get { return _Error36; }
        set { _Error36 = value; }
    }
    public string Error37Alert
    {
        get { return _Error37; }
        set { _Error37 = value; }
    }
    public string Error38Alert
    {
        get { return _Error38; }
        set { _Error38 = value; }
    }
    public string Error39Alert
    {
        get { return _Error39; }
        set { _Error39 = value; }
    }
    public string Error40Alert
    {
        get { return _Error40; }
        set { _Error40 = value; }
    }
    public string Error41Alert
    {
        get { return _Error41; }
        set { _Error41 = value; }
    }
    public string Error42Alert
    {
        get { return _Error42; }
        set { _Error42 = value; }
    }
    public string Error43Alert
    {
        get { return _Error43; }
        set { _Error43 = value; }
    }
    public string Error44Alert
    {
        get { return _Error44; }
        set { _Error44 = value; }
    }
    public string Error45Alert
    {
        get { return _Error45; }
        set { _Error45 = value; }
    }
    public string Error46Alert
    {
        get { return _Error46; }
        set { _Error46 = value; }
    }
    public string Error47Alert
    {
        get { return _Error47; }
        set { _Error47 = value; }
    }
    public string Error48Alert
    {
        get { return _Error48; }
        set { _Error48 = value; }
    }

    public string Error49Alert
    {
        get { return _Error49; }
        set { _Error49 = value; }
    }

    public string Error50Alert
    {
        get { return _Error50; }
        set { _Error50 = value; }
    }

    public string Error51Alert
    {
        get { return _Error51; }
        set { _Error51 = value; }
    }

    public string Error52Alert
    {
        get { return _Error52; }
        set { _Error52 = value; }
    }
    public string Error53Alert
    {
        get { return _Error53; }
        set { _Error53 = value; }
    }
    public string Error54Alert
    {
        get { return _Error54; }
        set { _Error54 = value; }
    }
    public string Error55Alert
    {
        get { return _Error55; }
        set { _Error55 = value; }
    }
    public string Error56Alert
    {
        get { return _Error56; }
        set { _Error56 = value; }
    }
    public string Error57Alert
    {
        get { return _Error57; }
        set { _Error57 = value; }
    }
    public string Error58Alert
    {
        get { return _Error58; }
        set { _Error58 = value; }
    }
    public string Error59Alert
    {
        get { return _Error59; }
        set { _Error59 = value; }
    }

    public string Error60Alert
    {
        get { return _Error60; }
        set { _Error60 = value; }
    }

    public string Error61Alert
    {
        get { return _Error61; }
        set { _Error61 = value; }
    }

    public string Error62Alert
    {
        get { return _Error62; }
        set { _Error62 = value; }
    }


    public string Error63Alert
    {
        get { return _Error63; }
        set { _Error63 = value; }
    }
    public string Error64Alert
    {
        get { return _Error64; }
        set { _Error64 = value; }
    }
    public string Error65Alert
    {
        get { return _Error65; }
        set { _Error65 = value; }
    }
    public string Error66Alert
    {
        get { return _Error66; }
        set { _Error66 = value; }
    }
    public string Error67Alert
    {
        get { return _Error67; }
        set { _Error67 = value; }
    }


    public string Error68Alert
    {
        get { return _Error68; }
        set { _Error68 = value; }
    }

    public string Error69Alert
    {
        get { return _Error69; }
        set { _Error69 = value; }
    }

    public string Error70Alert
    {
        get { return _Error70; }
        set { _Error70 = value; }
    }

    public string Error71Alert
    {
        get { return _Error71; }
        set { _Error71 = value; }
    }

    public string Error72Alert
    {
        get { return _Error72; }
        set { _Error72 = value; }
    }

    public string Error73Alert
    {
        get { return _Error73; }
        set { _Error73 = value; }
    }

    public string Error74Alert
    {
        get { return _Error74; }
        set { _Error74 = value; }
    }

    public string Error75Alert
    {
        get { return _Error75; }
        set { _Error75 = value; }
    }

    public string Error76Alert
    {
        get { return _Error76; }
        set { _Error76 = value; }
    }

    public string Error77Alert
    {
        get { return _Error77; }
        set { _Error77 = value; }
    }

    public string Error78Alert
    {
        get { return _Error78; }
        set { _Error78 = value; }
    }

    public string Error79Alert
    {
        get { return _Error79; }
        set { _Error79 = value; }
    }

    public string Error80Alert
    {
        get { return _Error80; }
        set { _Error80 = value; }
    }

    public string Error81Alert
    {
        get { return _Error81; }
        set { _Error81 = value; }
    }

    public string Error82Alert
    {
        get { return _Error82; }
        set { _Error82 = value; }
    }

    public string Error83Alert
    {
        get { return _Error83; }
        set { _Error83 = value; }
    }

    public string Error84Alert
    {
        get { return _Error84; }
        set { _Error84 = value; }
    }

    public string Error85Alert
    {
        get { return _Error85; }
        set { _Error85 = value; }
    }
     public string Error86Alert
    {
        get { return _Error86; }
        set { _Error86 = value; }
    }
     public string Error87Alert
    {
        get { return _Error87; }
        set { _Error87 = value; }
    }
     public string Error88Alert
    {
        get { return _Error88; }
        set { _Error88 = value; }
    }

    public string Error89Alert
    {
        get { return _Error89; }
        set { _Error89 = value; }
    }

    public string Warning1Alert
    {
        get { return _Warning1; }
        set { _Warning1 = value; }
    }
    public string Warning2Alert
    {
        get { return _Warning2; }
        set { _Warning2 = value; }
    }
    public string Warning3Alert
    {
        get { return _Warning3; }
        set { _Warning3 = value; }
    }
    public string Warning4Alert
    {
        get { return _Warning4; }
        set { _Warning4 = value; }
    }
    public string Warning5Alert
    {
        get { return _Warning5; }
        set { _Warning5 = value; }
    }
    public string Warning6Alert
    {
        get { return _Warning6; }
        set { _Warning6 = value; }
    }
    public string Warning7Alert
    {
        get { return _Warning7; }
        set { _Warning7 = value; }
    }
    public string Warning8Alert
    {
        get { return _Warning8; }
        set { _Warning8 = value; }
    }
    public string Warning9Alert
    {
        get { return _Warning9; }
        set { _Warning9 = value; }
    }
    public string Warning10Alert
    {
        get { return _Warning10; }
        set { _Warning10 = value; }
    }
    public string Warning11Alert
    {
        get { return _Warning11; }
        set { _Warning11 = value; }
    }
    public string Warning12Alert
    {
        get { return _Warning12; }
        set { _Warning12 = value; }
    }
    public string Warning13Alert
    {
        get { return _Warning13; }
        set { _Warning13 = value; }
    }

    public string Warning14Alert
    {
        get { return _Warning14; }
        set { _Warning14 = value; }
    }

    public string Warning15Alert
    {
        get { return _Warning15; }
        set { _Warning15 = value; }
    }

    public string Warning16Alert
    {
        get { return _Warning16; }
        set { _Warning16 = value; }
    }

    public string Warning17Alert
    {
        get { return _Warning17; }
        set { _Warning17 = value; }
    }




    #endregion

    #endregion
}

#endregion
