# Command Palette

Rev.1  
ENM26ZS9540F  

[日本語](./readme_ja.md) / [English](./readme.md)

## 1. Introduction

### 1.1. Overview

The Command Palette allows you to do the following:

- You can assign the required SPEL commands to buttons and execute them.
  - During equipment startup or maintenance, you may need to execute multiple SPEL commands. Entering commands each time requires knowledge of the commands and the effort to type them. By assigning the required SPEL commands to buttons, anyone can execute them easily and efficiently.

- You can record and review the history of executed commands.
  - To facilitate error analysis, commands executed from the Command Palette are recorded in the history for later review.

- You can operate buttons by following the displayed documents and voice guidance.
  - This feature is intended to help on-site operators easily understand the purpose of command sets created by users familiar with RC+ and how to use them. With the display of preset documents and voice guidance, on-site operators can operate the buttons without confusion.

### 1.2 Trademarks
- Epson RC+ is a registered trademark of Seiko Epson Corporation (hereinafter referred to as "Epson").
- Other company names, brand names, and product names are registered trademarks or trademarks of their respective companies.

### 1.3 Safety Information
Be sure to read and follow the safety information. For details, refer to the following manuals.
- Manuals provided by Epson (Robot Controller, Manipulator, Epson RC+ 8.0)

### 1.4 Warranty and Disclaimer
- The Epson RC+ software license agreement applies to the warranty and disclaimers for the extension.

### 1.5 Contact Information
- Please contact Epson if you have any questions about the extension.

## 2. System Requirements
The following environments are supported.

- Epson RC+ 8.0
  - Version 8.2.1.0 or later

## 3. Operation Procedure
The operation procedure is described below.

### 3.1 Installation
Install "Command Palette" from the Epson RC+ Extensions Manager.  
For details on installation, refer to the "Epson RC+ 8.0 Extensions - RC+ Extensions 8.0" manual.

### 3.2 Using the Command Palette

![](./image/en/sub_zzz.png)

1. Open [Command Palette] from the [Extensions] menu.
2. Click the [Edit] button.
   - The Command buttons switch to edit mode.
3. Set SPEL commands for the buttons.
4. Click the [Finish Editing] button.
   - The Command buttons switch to normal mode.
5. Click the Command button.
   - The configured command is executed.

In addition, by combining the export and import of configuration files, command history, and the instruction function described below, you can use the Command Palette for the various purposes described at the beginning.

## 4. Specifications

### 4.1 Command Palette Main Panel
You can set the required SPEL commands for buttons on the palette and execute them.

- You can set SPEL commands for buttons on the palette and execute them.
  - You can configure 64 (8 × 8) buttons for each of eight command sets.
  - You can set a Description and color for each command button. Setting a Description is optional. If no Description is set, the command string is displayed on the button. If a Description is set, the Description is displayed. Use this to display a long command with a short name.
  - You can export these settings to a file or import them from a file.
  - You can check command execution results in a dedicated panel.
- On the Command Palette screen, you can check the connection status and the status of the controller (EStop, Safeguard, Error, Warning).
- In addition to SPEL commands, you can set the following commands.
  - Extension commands
    - Extension_CMD_TaskStart "[function name]"
      - Starts a SPEL program and executes the specified function.
      - If no function is specified, main is executed.
    - Extension_CMD_TaskEnd
      - Ends all running tasks.
    - Extension_CMD_JogJoint#[Plus/Minus]
      - Performs continuous joint jogging.
      - Enabled while the button is held down.
    - Extension_CMD_Jog[World/Local/Tool][X/Y/Z/U/V/W][Plus/Minus]
      - Performs continuous Cartesian jogging.
      - Enabled while the button is held down.
    - SetJogSpeedLow
      - Sets the system jog speed to Low.
    - SetJogSpeedHigh
      - Sets the system jog speed to High.
  - Command Palette function commands
    - CommandPalette_CMD_ShowCommandHistoryWindow
      - Displays the Command History screen.
    - CommandPalette_CMD_ShowCommandHistoryFileWindow
      - Displays the Command History screen.
      - Selects and displays a saved command history file.
    - CommandPalette_CMD_ShowInstructionWindow
      - Displays the Instruction screen.
    - CommandPalette_CMD_ShowInstructionEditWindow
      - Displays the Instruction Edit screen.
    - CommandPalette_CMD_ShowCommandSetEditWindow
      - Displays the Palette Button Settings screen.
    - CommandPalette_CMD_ShowSettingsWindow
      - Displays the Basic Settings screen.
    - CommandPalette_CMD_ShowEditFilesWindow
      - Displays the Configuration File Edit screen.
    - CommandPalette_CMD_CommandHistoryRecStart
      - Starts recording command history.
    - CommandPalette_CMD_CommandHistoryRecEnd
      - Stops recording command history.
    - CommandPalette_CMD_CommandHistoryClear
      - Clears command history.
    - CommandPalette_CMD_CommandHistorySave
      - Saves command history to a file.

