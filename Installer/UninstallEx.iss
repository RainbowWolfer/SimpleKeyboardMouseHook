// ================================================
// UninstallEx.iss - 高 DPI / 深色模式 / 静默卸载安全增强模块 (Inno Setup 7+)
// ================================================

var
  ShouldDeleteAppData: Boolean;

function IsAppProcessRunning(): Boolean;
var
  ResultCode, I: Integer;
  Output: TExecOutput;
  Prefix: String;
begin
  Result := False;
  // /FO CSV 避免长进程名在表格模式下被截断到 25 字符，并按精确映像名匹配
  Prefix := '"' + Lowercase('{#MyAppExeName}') + '",';
  if ExecAndCaptureOutput(ExpandConstant('{sys}\tasklist.exe'),
    '/NH /FO CSV /FI "IMAGENAME eq {#MyAppExeName}"', '',
    SW_HIDE, ewWaitUntilTerminated, ResultCode, Output) and (ResultCode = 0) then
  begin
    for I := 0 to GetArrayLength(Output.StdOut) - 1 do
    begin
      if Pos(Prefix, Lowercase(Trim(Output.StdOut[I]))) = 1 then
      begin
        Result := True;
        exit;
      end;
    end;
  end;
end;

procedure ForceStopAppProcess();
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#MyAppExeName} /T', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(400);
end;

function PromptUninstallOptions(): Boolean;
var
  CustomForm: TSetupForm;
  ProcessRunning, HasAppData: Boolean;
  InfoLabel: TNewStaticText;
  KeepDataCheck: TNewCheckBox;
  BtnUninstall, BtnCancel: TNewButton;
  BtnWidth, BtnHeight, MarginX: Integer;
begin
  if UninstallSilent then
  begin
    if IsAppProcessRunning() then
    begin
      ForceStopAppProcess();
    end;
    ShouldDeleteAppData := False;
    Result := True;
    exit;
  end;

  Result := False;
  ShouldDeleteAppData := False;
  ProcessRunning := IsAppProcessRunning();
  HasAppData := DirExists(ExpandConstant('{#MyAppDataDir}'));

  // CreateCustomForm 内部自动按当前 DPI 缩放窗口尺寸，传参保持 100% DPI 基准值
  CustomForm := CreateCustomForm(480, 210, False, True);
  try
    CustomForm.Caption := ExpandConstant('{cm:UninstallWizardTitle}');
    CustomForm.Position := poScreenCenter;

    MarginX := ScaleX(20);

    InfoLabel := TNewStaticText.Create(CustomForm);
    InfoLabel.Parent := CustomForm;
    InfoLabel.Left := MarginX;
    InfoLabel.Top := ScaleY(18);
    InfoLabel.AutoSize := False;
    InfoLabel.Width := CustomForm.ClientWidth - (MarginX * 2);
    InfoLabel.Height := ScaleY(105);
    InfoLabel.WordWrap := True;
    if ProcessRunning then
      InfoLabel.Caption := ExpandConstant('{cm:UninstallProcessRunning}')
    else
      InfoLabel.Caption := ExpandConstant('{cm:UninstallPreparing}');

    KeepDataCheck := TNewCheckBox.Create(CustomForm);
    KeepDataCheck.Parent := CustomForm;
    KeepDataCheck.Left := MarginX;
    KeepDataCheck.Top := ScaleY(130);
    KeepDataCheck.Width := CustomForm.ClientWidth - (MarginX * 2);
    KeepDataCheck.Height := ScaleY(24);
    KeepDataCheck.Caption := ExpandConstant('{cm:KeepUserData}');
    KeepDataCheck.Checked := True;
    KeepDataCheck.Visible := HasAppData;

    BtnWidth := CustomForm.CalculateButtonWidth([
      ExpandConstant('{cm:ContinueUninstall}'),
      ExpandConstant('{cm:UninstallCancel}')
    ]);
    BtnHeight := ScaleY(26);

    BtnCancel := TNewButton.Create(CustomForm);
    BtnCancel.Parent := CustomForm;
    BtnCancel.Caption := ExpandConstant('{cm:UninstallCancel}');
    BtnCancel.ModalResult := mrCancel;
    BtnCancel.Cancel := True;
    BtnCancel.Width := BtnWidth;
    BtnCancel.Height := BtnHeight;
    BtnCancel.Left := CustomForm.ClientWidth - MarginX - BtnWidth;
    BtnCancel.Top := CustomForm.ClientHeight - ScaleY(16) - BtnHeight;

    BtnUninstall := TNewButton.Create(CustomForm);
    BtnUninstall.Parent := CustomForm;
    BtnUninstall.Caption := ExpandConstant('{cm:ContinueUninstall}');
    BtnUninstall.ModalResult := mrOk;
    BtnUninstall.Default := True;
    BtnUninstall.Width := BtnWidth;
    BtnUninstall.Height := BtnHeight;
    BtnUninstall.Left := BtnCancel.Left - ScaleX(10) - BtnWidth;
    BtnUninstall.Top := BtnCancel.Top;

    if CustomForm.ShowModal() = mrOk then
    begin
      if ProcessRunning then
      begin
        ForceStopAppProcess();
      end;
      ShouldDeleteAppData := HasAppData and (not KeepDataCheck.Checked);
      Result := True;
    end;
  finally
    CustomForm.Free;
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usUninstall then
  begin
    if not PromptUninstallOptions() then
    begin
      Abort;
    end;
  end
  else if CurUninstallStep = usPostUninstall then
  begin
    // 清理可能由应用写入的当前用户开机自启动项
    RegDeleteValue(HKEY_CURRENT_USER, 'Software\Microsoft\Windows\CurrentVersion\Run', '{#MyAppName}');
    if ShouldDeleteAppData then
    begin
      // 仅删除本应用自身数据目录，不触碰上层 RainbowWolfer 共享厂商目录
      DelTree(ExpandConstant('{#MyAppDataDir}'), True, True, True);
    end;
  end;
end;
