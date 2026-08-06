# Omron migration notes

## What was generated

- Added `OmronAutomationClass.cs` as an additive Omron/libplctag driver in the existing `Automation_Class` namespace.
- The new class keeps the legacy event surface intact by reusing:
  - `Automation_Class.SF1AutomationClass.AlertEventHandler`
  - the existing top-level `AlertEventArgs`
- The generated Omron driver includes:
  - `CPUConnect()` overloads plus `disconnect()`
  - a polling loop (default 200ms)
  - libplctag-backed BOOL/REAL/DINT/INT/string tag dictionaries
  - a generated dispatch table that raises the legacy named events without changing consumer handler code
  - every declared public alert event from `SF1AutomationClass`

## Extraction summary from `Class1.cs`

- `SF1AutomationClass` public alert events found: **533**
- `AlertEventArgs` public properties found: **535**
- Notification-driven Omron dispatch registrations generated: **531**
- Unique PLC tag names represented in the generated dispatch table: **525**
- `AlertEventHandler` signature preserved exactly as:
  - `void AlertEventHandler(object sender, AlertEventArgs e)`

## Important compatibility notes

- This repository snapshot only contains `Class1.cs`; there is **no `Viewmodel` file in the checkout** to read directly.
- Because existing subscriber code may explicitly use `new Automation_Class.SF1AutomationClass.AlertEventHandler(...)`, the Omron class intentionally uses the legacy nested delegate type instead of inventing a new delegate.
- The generated file keeps several legacy naming quirks as-is because consumer code may already depend on them.
  Examples:
  - event `PC_De_DepressurizeAlert` -> property `PC_DedepressurizeAlert`
  - event `SingleFilterAlertAlert` -> property `SingleFilterAlert`
  - event `Dual_Filter_Selection` -> property `DualFilterAlert`
  - event `ActiveConfigurationAlert` -> property `ActivateConfigurationAlert`
  - events `layer_execution_ended_Alert` / `layer_execution_started_Alert` -> properties `layer_execution_ended` / `layer_execution_started`

## Ambiguous or inferred tags/types to verify against the real Omron symbol table

The Beckhoff source had several missing/commented or inconsistent ADS notification registrations, so the Omron file had to infer some tag names from the handler/connect-field names. Manual verification is recommended for at least these areas:

- Inferred notification mappings (generated from handler/connect names instead of an explicit `AddDeviceNotification` line): **36** registrations
- Commented-out Beckhoff notification tags in `Class1.cs`:
  - `gHmiControl.ScannerAirSupplay`
  - `Error_Code_Variables.Error[77]`
  - `Error_Code_Variables.Error[78]`
  - `Error_Code_Variables.Error[79]`
  - `Error_Code_Variables.Error[80]`
  - `Error_Code_Variables.Error[81]`
  - `Error_Code_Variables.Error[82]`
- Declared legacy events that exist on `SF1AutomationClass` but are not actually raised anywhere in the Beckhoff notification handler:
  - `D_BB_To_BHAlert`
  - `D_TB_To_THAlert`
  - `PC_O2Exhaust_ONAlert`
  - `R_LB_To_LHAlert`
  - `R_RB_To_RHAlert`
  - `ScannerAirSupply_ONAlert`
  - `sDi_E_stop_Ch1_StatusAlert`
- REAL/LREAL note:
  - the generated Omron layer defaults real-valued tags to `Tag<RealPlcMapper,float>` to match the requested migration shape
  - any Omron tags that are truly `LREAL` should be switched to `LrealPlcMapper` after checking the live Omron symbol table
- libplctag enum note:
  - current `libplctag` (`1.5.2`) exposes `PlcType.Omron`, which is the practical Omron NJ/NX equivalent for the older `OmronNJNX` wording in the issue statement

## How to switch the application over

Once validated, update the single place that constructs or exposes the automation driver so it resolves to `OmronAutomationClass` instead of `SF1AutomationClass`.

Typical change:

```csharp
// before
var automationclass = new Automation_Class.SF1AutomationClass();

// after
var automationclass = new Automation_Class.OmronAutomationClass();
automationclass.CPUConnect(new Automation_Class.OmronConnectionSettings
{
    Gateway = "<omron-ip>",
    Path = "1,0",
    PollingIntervalMs = 200,
    TimeoutMs = 5000
});
```

If the project later exposes the driver through a factory/service, only that one construction/reference point should need to change; ViewModel event subscription code should remain untouched.