### 4.2 Command History
You can record and display a history of commands executed from the Command Palette.

- You can start or stop recording command history at any time. (CommandPalette_CMD_CommandHistoryRecStart, CommandPalette_CMD_CommandHistoryRecEnd)
- Command history is recorded for each command executed using a Command Palette button.
  - Even when multiple SPEL commands are joined with semicolons, they are recorded as a single button execution.
- Up to 200 command history entries can be recorded.
  - No further history is recorded after 200 entries are reached.
- You can clear recorded command history at any time. (CommandPalette_CMD_CommandHistoryClear)
- You can save command history to a file. (CommandPalette_CMD_CommandHistorySave)
   - The default file name is CommandHistory_yyyyMMdd_HHmmss.txt (yyyyMMdd_HHmmss is the date and time the file was saved). You can change the file name when saving the file.
  - You can view command history saved to a file in a dedicated screen (CommandPalette_CMD_ShowCommandHistoryFileWindow).
  - The history is not retained after closing RC+. To retain the history even after closing RC+, use this file-saving feature.

### 4.3 Instructions
You can display any preset document as an instruction. This allows you to present on-site operators with procedures for tasks such as starting up equipment using the Command Palette, so they can operate the Command Palette buttons without confusion.

The instruction editing screen can be displayed by using a command button that has the CommandPalette_CMD_ShowInstructionEditWindow set.

- You can display text created according to the following syntax rules as instructions.
  - \# [String]
    - Displays the string as paragraph 1.
  - \## [String]
    - Displays the string as paragraph 2.
  - \### [String]
    - Displays the string as paragraph 3.
  - \- [String]
    - Displays the string as a list item.
  - \$Pause
    - Pauses instruction playback.
    - Use this when you want to resume playback after waiting for a user operation, such as operating external equipment other than RC+.
  - \$Palette [set number] [button row] [button column]
    - Displays an illustration of the Command Palette.
    - If you specify the set number and button row and column, the corresponding button is highlighted in the illustration.
    - You can trigger the specified button during instruction playback.
    - You can also specify only the set number. In this case, the specified set is selected.
- You can configure up to 20 instructions.
- Example:  
  ```
  # Basic Operation Procedure for a Controller

  ## Controller Reset
  Perform the following steps:
  - Controller connection
  - Controller reset

  ### Controller Connection
  First, connect the Controller.

  $Pause

  ### Controller Reset
  Once the Controller is connected, click the following button.

  $Palette 0 0 0
  ```

## 5. Screen

The Command Palette main screen offers two display modes: docked mode and dialog mode.  
It starts in docked mode by default. You can change the startup display mode to dialog mode in Basic Settings.  
You can also change the display mode using the display toggle button on the main screen.

|Docked mode |Dialog mode|
|:-: |:-:|
|![MainPanel](./image/en/MainPanel.png) |![MainPanel](./image/en/sub_dialog.png)|

- Docked mode
   - You can display instructions and command history on the same screen.
  - The displayed content is the same as that on the Instruction screen and the Command History screen. For details, refer to the descriptions of the respective screens.
- Dialog mode
   - Displayed as a modeless dialog.

In addition to the main screen, the following screens are available.  
To display each screen, assign the commands shown below to command buttons.

|Screen |Command|
|:-|:-|
|Command History screen |CommandPalette_CMD_ShowCommandHistoryWindow / CommandPalette_CMD_ShowCommandHistoryFileWindow|
|Instruction screen |CommandPalette_CMD_ShowInstructionWindow|
|Instruction Edit screen |CommandPalette_CMD_ShowInstrucionEditWindow|
|Palette Button Settings Edit screen |CommandPalette_CMD_ShowCommandSetEditWindow|
|Basic Settings screen |CommandPalette_CMD_ShowSettingsWindow|
|Configuration File Edit screen |CommandPalette_CMD_ShowEditFilesWindow|

### 5.1 Main Panel

![MainPanel_CmdPal](./image/en/MainPanel-CmdPal.png)

#### Title

![MainPanel_Title](./image/en/MainPanel-Title.png)

- Configuration name
  - Displays the name of the configuration currently in use.
  - You can change the configuration name on the Command Set Edit screen.

#### Controller connection and status display + display toggle

![MainPanel_Controller](./image/en/MainPanel-Controller.png)

- [Connect/Disconnect] button
  - Connects to or disconnects from the controller.
- EStop/Safeguard/Error/Warning labels
  - Displays the controller status.
- Error message
  - Displays the current error message when an error occurs.
- [Display Toggle] button
  - Switches between docked mode and dialog mode.

#### Display area

![MainPanel_Display](./image/en/MainPanel-Display.png)
- Command execution result display
  - Displays the command to be executed when a command button is clicked.
  - If a Description is set for the button, "[Description] (command assigned to the button)" is displayed.
  - Displays the response string after the command is executed.
  - If an error occurs while executing the command, the response string is displayed in red.
- [Abort] button
  - Aborts the command being executed.

#### Speech settings

Configures speech settings.

![MainPanel_Speech](./image/en/MainPanel-Speech.png)
- [Request] checkbox
  - When selected, the command to be executed is read aloud.
- [Response] checkbox
  - When selected, the command execution result is read aloud.
- [Speed] slider
  - Adjusts the speech rate.
- [Volume] slider
  - Adjusts the speech volume.

#### Command sets

![MainPanel_CmdSet](./image/en/MainPanel-CmdSet.png)

- Command set selection
  - Press the button to switch the selected command set.
  - In normal mode, the set number and Description set for each set are displayed.
  - In edit mode (see the [Edit] button below), the entered text is set as the Description.
  - You can enter up to 256 characters for the Description.

#### [Edit] button

![MainPanel_Edit](./image/en/MainPanel-Edit.png)

- [Edit] button
  - Switches the Command Palette between normal and edit modes.

    |Normal mode |Edit mode|
    |:-: |:-:|
    |![MainPanel](./image/en/sub_normal.png) |![MainPanel](./image/en/sub_edit.png)|

#### [Imp]/[Exp] buttons
Imports or exports the Command Palette settings.

![MainPanel_ImportExport](./image/en/MainPanel-ImportExport.png)

- [Imp] button
  - Imports the Command Palette settings.
  - Displays a file selection screen and loads settings from the selected file.
- [Exp] button
  - Exports the Command Palette settings.
  - Displays a file selection screen and saves the settings to a file with the specified name in the specified folder.

#### Command button
You can set a command for each of the 64 (8 × 8) command buttons. When you press a button, the configured command is executed.

![MainPanel_CmdBtn](./image/en/MainPanel-CmdBtn.png)
- Command button
  - If a Description is set, the Description is displayed. If no Description is set, the configured command is displayed.
  - Click the button to execute the configured command.
  - A command is not executed while another command is running.
  - In edit mode, you can set the Description, color, and command.
  - You can enter up to 256 characters each for the Description and command.

### 5.2 Command History Screen
You can view the history of commands executed from the Command Palette.

![CmdHistory](./image/en/CmdHistory.png)

#### Command history filter
- You can filter by command execution result, such as Success or Failure.

![CmdHistory_CmdHistFilter](./image/en/CmdHistory-CmdHistFilter.png)

- Filter list
  - Displays the filter items contained in the command history side by side.
  - The labels display the values of RCXCommon.RCXResult, the RCXAPI command execution response.
  - The displayed values include Success, Failure, and ControllerDisconnected.
  - Displays the number of entries for each filter.
  - When you select or clear the filter checkboxes, the command history list is filtered accordingly.
- Total count display
  - Displays the total number of command history entries.

#### Command history list

![CmdHistory_CmdHistList](./image/en/CmdHistory-CmdHistList.png)
- Command history list
  - Displays command history as a list.
  - Displays the start date and time, execution result, executed command, and command response.

### 5.3 Instruction Screen
You can view the configured instructions.

![Instruction](./image/en/Instruction.png)

#### Instruction selection
Selects the instruction to display.

![Instruction_InstructionSel](./image/en/Instruction-InstructionSel.png)

- Instruction name
  - Displays the name of the currently displayed instruction.
- [<] button
  - Displays the previous instruction.
- [>] button
  - Displays the next instruction.

#### Instruction
Displays the instruction.

![Instruction_Instruction](./image/en/Instruction-Instruction.png)

- Contents
  - Displays the table of contents.
  - Headings beginning with "# ", "## ", "### ", or "#### " are displayed as table of contents items.
  - When you select an item, the corresponding row is scrolled into view in the scrollable area.
- Play
  - Plays the instruction document while reading it aloud.
  - Playback starts from the current cursor position (indicated by the Play position marker at the left edge).
  - Playback pauses at a line containing $Pause.
  - For a line containing $Palette, the specified button action is performed if the [Execute Action] checkbox is selected.
- Pause
  - Pauses Play.
- To Head
  - Moves the cursor to the first line.
- Instruction document
  - Displays the instruction document.
  - Hold down Ctrl and use the mouse wheel to zoom in or out.
- [Execute Action] checkbox
  - When selected, the same action is performed as if the button specified on the $Palette line were pressed.
- [+]
  - Zooms in.
- [\-]
  - Zooms out.

### 5.4 Instruction Edit Screen
You can edit instructions.

![InstructionEdit](./image/en/InstructionEdit.png)

#### Instruction list
You can edit the instruction list.

![InstructionEdit_InstructionsSet](./image/en/InstructionEdit-InstructionsSet.png)

- [+] button
  - Adds an instruction to the list.
- [\-] button
  - Deletes the instruction selected in the list.
- ![](./image/en/InstructionEdit-InstructionsSet-up.png) button
  - Moves the instruction selected in the list up one position.
- ![](./image/en/InstructionEdit-InstructionsSet-down.png) button
  - Moves the instruction selected in the list down one position.
- Instruction list
  - Selects the instruction to edit.

#### Instruction common settings

![InstructionEdit_InstructionCmn](./image/en/InstructionEdit-InstructionCmn.png)

- Font Selection
  - Selects the font for displayed text.

#### Instruction basic settings

![InstructionEdit_InstructionBasic](./image/en/InstructionEdit-InstructionBasic.png)

- Name input
  - Enter the instruction name.

#### Preview

![InstructionEdit_Preview](./image/en/InstructionEdit-Preview.png)

- Instruction preview
  - Displays a preview of the edited content.
  - You can use Play, but you cannot execute the $Palette action.

#### Instruction editing
You can edit instructions.  
The instruction editing screen can be displayed by using a command button that has the CommandPalette_CMD_ShowInstructionEditWindow set.

![InstructionEdit_InstructionSet](./image/en/InstructionEdit-InstructionSet.png)

- [Real-time Preview] checkbox
  - When selected, the preview is updated whenever text is entered in the editing area.
- [Preview] button
  - Updates the preview with the content being edited.
- Instruction text input area
  - Enter the instruction.
  - Hold down Ctrl and use the mouse wheel to zoom in or out.

#### Bottom area of the screen

![InstructionEdit_BottomBtns](./image/en/InstructionEdit-BottomBtns.png)

- [Save] button
  - Saves the edited content and settings on this screen.
  - You can save at any time without closing the screen.
- [OK] button
  - Saves the edited content and settings and closes the screen.
- [Cancel] button
  - Closes the screen.
  - The content and settings edited on this screen are not saved.

### 5.5 Palette Button Settings Edit Screen
You can edit commands assigned to palette buttons.

![CmdSetEdit](./image/en/CmdSetEdit.png)

#### Entering a configuration name and description

![CmdSetEdit_Basic](./image/en/CmdSetEdit-Basic.png)

- Name input
  - Enter the configuration name.
  - You can enter up to 256 characters.
- Description input
  - Enter a description of the configuration.
  - You can enter up to 256 characters.

#### Command set list

![CmdSetEdit_SetList](./image/en/CmdSetEdit-SetList.png)

- Command set list
  - Selects the command set to edit.

#### Command button selection and confirmation aid
Assists with selecting command buttons and confirming the selection.

![CmdSetEdit_OpeSupport](./image/en/CmdSetEdit-OpeSupport.png)

- Button image
  - Displays an image of the actual button with the configured color and font.
  - You can check the text displayed on the button.
  - Displays the configured command below.
- Button layout
  - Displays buttons in a grid using the configured colors and display text.
  - Clicking a button selects the corresponding button in the command button list.
  - Selecting a button in the command button list is also reflected in the button layout.
- Directional pad
  - Clicking an arrow moves the selection of the button to be edited up, down, left, or right.

#### Set settings

![CmdSetEdit_CmdSet](./image/en/CmdSetEdit-CmdSet.png)

- Set name input
  - Enter the set name.
  - You can enter up to 256 characters.
- [Clear All Sets] button
  - Clears the settings for all sets.
- [Clear This Set] button
  - Clears the settings for the selected set.

#### Command button list settings
You can configure command buttons in a list for each command set.

![CmdSetEdit_CmdBtnList](./image/en/CmdSetEdit-CmdBtnList.png)

- Horizontal/Vertical selection
  - Selects whether to display the list horizontally or vertically to match the button layout.
- List
  - Sets the color, Description, and command for each button.
  - You can enter up to 256 characters each for the Description and command.

#### Bottom area of the screen

![CmdSetEdit_BottomBtns](./image/en/CmdSetEdit-BottomBtns.png)

- [Save] button
  - Saves the edited content and settings on this screen.
  - You can save at any time without closing the screen.
- [OK] button
  - Saves the edited content and settings and closes the screen.
- [Cancel] button
  - Closes the screen.
  - The content and settings edited on this screen are not saved.

### 5.6 Basic Settings Screen
You can change the basic settings of the Command Palette.

![Settings](./image/en/Settings.png)

#### Startup settings
You can change settings for starting the Command Palette screen.

![Settings_Launch](./image/en/Settings-Launch.png)
- [Dialog Mode] checkbox
  - When selected, displays the Command Palette screen as a dialog.
- [Connect to Controller at Startup] checkbox
  - When selected, connects to the controller when the Command Palette screen starts.
- [Record Command History] checkbox
  - When selected, command history recording starts when the Command Palette screen opens.

#### Docking settings
You can change settings for docked mode.

![Settings_Dock](./image/en/Settings-Dock.png)

- [Enable Maximum Width Limit] checkbox
  - When selected, the main panel is displayed with the specified maximum width.
- Maximum width input
  - Enter the maximum width used for the maximum width limit.
  - You can enter up to four digits.
- [Display Instructions] checkbox
  - Sets whether to display instructions.
- [Display Command History] checkbox
  - Sets whether to display command history.

#### Dialog settings
You can change settings for dialog mode.

![Settings_Dlg](./image/en/Settings-Dlg.png)

- [Maximize Display] checkbox
  - Sets whether the display is maximized in dialog mode.
- [Resizable] checkbox
  - Sets whether the dialog can be resized.
- Width input
  - Enter the dialog width.
  - You can enter up to four digits.
- Height input
  - Enter the dialog height.
  - You can enter up to four digits.

#### Edit settings
You can change the editing settings.

![Settings_Edit](./image/en/Settings-Edit.png)
- [Disable Editing] checkbox
  - Sets whether editing is disabled.
  - When selected, the [Edit] button on the main panel is disabled.

#### Main Panel settings
You can change settings for the main panel.

![Settings_MainiPanelSet](./image/en/Settings-MainiPanelSet.png)

- Background Color selection
  - Selects the main panel background color.
- [Button Click Sound] checkbox
  - Sets whether to play a click sound when a button is clicked on the main panel.

#### Display Area settings
You can change settings for the display area.

![Settings_DisplayAreaSet](./image/en/Settings-DisplayAreaSet.png)

- Background Color selection
  - Selects the display area background color.
- Text Color selection
  - Selects the display area text color.
- Font Selection
  - Selects the font for text displayed in the display area.
- Font Size input
  - Enter the font size for displayed text.
  - You can enter up to two digits.

#### Command Button settings
You can change settings for command buttons.

![Settings_CmdBtn](./image/en/Settings-CmdBtn.png)

- Font Selection
  - Selects the font for text displayed on the Command buttons.
- Font Size input
  - Enter the font size for text displayed on the Command buttons.
  - You can enter up to two digits.

#### Speech function settings
You can change the speech function settings.

![Settings_CmdBtn](./image/en/Settings-Speech.png)

- [Enable] checkbox
  - When selected, enables the speech function on the main panel.
- Voice Language selection
  - Selects the language of the voice used for speech output.
- Voice Name selection
  - Selects the voice name used by the speech function.
- Execution Phrase input
  - Enter the execution phrase (the text appended to the end when a command is executed).
  - For example, to have the system say “Motor On will be executed,” set “ will be executed” as the execution phrase.
  - You can enter up to 64 characters.
- Error Phrase input
  - Enter the error phrase (the text spoken if an error occurs when a command is executed).
  - You can enter up to 64 characters.

#### Bottom area of the screen

![Settings_BottomBtns](./image/en/Settings-BottomBtns.png)

- [Apply] button
  - Saves the edited content and settings on this screen.
  - Applies the settings to the main panel.
  - You can configure settings while applying the background color and font to the main panel without closing the screen.
- [OK] button
  - Saves the edited content and settings and closes the screen.
- [Cancel] button
  - Closes the screen.
  - The content and settings edited on this screen are not saved.

### 5.7 Configuration File Edit Screen
You can edit configuration files in the folder where they are stored.  
You can also edit Current, the configuration currently in use, on this screen.

![EditFiles](./image/en/EditFiles.png)

#### Folder Selection

![EditFiles_Folder](./image/en/EditFiles-Folder.png)
- [Select Folder] button
  - Displays the folder selection screen.
  - Sets the selected folder as the configuration file folder.
- Folder display
  - Displays the currently configured folder.
  - No folder is configured by default.
  - If no folder is configured, only Current is displayed in the list.

#### List

![EditFiles_List](./image/en/EditFiles-List.png)

- List
  - Current (the configuration currently in use. The settings are stored in the Command Palette RCX package storage area.) and the configuration files in the selected folder are displayed in a list.
  - Selects the configuration to edit.

#### Upper buttons

![EditFiles_Ope](./image/en/EditFiles-Ope.png)

- [Update with Current Settings] button
  - Available when a configuration file other than Current is selected.
  - Updates the selected configuration file with the settings in Current.
- [Import to Current] button
  - Available when a configuration file other than Current is selected.
  - Imports the contents of the selected configuration file into Current.
- [Export] button
  - Exports the Current settings.
  - You can create a new configuration file.
  - Enabled only when Current is selected.
- [Save] button
  - Saves the changes.

#### Items to edit

You can edit command sets, instructions, and basic settings.

![EditFiles_Target](./image/en/EditFiles-Target.png)

- Command Set Settings
  - You can review and edit command set settings.
  - The settings are the same as those on the Command Settings Edit screen.
- Instruction Settings
  - You can review and edit instruction settings.
  - The settings are the same as those on the Instruction Edit screen.
- Basic Settings
  - You can review and edit basic settings.
  - The settings are the same as those on the Basic Settings screen.