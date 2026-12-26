' Copyright (C) 2026 BackPonBeauty
'
' This program is free software: you can redistribute it and/or modify
' it under the terms of the GNU General Public License as published by
' the Free Software Foundation, either version 3 of the License, or
' (at your option) any later version.
'
' This program is distributed in the hope that it will be useful,
' but WITHOUT ANY WARRANTY; without even the implied warranty of
' MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
' GNU General Public License for more details.
'
' You should have received a copy of the GNU General Public License
' along with this program.  If not, see <https://www.gnu.org/licenses/>.

Option Strict Off
Imports System
Imports System.ComponentModel
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Xml
Imports SharpDX.XInput
Imports System.Threading
Imports SharpDX.DirectInput
Imports System.Runtime.CompilerServices
Imports System.Reactive.Linq
Imports System.Reactive
Imports Firebase.Database.Streaming


Public Class Form1

    Inherits Form

    Shared Sub New()
        AddHandler AppDomain.CurrentDomain.AssemblyResolve, AddressOf ResolveAssemblies
    End Sub

    Private Shared Function ResolveAssemblies(sender As Object, args As ResolveEventArgs) As System.Reflection.Assembly
        Dim folderPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dll")
        Dim assemblyName As New System.Reflection.AssemblyName(args.Name)
        Dim assemblyPath As String = Path.Combine(folderPath, assemblyName.Name & ".dll")

        If File.Exists(assemblyPath) Then
            Return System.Reflection.Assembly.LoadFrom(assemblyPath)
        End If
        Return Nothing
    End Function



    Private x_timer As System.Threading.Timer
    Private x2_timer As System.Threading.Timer
    Private rep_timer As System.Threading.Timer

    Public ProcessName As String

    Dim IgnoreClose As Boolean = False
    Dim Load_comp_F As Boolean = False
    Dim Nya As Boolean = False
    Dim brdy = 0
    Dim cpuArchitecture As Integer = 0

    <System.Runtime.InteropServices.DllImport("winmm.dll", CharSet:=System.Runtime.InteropServices.CharSet.Auto)>
    Private Shared Function mciSendString(ByVal command As String,
    ByVal buffer As System.Text.StringBuilder,
    ByVal bufferSize As Integer, ByVal hwndCallback As IntPtr) As Integer
    End Function

    Private mysound As String = "mysound3"
    Private aliasName As String = "MediaFile"

    Private mouseDevices As New Dictionary(Of IntPtr, String)

    Public REC_F As Boolean = False
    Public REP_F As Boolean = False
    Private cmb1ToolTip As New ToolTip()
    Private cmb2ToolTip As New ToolTip()
    Private btnToolTip As New ToolTip()
    Private listToolTip As New ToolTip()
    Private lastIndex As Integer = -1
    'Private PonMi As SuperStar in NitchWorld
    Private PonMi As Boolean = False

    ' Remote Tab Variables
    Private version_s As String = "1.0.1"
    Private _firebase As FirebaseMatchingClient
    Private _discordUsername As String = ""
    Private _hosts As Dictionary(Of String, HostInfo)
    Private _selectedHostId As String = ""
    Private _selectedSlot As Integer = 0
    Private _videoUdp As UdpClient
    Private _audioUdp As UdpClient
    Private _handshakeClient As UdpClient
    Private _portXInput As Integer
    Private _portHS As Integer
    Private _portVideo As Integer
    Private _portAudio As Integer
    Private _isLocalMode As Boolean = False
    Private _remoteInitialized As Boolean = False
    Private _lastTabSelectedIndex As Integer = 0
    Private _hostsSubscription As IDisposable = Nothing
    Private _pingCache As New Dictionary(Of String, String)()
    Private _activeVideoForm As VideoForm = Nothing

    ' UI Controls for TabPage7
    Private pnlHostList As CyberPanel
    Private lvHosts As CyberListView
    Private btnRefresh As CyberButton
    Private pnlConnect As CyberPanel
    Private lblSlot As Label
    Private cmbSlot As ComboBox
    Private btnLocalMode As CyberButton
    Private btnOption As CyberButton
    Private btnConnect As CyberButton
    Private btnDisconnect As CyberButton
    Private txtNick As TextBox
    Private txtLocalIp As TextBox
    Private lblLocalIp As Label
    Private lblStatus As Label


    Private Sub ListBox1_MouseMove(sender As Object, e As MouseEventArgs) _
    Handles ListBox1.MouseMove

        ' マウス位置からアイテムの index を取得
        Dim index As Integer = ListBox1.IndexFromPoint(e.Location)

        ' 有効な index か？
        If index >= 0 AndAlso index < ListBox1.Items.Count Then

            ' 前回と違うアイテムに乗ったときだけ表示更新
            If index <> lastIndex Then
                Dim text As String = "Replays/" & ListBox1.Items(index).ToString()
                Dim filePath = Path.Combine(Application.StartupPath, text)
                Dim info = New FileInfo(filePath)

                Dim tipText =
    $"File : {info.Name}" & vbCrLf &
    $"Size : {info.Length / 1024} KB" & vbCrLf &
    $"Date : {info.LastWriteTime}"

                listToolTip.SetToolTip(ListBox1, tipText)
                lastIndex = index
            End If

        Else
            ' アイテム以外に乗ったら非表示
            listToolTip.SetToolTip(ListBox1, "")
            lastIndex = -1
        End If
    End Sub

    Private Sub ListBox1_MouseLeave(sender As Object, e As EventArgs) Handles ListBox1.MouseLeave

        listToolTip.SetToolTip(ListBox1, "")
        lastIndex = -1
    End Sub
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetArchitecture()
        Await getRecFiles()
        'Panel8.Top = 299
        Surround1.Interval = interval
        Surround2.Interval = interval
        DemoTimer.Interval = interval
        Dim appPath As String = System.Windows.Forms.Application.StartupPath
        Dim fileName As String = appPath & "/supermodel.exe"
        Dim newname As String = appPath & "/Supermodel.exe"
        If System.IO.File.Exists(fileName) Then
            Dim productName As String = System.Diagnostics.FileVersionInfo.GetVersionInfo(fileName).ProductName
            Console.WriteLine("製品名: " & productName)
            If productName = "Supermodel-PonMi" Then
                Label36.Text = "Supermodel-PonMi"
                PonMi = True
                Label37.Text = "v." & System.Diagnostics.FileVersionInfo.GetVersionInfo(fileName).FileVersion
            Else
                Label36.Text = "Supermodel Lastwrite "
                Label37.Text = System.IO.File.GetLastWriteTime(fileName).ToString
            End If


            Microsoft.VisualBasic.FileSystem.Rename(fileName, newname)
        Else
            Dim downloadMessage = "PonMi version of Supermodel3?"
            If (cpuArchitecture = 12) Then
                downloadMessage = "mijk84 ARM64 Supermodel3 build?"
            End If
            Dim result As DialogResult = MessageBox.Show("Supermodel.exe not found." & vbCrLf & "Do you want to download " & downloadMessage,
                                             "質問",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Exclamation,
                                             MessageBoxDefaultButton.Button2)
            If result = DialogResult.Yes Then
                download()
                IgnoreClose = True
                Me.Close()
            ElseIf result = DialogResult.No Then

            End If
            Me.Close()
        End If

        fileName = appPath & "/Config"
        If System.IO.Directory.Exists(fileName) Then
            'Initialize DataTable
            GameData.Columns.Add("Games", GetType(String))
            GameData.Columns.Add("Version", GetType(String))
            GameData.Columns.Add("Roms", GetType(String))
            GameData.Columns.Add("Step", GetType(String))
            GameData.Columns.Add("A-E", GetType(String))
            GameData.Columns.Add("Inputs", GetType(String))
            GameData.Columns.Add("Platform", GetType(String))
            DT_Roms.Columns.Add("name", GetType(String))

            LoadGameXml()
            Load_initialfile()
            'If Forecolor_s = "White" Then
            '    WhiteToolStripMenuItem.PerformClick()
            'Else
            '    BlackToolStripMenuItem.PerformClick()
            'End If

            'If Bgcolor_R = 147 And Bgcolor_G = 0 And Bgcolor_B = 80 Then
            '    Bgcolor_R = 0
            '    Bgcolor_G = 0
            '    Bgcolor_B = 128
            'End If
            Bgcolor_R = 0
            Bgcolor_G = 0
            Bgcolor_B = 128

            Me.BackColor = Color.FromArgb(255, Bgcolor_R, Bgcolor_G, Bgcolor_B)
            Label_path.BackColor = Color.FromArgb(255, Bgcolor_R, Bgcolor_G, Bgcolor_B)
            DataGridView_Setting()
            Select Case Last_Sort
                Case 0
                    C0_Sort_F = Not (C0_Sort_F)
                    Header0.PerformClick()
                Case 1
                    C1_Sort_F = Not (C1_Sort_F)
                    Header1.PerformClick()
                Case 2
                    C2_Sort_F = Not (C2_Sort_F)
                    Header2.PerformClick()
                Case 3
                    C3_Sort_F = Not (C3_Sort_F)
                    Header3.PerformClick()
                Case 4
                    C4_Sort_F = Not (C4_Sort_F)
                    Header4.PerformClick()
                Case 5
                    C5_Sort_F = Not (C5_Sort_F)
                    Header5.PerformClick()
                Case 6
                    C6_Sort_F = Not (C6_Sort_F)
                    SortByPlatform()
                Case Else
            End Select
            LoadResolution()
            LastSelectRow()
            GetAllControls(Me, FontSize_bin)
        Else
            MessageBox.Show("Config folder not found.")
            Me.Close()
        End If
        'RegisterRawInputDevices()
        'InitializeMouseDevices()

        'Dim filePath As String = "favorite.txt"
        'Dim favoriteItems As New HashSet(Of String)(File.ReadAllLines(filePath))

        'Console.WriteLine(favoriteItems(0).ToString)



        If Favorite.ToString = "Show All" Then
            ShowFavoriteToolStripMenuItem.PerformClick()
        End If
        UpdateDataGridView()
        Load_comp_F = True

        Timer3.Enabled = False
        'Dim cmd As String
        'cmd = "stop " + mysound
        'mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        'cmd = "close " + mysound
        'mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        'Dim Rnd As String = "up"
        'Dim leng As Integer = 2000
        'Dim sond As String = "sound/" & Rnd & ".mp3"
        'Dim fileNames As String = sond
        'cmd = "open """ + fileNames + """ type mpegvideo alias " + mysound

        'If mciSendString(cmd, Nothing, 0, IntPtr.Zero) <> 0 Then
        '    Return
        'End If
        'cmd = "play " + mysound
        'mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        'cmd = "stop " + mysound
        'mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        ''  閉じる
        'cmd = "close " + mysound
        'mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        'End If
        'brdy = 0
        'Timer3.Interval = leng
        'Timer3.Enabled = True
        'ComboBox1.SelectedIndex = 0
        'ComboBox2.SelectedIndex = 0
        brdy = 1

        ' --- Version check ---
        Try
            Dim tempFirebase As New FirebaseMatchingClient()
            Await tempFirebase.InitializeAsync()
            Dim remoteVersion = Await tempFirebase.GetRemoteVersionAsync("clientversion")
            If Not String.IsNullOrEmpty(remoteVersion) AndAlso remoteVersion <> version_s Then
                Dim dlgResult = MessageBox.Show("new version arrival. Would you like to download the latest version?", "Update Available", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                If dlgResult = DialogResult.Yes Then
                    Process.Start("https://github.com/BackPonBeauty/Sega-Model-3-UI-for-20240128-/releases")
                End If
                Application.Exit()
                Return
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("[ERROR] Version check failed: " & ex.Message)
        End Try
    End Sub

    Private Async Function getRecFiles() As Task
        Dim exeDir As String = IO.Path.Combine(Application.StartupPath, "Replays")

        ' フォルダがない場合のクラッシュ防止
        If Not IO.Directory.Exists(exeDir) Then Return

        ListBox1.Items.Clear()

        ' 更新日時（LastWriteTime）で降順にソートして取得
        Dim files = IO.Directory.GetFiles(exeDir, "*.rec") _
                .OrderByDescending(Function(f) IO.File.GetLastWriteTime(f))

        For Each file As String In files
            ListBox1.Items.Add(IO.Path.GetFileName(file))
        Next

        Await Task.CompletedTask
    End Function

    Private Sub GetArchitecture()
        ' pulls out the cpu arch 
        ' https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-processor
        Dim WinMgmts As Object
        Dim cpu As Object
        Dim cpuAarchitecture = 0
        WinMgmts = GetObject("WinMgmts:").instancesof("Win32_Processor")
        For Each cpu In WinMgmts
            cpuArchitecture = cpu.Architecture
        Next
    End Sub

    Private Sub download()
        Dim releaseURL = "https://github.com/BackPonBeauty/Supermodel3-PonMi/releases"
        If (cpuArchitecture = 12) Then
            releaseURL = "https://github.com/mijk84/win-arm64-binaries/releases/tag/supermodel"
        End If
        System.Diagnostics.Process.Start(releaseURL)
    End Sub

    Private Sub DataGridView1_MouseDown(sender As Object, e As MouseEventArgs) Handles DataGridView1.MouseDown
        If e.Button = MouseButtons.Right Then
            ' 右クリック時のコンテキストメニューを表示
            Dim hit As DataGridView.HitTestInfo = DataGridView1.HitTest(e.X, e.Y)
            If hit.Type = DataGridViewHitTestType.Cell Then
                DataGridView1.CurrentCell = DataGridView1.Rows(hit.RowIndex).Cells(hit.ColumnIndex)
                Dim selectedCellValue As String = DataGridView1.CurrentRow.Cells(2).Value.ToString()
                Dim filePath As String = "favorite.txt"
                Dim isFavorite As Boolean = File.ReadAllLines(filePath).Contains(selectedCellValue)
                If isFavorite Then
                    ContextMenuStrip1.Items(0).Text = "Remove from Favorite"
                Else
                    ContextMenuStrip1.Items(0).Text = "Add Favorite"
                End If
                ContextMenuStrip1.Items(1).Text = "Config Inputs"
                ContextMenuStrip1.Show(DataGridView1, e.Location)
            End If
        End If
    End Sub

    ' コンテキストメニューのアイテムクリックイベントハンドラ
    Private Sub contextMenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ContextMenuStrip1.ItemClicked

        If e.ClickedItem Is ContextMenuStrip1.Items(0) Then
            Dim selectedCellValue As String = DataGridView1.CurrentRow.Cells(2).Value.ToString()
            Dim filePath As String = "favorite.txt"
            If ContextMenuStrip1.Items(0).Text = "Add Favorite" Then
                File.AppendAllText(filePath, selectedCellValue & Environment.NewLine)
            Else
                Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()
                lines.Remove(selectedCellValue)
                File.WriteAllLines(filePath, lines)
            End If
            If ShowFavoriteToolStripMenuItem.Text = "Show All" Then
                ShowFavoriteToolStripMenuItem.Text = "Show Favorites"
                ShowFavoriteToolStripMenuItem.PerformClick()
            Else
                UpdateDataGridView()
            End If
            Console.WriteLine(Favorite_n)
        End If
        If e.ClickedItem Is ContextMenuStrip1.Items(1) Then
            Dim Roms As String = DataGridView1.CurrentRow.Cells(2).Value.ToString()
            Dim InputType As String = DataGridView1.CurrentRow.Cells(5).Value.ToString()
            Dim Inputs As String = ComboBox_input.SelectedItem
            joystick1.Inputs = Inputs
            joystick1.Roms = Roms
            joystick1.InputType = InputType
            joystick1.Show()
            Console.WriteLine(InputType)
        End If


    End Sub

    Private Sub UpdateDataGridView()
        Dim filePath As String = "favorite.txt"
        Dim favoriteItems As New HashSet(Of String)(File.ReadAllLines(filePath))
        Favorite_n = 0
        For Each row As DataGridViewRow In DataGridView1.Rows
            Dim cellValue As String = row.Cells(2).Value.ToString()
            If favoriteItems.Contains(cellValue) Then
                row.DefaultCellStyle.ForeColor = Color.Pink ' 任意の色を設定
                Favorite_n += 1
            Else
                row.DefaultCellStyle.ForeColor = Color.White ' 元の色を設定
            End If
        Next
    End Sub


    Private Sub InitializeMouseDevices()
        Dim deviceCount As UInteger = 0
        Dim deviceListSize As UInteger = CUInt(Marshal.SizeOf(GetType(RawInput.RAWINPUTDEVICELIST)))

        ' 最初にデバイスの数を取得
        RawInput.GetRawInputDeviceList(IntPtr.Zero, deviceCount, deviceListSize)
        Console.WriteLine($"Number of devices: {deviceCount}")
        ' デバイスリストのバッファを作成
        Dim pRawInputDeviceList As IntPtr = Marshal.AllocHGlobal(CInt(deviceCount) * CInt(deviceListSize))

        ' デバイスリストを取得
        RawInput.GetRawInputDeviceList(pRawInputDeviceList, deviceCount, deviceListSize)

        Dim mouseIndex As Integer = 1

        For i = deviceCount - 1 To 0 Step -1

            Dim rid As RawInput.RAWINPUTDEVICELIST = CType(Marshal.PtrToStructure(New IntPtr(pRawInputDeviceList.ToInt64() + (i * deviceListSize)), GetType(RawInput.RAWINPUTDEVICELIST)), RawInput.RAWINPUTDEVICELIST)
            'Console.WriteLine(rid.hDevice)
            ' マウスデバイスのみ処理Or deviceName = "//?/Microsoft HID RID/000D_0002/1"
            If rid.dwType = RawInput.RIM_TYPEMOUSE Then
                Dim size As UInteger = 0
                RawInput.GetRawInputDeviceInfo(rid.hDevice, RawInput.RIDI_DEVICENAME, IntPtr.Zero, size)
                If size > 0 Then
                    Dim nameBuilder As New StringBuilder(CInt(size))
                    RawInput.GetRawInputDeviceInfo(rid.hDevice, RawInput.RIDI_DEVICENAME, nameBuilder, size)
                    Dim deviceName As String = nameBuilder.ToString()
                    Console.WriteLine(deviceName)

                    mouseDevices(rid.hDevice) = $"MOUSE{mouseIndex}" '{deviceName}
                    Console.WriteLine($"{mouseIndex}{rid.hDevice}")
                    mouseIndex += 1
                End If
            End If
        Next

        Marshal.FreeHGlobal(pRawInputDeviceList)
    End Sub

    Dim deviceName As String

    Protected Overrides Sub WndProc(ByRef m As Message)
        Const WM_INPUT As Integer = &HFF
        Dim data1 As String = ""
        If m.Msg = WM_INPUT Or m.Msg = &H20A Then
            Dim dwSize As UInteger = 0
            RawInput.GetRawInputData(m.LParam, RawInput.RID_INPUT, IntPtr.Zero, dwSize, CUInt(Marshal.SizeOf(GetType(RawInput.RAWINPUTHEADER))))

            If dwSize > 0 Then
                Dim buffer As IntPtr = Marshal.AllocHGlobal(CInt(dwSize))
                Try
                    If RawInput.GetRawInputData(m.LParam, RawInput.RID_INPUT, buffer, dwSize, CUInt(Marshal.SizeOf(GetType(RawInput.RAWINPUTHEADER)))) = dwSize Then
                        Dim raw As RawInput.RAWINPUT = Marshal.PtrToStructure(Of RawInput.RAWINPUT)(buffer)

                        If raw.header.dwType = RawInput.RIM_TYPEMOUSE Then
                            Dim mouse As RawInput.RAWMOUSE = raw.mouse
                            deviceName = If(mouseDevices.ContainsKey(raw.header.hDevice), mouseDevices(raw.header.hDevice), "Unknown Mouse")
                            'Dim wheelDelta As Short = CType(mouse.usButtonData, Short)
                            'Console.WriteLine($"Device Name: {raw.header.hDevice}")
                            'Console.WriteLine($"Button Flags: {mouse.usButtonFlags}")
                            'Console.WriteLine($"Button Data: {mouse.usButtonData}")
                            ' ボタンの状態をチェック

                            If mouse.usButtonData = 1 Or mouse.usButtonData = 2 Then
                                data1 = "LEFT_BUTTON"
                            End If
                            If mouse.usButtonData = 4 Or mouse.usButtonData = 8 Then
                                data1 = "RIGHT_BUTTON"
                            End If
                            If mouse.usButtonData = 16 Or mouse.usButtonData = 32 Then
                                data1 = "MIDDLE_BUTTON"
                            End If
                            If mouse.usButtonData = 64 Or mouse.usButtonData = 128 Then
                                data1 = "BACK_BUTTON"
                            End If
                            If mouse.usButtonData = 256 Or mouse.usButtonData = 512 Then
                                data1 = "FORWARD_BUTTON"
                            End If
                            If mouse.usButtonData = 7865344 Then
                                data1 = "ZAXIS_POS"
                            End If
                            If mouse.usButtonData = -7863296 Then
                                data1 = "ZAXIS_NEG"
                            End If
                            Dim deltaX As Integer = mouse.lLastX
                            Dim deltaY As Integer = mouse.lLastY

                            If deltaY > 0 Then
                                data1 = "YAXIS_POS"
                            End If
                            If deltaY < 0 Then
                                data1 = "YAXIS_NEG"
                            End If
                            If deltaX > 0 Then
                                data1 = "XAXIS_POS"
                            End If
                            If deltaX < 0 Then
                                data1 = "XAXIS_NEG"
                            End If


                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_LEFT_BUTTON_UP) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Left button up")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_RIGHT_BUTTON_DOWN) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Right button down")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_RIGHT_BUTTON_UP) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Right button up")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_MIDDLE_BUTTON_DOWN) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Middle button down")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_MIDDLE_BUTTON_UP) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Middle button up")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_BUTTON_4_DOWN) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Button 4 down")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_BUTTON_4_UP) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Button 4 up")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_BUTTON_5_DOWN) <> 0 Then
                            '    Console.WriteLine($"{deviceName}: Button 5 down")
                            'End If
                            'If (mouse.usButtonFlags And RawInput.RI_MOUSE_BUTTON_5_UP) <> 0 Then
                            If mouse.usButtonData <> 0 Then
                                'Console.WriteLine(mouse.usButtonData)
                            End If

                            'End If

                            ' マウスの移動量を取得する場合

                            'Dim wheelDelta As Short = BitConverter.ToInt16(BitConverter.GetBytes(mouse.usButtonData), 0)

                            'If wheelDelta > 0 Then
                            'Console.WriteLine($"{deviceName}: Wheel  {wheelDelta}")
                            'ElseIf wheelDelta < 0 Then
                            '    Console.WriteLine($"{deviceName}: Wheel down {wheelDelta}")
                            'End If
                            If RawInput_Enabled = True Then
                                Label1.Text = ($"{deviceName}_{data1}")
                            End If
                            'Console.WriteLine($"{deviceName} ButtonsState : {mouse.usButtonData} ,Delta X: {deltaX}, Delta Y: {deltaY}" & vbCrLf)
                        End If
                    End If
                Finally
                    Marshal.FreeHGlobal(buffer)
                End Try
            End If
        End If

        Dim data2 As String = ""
        If m.Msg = &H20A And data1 = "" Then ' WM_MOUSEWHEEL
            Dim wheelDelta As Integer = CInt((m.WParam.ToInt32() >> 16) And &HFFFF)
            If wheelDelta = 120 Then
                data2 = "Wheel Scrolled UP"
            ElseIf wheelDelta = 65416 Then
                data2 = "Wheel Scrolled Down"
            End If
            Console.WriteLine(wheelDelta)
            If RawInput_Enabled = True Then
                Label1.Text = ($"{deviceName}_{data2}")
            End If

        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub RegisterRawInputDevices()
        Dim rid As New RawInputDevice()
        rid.usUsagePage = &H1
        rid.usUsage = &H2
        rid.dwFlags = RawInput.RIDEV_INPUTSINK
        rid.hwndTarget = Me.Handle

        If Not RegisterRawInputDevices(New RawInputDevice() {rid}, 1, CUInt(Marshal.SizeOf(rid))) Then
            Throw New ApplicationException("Failed to register raw input devices.")
            Console.WriteLine("Failed to register raw input devices.")
        Else
            Console.WriteLine("Success to register raw input devices.")
        End If
    End Sub

    <DllImport("user32.dll", SetLastError:=True)>
    Public Shared Function RegisterRawInputDevices(ByVal pRawInputDevices() As RawInputDevice, ByVal uiNumDevices As UInteger, ByVal cbSize As UInteger) As Boolean
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Public Structure RawInputDevice
        Public usUsagePage As UShort
        Public usUsage As UShort
        Public dwFlags As UInteger
        Public hwndTarget As IntPtr
    End Structure

    <DllImport("KERNEL32.DLL", CharSet:=CharSet.Auto)>
    Public Shared Function GetPrivateProfileString(
                              lpAppName As String,
                              lpKeyName As String,
                              lpDefault As String,
                              lpReturnedString As StringBuilder,
                              nSize As Integer,
                              lpFileName As String) As Integer
    End Function
    <DllImport("KERNEL32.DLL", CharSet:=CharSet.Auto)>
    Public Shared Function WritePrivateProfileString(
                              ByVal lpApplicationName As String,
                              ByVal lpKeyName As String,
                              ByVal lpString As String,
                              ByVal lpFileName As StringBuilder) As Integer
    End Function

    Public Structure ListInfo
        Public Property Lever_s As Integer

    End Structure
    Public Structure ListInfo2
        Public Property Lever_s As Integer

    End Structure



    Dim GameData As New DataTable
    Public uRoms As String
    Dim Inputs As String
    Dim DT_Roms As New DataTable
    Dim List_Rec As New List(Of ListInfo)
    Dim List_dammy As New List(Of ListInfo2)

    Dim DT_Rep As New DataTable
    Dim keys As New DataTable
    Public ScreenN(3) As String
    Public Bx(3) As Integer
    Public By(3) As Integer
    Public Bw(3) As Integer
    Public Bh(3) As Integer

    Dim Columns0Width As StringBuilder = New StringBuilder(300)
    Dim Columns1Width As StringBuilder = New StringBuilder(300)
    Dim Columns2Width As StringBuilder = New StringBuilder(300)
    Dim Columns3Width As StringBuilder = New StringBuilder(300)
    Dim Columns4Width As StringBuilder = New StringBuilder(300)
    Dim Columns5Width As StringBuilder = New StringBuilder(300)
    Dim Columns6Width As StringBuilder = New StringBuilder(300)

    Dim Columns0_i As Integer
    Dim Columns1_i As Integer
    Dim Columns2_i As Integer
    Dim Columns3_i As Integer
    Dim Columns4_i As Integer
    Dim Columns5_i As Integer
    Dim Columns6_i As Integer

    Dim C0_Sort_F As Boolean = False
    Dim C1_Sort_F As Boolean = False
    Dim C2_Sort_F As Boolean = False
    Dim C3_Sort_F As Boolean = False
    Dim C4_Sort_F As Boolean = False
    Dim C5_Sort_F As Boolean = False
    Dim C6_Sort_F As Boolean = False

    Dim Last_Sort As Integer = 0
    Dim Onece As Boolean = False
    Dim Last_SelectedItem As String = ""
    Dim Last_SelectedRow As Integer = 0
    Dim Last_SelectedRow_bin As Integer = 0
    Public FontSize_bin As Integer = 10
    Dim Resolution_index_bin As Integer = 0
    Public Bgcolor_R As Integer = 147
    Public Bgcolor_G As Integer = 0
    Public Bgcolor_B As Integer = 80
    Public Pub_Forecolor_s As Color = Color.White
    Public Forecolor_s As String = "White"
    Public Outputs_F As Boolean
    Public ScanLine_F As Boolean = False
    Public Capture_F As Boolean = False
    Dim Front_F As Boolean = True
    Dim Scanline_Enabled As Boolean = False
    Dim RawInput_Enabled As Boolean = False
    Public Opacity_D As Double = 0.5
    'Dim vGen As New vGen
    Dim interval As Integer = 1
    Dim Favorite_n As Integer = 0

    Dim N As Integer = 0
    Dim Rec As Boolean = False
    Dim XTimer_F As Boolean = False

    WithEvents KeyboardHooker1 As New Key
    Public Sub New()
        InitializeComponent()
        'x_timer = New System.Threading.Timer(AddressOf SurroundingSub1)
        x2_timer = New System.Threading.Timer(AddressOf SurroundingSub2)
        rep_timer = New System.Threading.Timer(AddressOf DemoPlay)

    End Sub



    'DragMove
    Private Sub Form1_ResizeEnd(sender As Object, e As EventArgs) Handles MyBase.ResizeEnd

        'Label1.Text = "( " & Me.Left & " , " & Me.Top & " )"
        Dim s As System.Windows.Forms.Screen = System.Windows.Forms.Screen.FromControl(Me)
        'ディスプレイの高さと幅を取得
        Dim x As Integer = s.Bounds.X
        Dim y As Integer = s.Bounds.Y
        Label_hScreenRes.Text = CStr(s.Bounds.Height)
        Label_wScreenRes.Text = CStr(s.Bounds.Width)

        Dim N As Integer
        For i = 0 To ScreenN.Length - 1
            If Me.Top >= By(i) And Me.Top <= (By(i) + Bh(i)) And Me.Left >= Bx(i) And Me.Left <= (Bx(i) + Bw(i)) Then
                Label2.Text = ScreenN(i).ToString
                N = i
                Exit For

            End If
        Next

    End Sub




    Private Sub LoadResolution()
        Dim line As String = ""
        Dim al As New ArrayList

        Try
            Using sr As StreamReader = New StreamReader(
                   "Resolution.txt", Encoding.GetEncoding("UTF-8"))

                line = sr.ReadLine()
                Do Until line Is Nothing
                    ComboBox_resolution.Items.Add(line)
                    line = sr.ReadLine()
                Loop
                ComboBox_resolution.SelectedIndex = Resolution_index_bin
            End Using
        Catch ex As Exception
            System.Console.WriteLine("file not found." & ex.Message)
            Dim writer As System.IO.StreamWriter

            writer = New System.IO.StreamWriter("Resolution.txt", False, System.Text.Encoding.UTF8)

            writer.WriteLine("496x384")
            writer.WriteLine("512x384")
            writer.WriteLine("683x384")
            writer.WriteLine("640x360")
            writer.WriteLine("640x480")
            writer.WriteLine("800x600")
            writer.WriteLine("960x540")
            writer.WriteLine("1024x768")
            writer.WriteLine("1152x864")
            writer.WriteLine("1280x720")
            writer.WriteLine("1280x800")
            writer.WriteLine("1280x960")
            writer.WriteLine("1280x1024")
            writer.WriteLine("1360x768")
            writer.WriteLine("1366x768")
            writer.WriteLine("1440x1080")
            writer.WriteLine("1600x900")
            writer.WriteLine("1600x1024")
            writer.WriteLine("1600x1200")
            writer.WriteLine("1680x1050")
            writer.WriteLine("1920x1080")
            writer.WriteLine("1920x1200")
            writer.WriteLine("1920x1440")
            writer.WriteLine("2048x1536")
            writer.WriteLine("2560x1080")
            writer.WriteLine("2560x1440")
            writer.WriteLine("2560x1440")
            writer.WriteLine("2560x1600")
            writer.WriteLine("3440x1440")
            writer.WriteLine("3840x2160")
            writer.WriteLine("5760x1080")

            writer.Close()

            Using sr As StreamReader = New StreamReader(
                   "Resolution.txt", Encoding.GetEncoding("UTF-8"))

                line = sr.ReadLine()
                Do Until line Is Nothing
                    ComboBox_resolution.Items.Add(line)
                    line = sr.ReadLine()
                Loop
                ComboBox_resolution.SelectedIndex = Resolution_index_bin
            End Using
        End Try

    End Sub

    Private Sub LastSelectRow()
        DataGridView1.CurrentCell = DataGridView1(0, Last_SelectedRow_bin)
        'Debug("LastSelect = " & Last_SelectedRow.ToString)
    End Sub

    Private Sub LoadGameXml()
        Dim xmlDoc As New XmlDocument()
        Dim appPath As String = System.Windows.Forms.Application.StartupPath
        Dim fileName As String = $"{appPath}/Config/Games.xml"

        If Not System.IO.File.Exists(fileName) Then
            MessageBox.Show("Games.xml not found.")
            Me.Close()
            Exit Sub
        End If

        xmlDoc.Load(fileName)
        Dim games = xmlDoc.SelectNodes("//game")

        For Each game As XmlNode In games
            Dim title = game.SelectSingleNode("identity/title")?.InnerText
            Dim version = game.SelectSingleNode("identity/version")?.InnerText
            Dim romName = game.Attributes("name")?.Value
            Dim stepping = game.SelectSingleNode("hardware/stepping")?.InnerText
            Dim platform = game.SelectSingleNode("hardware/platform")?.InnerText

            Dim inputs = game.SelectNodes("hardware/inputs/input")
            ' 1つ目は共通入力(common)、2つ目がゲーム固有の入力。Real3D PRO-1000のように入力の定義がないゲームもある
            Dim inputType As String = ""
            If inputs.Count > 1 Then
                inputType = inputs(1).Attributes("type")?.Value
            ElseIf inputs.Count = 1 Then
                inputType = inputs(0).Attributes("type")?.Value
            End If
            ' 項目がないゲームは空文字にする(DBNullのままだとセルのクリックで例外になる)
            GameData.Rows.Add(If(title, ""), If(version, ""), If(romName, ""), If(stepping, "").Trim, "", If(inputType, "").Trim, If(platform, "").Trim)
            'ComboBox1.Items.Add(title)
        Next
    End Sub
    'Private Sub Load_gamexml()
    '    XmlReader
    '    Dim xmlDoc As New XmlDocument()
    '    Dim xroot As XmlNode
    '    Dim xfolder As XmlNodeList
    '    Dim xnode As XmlNode
    '    StringBuilder
    '    Dim xname(1000) As String
    '    Dim xVersion(1000) As String
    '    Dim xRoms(1000) As String
    '    Dim xStep(1000) As String
    '    Dim xInputType(1000) As String
    '    Dim appPath As String = System.Windows.Forms.Application.StartupPath
    '    Dim fileName As String = appPath & "/Config/Games.xml"
    '    If System.IO.File.Exists(fileName) Then
    '        xmlDoc.Load(appPath & "/Config/Games.xml")
    '        xroot = xmlDoc.DocumentElement
    '        xfolder = xroot.SelectNodes("//game")
    '        Dim i As Integer = 1
    '        For Each xnode In xfolder
    '            xname(i) = xnode.SelectSingleNode("//game[" & i & "]/identity/title").InnerText
    '            xVersion(i) = xnode.SelectSingleNode("//game[" & i & "]/identity/version").InnerText
    '            xRoms(i) = xnode.SelectSingleNode("//game[" & i & "]/@name").Value
    '            xStep(i) = xnode.SelectSingleNode("//game[" & i & "]/hardware/stepping").InnerText
    '            Dim j As Integer = 2
    '            Dim InputNodes = xnode.SelectNodes("//game[" & i & "]/hardware/inputs/input[" & j & "]")
    '            xInputType(i) = String.Join(", ", InputNodes.Cast(Of XmlNode).Select(Function(inputNode) inputNode.Attributes("type").Value))
    '            GameData.Rows.Add(xname(i), xVersion(i), xRoms(i), xStep(i), " ", xInputType(i))
    '            i += 1
    '        Next
    '    Else
    '        MessageBox.Show("Games.xml not found.")
    '        Me.Close()
    '    End If


    'End Sub

    Private Sub DataGridView_Setting()

        DataGridView1.DataSource = GameData
        DataGridView1.RowHeadersVisible = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.AllowUserToResizeColumns = True
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.MultiSelect = False
        DataGridView1.ReadOnly = True
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(54, 57, 63)
        DataGridView1.DefaultCellStyle.ForeColor = Color.White
        Console.WriteLine(Columns0_i)
        DataGridView1.Columns(0).Width = Columns0_i
        DataGridView1.Columns(1).Width = Columns1_i
        DataGridView1.Columns(2).Width = Columns2_i
        DataGridView1.Columns(3).Width = Columns3_i
        DataGridView1.Columns(4).Width = Columns4_i
        DataGridView1.Columns(5).Width = Columns5_i
        DataGridView1.Columns(6).Width = Columns6_i
        DataGridView1.Columns(6).DisplayIndex = 1   ' Gamesの右隣に表示(列番号は6のまま)
        DataGridView1.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridView1.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        For Each c As DataGridViewColumn In DataGridView1.Columns
            c.SortMode = DataGridViewColumnSortMode.Programmatic
        Next c

        Try
            DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)
        Catch ex As Exception
        End Try

    End Sub


    Private Sub DataGridView1_ColumnWidthChanged(ByVal sender As Object, ByVal e As DataGridViewColumnEventArgs) Handles DataGridView1.ColumnWidthChanged
        If Load_comp_F = True Then
            Columns0_i = DataGridView1.Columns(0).Width
            Columns1_i = DataGridView1.Columns(1).Width
            Columns2_i = DataGridView1.Columns(2).Width
            Columns3_i = DataGridView1.Columns(3).Width
            Columns4_i = DataGridView1.Columns(4).Width
            Columns5_i = DataGridView1.Columns(5).Width
            If DataGridView1.Columns.Count > 6 Then Columns6_i = DataGridView1.Columns(6).Width
        End If

    End Sub

    Dim Favorite As StringBuilder = New StringBuilder(300)
    Private Sub Load_initialfile()
        Dim appPath As String = System.Windows.Forms.Application.StartupPath
        Dim fileName As String = appPath & "/Config/Supermodel.ini"
        If System.IO.File.Exists(fileName) Then


            Dim iniFileName = "Config/Supermodel.ini"
            Dim RefreshRate As StringBuilder = New StringBuilder(300)
            Dim TrueAR As StringBuilder = New StringBuilder(300)
            Dim XResolution As StringBuilder = New StringBuilder(300)
            Dim YResolution As StringBuilder = New StringBuilder(300)
            Dim WindowXPosition As StringBuilder = New StringBuilder(300)
            Dim WindowYPosition As StringBuilder = New StringBuilder(300)
            Dim BorderlessWindow As StringBuilder = New StringBuilder(300)

            Dim New3DEngine As StringBuilder = New StringBuilder(300)
            Dim QuadRendering As StringBuilder = New StringBuilder(300)
            Dim WideScreen As StringBuilder = New StringBuilder(300)
            Dim Stretch As StringBuilder = New StringBuilder(300)
            Dim WideBackground As StringBuilder = New StringBuilder(300)
            Dim Crosshairs As StringBuilder = New StringBuilder(300)
            Dim GPUMultiThreaded As StringBuilder = New StringBuilder(300)
            Dim MultiThreaded As StringBuilder = New StringBuilder(300)
            Dim MultiTexture As StringBuilder = New StringBuilder(300)
            Dim VSync As StringBuilder = New StringBuilder(300)
            Dim FullScreen As StringBuilder = New StringBuilder(300)
            Dim Throttle As StringBuilder = New StringBuilder(300)
            Dim ShowFrameRate As StringBuilder = New StringBuilder(300)

            Dim PowerPCFrequency As StringBuilder = New StringBuilder(300)
            Dim Supersampling As StringBuilder = New StringBuilder(300)
            Dim CRTcolors As StringBuilder = New StringBuilder(300)
            Dim UpscaleMode As StringBuilder = New StringBuilder(300)

            Dim EmulateSound As StringBuilder = New StringBuilder(300)
            Dim EmulateDSB As StringBuilder = New StringBuilder(300)
            Dim FlipStereo As StringBuilder = New StringBuilder(300)
            Dim LegacySoundDSP As StringBuilder = New StringBuilder(300)
            Dim MusicVolume As StringBuilder = New StringBuilder(300)
            Dim SoundVolume As StringBuilder = New StringBuilder(300)
            Dim Balance As StringBuilder = New StringBuilder(300)

            Dim ForceFeedback As StringBuilder = New StringBuilder(300)

            Dim Network As StringBuilder = New StringBuilder(300)
            Dim SimulateNet As StringBuilder = New StringBuilder(300)
            Dim PortIn As StringBuilder = New StringBuilder(300)
            Dim PortOut As StringBuilder = New StringBuilder(300)
            Dim AddressOut As StringBuilder = New StringBuilder(300)

            Dim DirectInputConstForceLeftMax As StringBuilder = New StringBuilder(300)
            Dim DirectInputConstForceRightMax As StringBuilder = New StringBuilder(300)
            Dim DirectInputSelfCenterMax As StringBuilder = New StringBuilder(300)
            Dim DirectInputFrictionMax As StringBuilder = New StringBuilder(300)
            Dim DirectInputVibrateMax As StringBuilder = New StringBuilder(300)

            Dim XInputConstForceThreshold As StringBuilder = New StringBuilder(300)
            Dim XInputConstForceMax As StringBuilder = New StringBuilder(300)
            Dim XInputVibrateMax As StringBuilder = New StringBuilder(300)

            Dim InputSystem As StringBuilder = New StringBuilder(300)

            Dim InputAutoTrigger As StringBuilder = New StringBuilder(300)
            Dim InputAutoTrigger2 As StringBuilder = New StringBuilder(300)
            Dim HideCMD As StringBuilder = New StringBuilder(300)
            Dim Dir As StringBuilder = New StringBuilder(300)
            Dim CrosshairStyle As StringBuilder = New StringBuilder(300)
            Dim NoWhiteFlash As StringBuilder = New StringBuilder(300)

            Dim C0_F As StringBuilder = New StringBuilder(300)
            Dim C1_F As StringBuilder = New StringBuilder(300)
            Dim C2_F As StringBuilder = New StringBuilder(300)
            Dim C3_F As StringBuilder = New StringBuilder(300)
            Dim C4_F As StringBuilder = New StringBuilder(300)
            Dim C5_F As StringBuilder = New StringBuilder(300)
            Dim C6_F As StringBuilder = New StringBuilder(300)

            Dim Last_Sort_s As StringBuilder = New StringBuilder(300)
            Dim Last_Selected_s As StringBuilder = New StringBuilder(300)

            Dim FontSize As StringBuilder = New StringBuilder(300)
            Dim Resolution_index As StringBuilder = New StringBuilder(300)
            Dim BgcolorR As StringBuilder = New StringBuilder(300)
            Dim BgcolorG As StringBuilder = New StringBuilder(300)
            Dim BgcolorB As StringBuilder = New StringBuilder(300)
            Dim Forecolor As StringBuilder = New StringBuilder(300)
            Dim Title_SB As StringBuilder = New StringBuilder(300)
            Dim Outputs As StringBuilder = New StringBuilder(300)
            Dim Scanline As StringBuilder = New StringBuilder(300)
            Dim Gamepad As StringBuilder = New StringBuilder(300)
            Dim Urami As StringBuilder = New StringBuilder(300)
            Dim Opacity As StringBuilder = New StringBuilder(30000)
            Dim SS As StringBuilder = New StringBuilder(300)
            Dim ScanlineStrength As StringBuilder = New StringBuilder(300)
            Dim BarrelStrength As StringBuilder = New StringBuilder(300)


            GetPrivateProfileString(" Global ", "ScanlineStrength", "1", ScanlineStrength, 15, iniFileName)
            GetPrivateProfileString(" Global ", "BarrelStrength", "0", BarrelStrength, 15, iniFileName)
            GetPrivateProfileString(" Global ", "RefreshRate", "57.524158", RefreshRate, 15, iniFileName)
            GetPrivateProfileString(" Global ", "true-ar", "False", TrueAR, 15, iniFileName)
            GetPrivateProfileString(" Global ", "Supersampling", "1", Supersampling, 15, iniFileName)

            GetPrivateProfileString(" Global ", "CRTcolors", "0", CRTcolors, 15, iniFileName)
            GetPrivateProfileString(" Global ", "UpscaleMode", "2", UpscaleMode, 15, iniFileName)

            GetPrivateProfileString(" Global ", "XResolution", "496", XResolution, 15, iniFileName)
            GetPrivateProfileString(" Global ", "YResolution", "384", YResolution, 15, iniFileName)
            GetPrivateProfileString(" Global ", "WindowXPosition", "50", WindowXPosition, 15, iniFileName)
            GetPrivateProfileString(" Global ", "WindowYPosition", "50", WindowYPosition, 15, iniFileName)
            GetPrivateProfileString(" Global ", "BorderlessWindow", "False", BorderlessWindow, 15, iniFileName)
            GetPrivateProfileString(" Global ", "New3DEngine", "True", New3DEngine, 15, iniFileName)
            GetPrivateProfileString(" Global ", "QuadRendering", "True", QuadRendering, 15, iniFileName)
            GetPrivateProfileString(" Global ", "WideScreen", "True", WideScreen, 15, iniFileName)
            GetPrivateProfileString(" Global ", "Stretch", "False", Stretch, 15, iniFileName)
            GetPrivateProfileString(" Global ", "WideBackground", "False", WideBackground, 15, iniFileName)

            GetPrivateProfileString(" Global ", "Crosshairs", "3", Crosshairs, 15, iniFileName)

            GetPrivateProfileString(" Global ", "GPUMultiThreaded", "True", GPUMultiThreaded, 15, iniFileName)
            GetPrivateProfileString(" Global ", "MultiThreaded", "True", MultiThreaded, 15, iniFileName)
            GetPrivateProfileString(" Global ", "MultiTexture", "True", MultiTexture, 15, iniFileName)
            GetPrivateProfileString(" Global ", "VSync", "False", VSync, 15, iniFileName)

            GetPrivateProfileString(" Global ", "FullScreen", "False", FullScreen, 15, iniFileName)
            GetPrivateProfileString(" Global ", "Throttle", "True", Throttle, 15, iniFileName)
            GetPrivateProfileString(" Global ", "ShowFrameRate", "False", ShowFrameRate, 15, iniFileName)
            GetPrivateProfileString(" Global ", "PowerPCFrequency", "58", PowerPCFrequency, 15, iniFileName)

            GetPrivateProfileString(" Global ", "EmulateSound", "True", EmulateSound, 15, iniFileName)
            GetPrivateProfileString(" Global ", "EmulateDSB", "True", EmulateDSB, 15, iniFileName)
            GetPrivateProfileString(" Global ", "FlipStereo", "False", FlipStereo, 15, iniFileName)
            GetPrivateProfileString(" Global ", "LegacySoundDSP", "False", LegacySoundDSP, 15, iniFileName)
            GetPrivateProfileString(" Global ", "MusicVolume", "100", MusicVolume, 15, iniFileName)
            GetPrivateProfileString(" Global ", "SoundVolume", "100", SoundVolume, 15, iniFileName)
            GetPrivateProfileString(" Global ", "Balance", "0", Balance, 15, iniFileName)

            GetPrivateProfileString(" Global ", "ForceFeedback", "True", ForceFeedback, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Outputs", "False", Outputs, 15, iniFileName)

            GetPrivateProfileString(" Global ", "Network", "True", Network, 15, iniFileName)
            GetPrivateProfileString(" Global ", "SimulateNet", "True", SimulateNet, 15, iniFileName)
            GetPrivateProfileString(" Global ", "PortIn", "1971", PortIn, 15, iniFileName)
            GetPrivateProfileString(" Global ", "PortOut", "1972", PortOut, 15, iniFileName)
            GetPrivateProfileString(" Global ", "AddressOut", "127.0.0.1", AddressOut, 15, iniFileName)

            GetPrivateProfileString(" Global ", "DirectInputConstForceLeftMax", "100", DirectInputConstForceLeftMax, 15, iniFileName)
            GetPrivateProfileString(" Global ", "DirectInputConstForceRightMax", "100", DirectInputConstForceRightMax, 15, iniFileName)
            GetPrivateProfileString(" Global ", "DirectInputSelfCenterMax", "100", DirectInputSelfCenterMax, 15, iniFileName)
            GetPrivateProfileString(" Global ", "DirectInputFrictionMax", "100", DirectInputFrictionMax, 15, iniFileName)
            GetPrivateProfileString(" Global ", "DirectInputVibrateMax", "100", DirectInputVibrateMax, 15, iniFileName)

            GetPrivateProfileString(" Global ", "XInputConstForceThreshold", "100", XInputConstForceThreshold, 15, iniFileName)
            GetPrivateProfileString(" Global ", "XInputConstForceMax", "100", XInputConstForceMax, 15, iniFileName)
            GetPrivateProfileString(" Global ", "XInputVibrateMax", "100", XInputVibrateMax, 15, iniFileName)

            GetPrivateProfileString(" Global ", "InputSystem", "xinput", InputSystem, 15, iniFileName)

            'GetPrivateProfileString(" Global ", "InputAutoTrigger", "Error", InputAutoTrigger, 15, iniFileName)
            'GetPrivateProfileString(" Global ", "InputAutoTrigger2", "Error", InputAutoTrigger2, 15, iniFileName)

            GetPrivateProfileString(" Global ", "HideCMD", "False", HideCMD, 15, iniFileName)

            GetPrivateProfileString(" Global ", "Dir", "C:/天上天下唯我独尊/Roms", Dir, 150, iniFileName)
            GetPrivateProfileString(" Global ", "Title", "Supermodel", Title_SB, 150, iniFileName)

            GetPrivateProfileString(" Global ", "CrosshairStyle", "vector", CrosshairStyle, 15, iniFileName)
            GetPrivateProfileString(" Global ", "NoWhiteFlash", "False", NoWhiteFlash, 15, iniFileName)

            GetPrivateProfileString(" Supermodel3 UI ", "Columns0Width", CStr(200), Columns0Width, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns1Width", CStr(150), Columns1Width, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns2Width", CStr(120), Columns2Width, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns3Width", CStr(50), Columns3Width, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns4Width", CStr(50), Columns4Width, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns5Width", CStr(120), Columns5Width, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns6Width", CStr(150), Columns6Width, 15, iniFileName)

            GetPrivateProfileString(" Supermodel3 UI ", "Columns0Sort", "False", C0_F, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns1Sort", "False", C1_F, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns2Sort", "False", C2_F, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns3Sort", "False", C3_F, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns4Sort", "False", C4_F, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns5Sort", "False", C5_F, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Columns6Sort", "False", C6_F, 15, iniFileName)

            GetPrivateProfileString(" Supermodel3 UI ", "LastSort", CStr(0), Last_Sort_s, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "LastSelectedRow", CStr(0), Last_Selected_s, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "FontSize", CStr(10), FontSize, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Resolution_index", CStr(10), Resolution_index, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "BackColor_R", "147", BgcolorR, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "BackColor_G", "0", BgcolorG, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "BackColor_B", "80", BgcolorB, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "ForeColor", "White", Forecolor, 15, iniFileName)
            'GetPrivateProfileString(" Supermodel3 UI ", "BackColor_B", "80", BgcolorB, 15, iniFileName)
            'GetPrivateProfileString(" Supermodel3 UI ", "ForeColor", "White", Forecolor, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Scanline", "False", Scanline, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Gamepad", "False", Gamepad, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Urami", "False", Urami, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Opacity", "5", Opacity, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "SS", "False", SS, 15, iniFileName)
            GetPrivateProfileString(" Supermodel3 UI ", "Favorite", "False", Favorite, 15, iniFileName)
            Dim sst As String = Integer.Parse(ScanlineStrength.ToString)
            If CInt(sst) < 1 Or CInt(sst) > 100 Then
                sst = "1"
            End If
            TrackBar1.Value = CInt(sst)                 'Integer.Parse(ScanlineStrength.ToString)
            Label49.Text = sst   'ScanlineStrength.ToString
            TrackBar2.Value = Integer.Parse(BarrelStrength.ToString)
            Label50.Text = BarrelStrength.ToString

            'SuperSampling
            If SS.ToString = True Then
                CheckBox_ss.Checked = True
            Else
                CheckBox_ss.Checked = False
            End If

            'CRTcolor
            ComboBox1.SelectedIndex = Integer.Parse(CRTcolors.ToString)

            'UpscaleMode
            ComboBox2.SelectedIndex = Integer.Parse(UpscaleMode.ToString)



            'Opacity
            Dim result As Integer
            If Integer.TryParse(Opacity.ToString, result) = False Then
                Opacity_D = 5
            Else
                Opacity_D = Integer.Parse(Opacity.ToString())
            End If
            'Scanline
            If Scanline.ToString() = "True" Or VSync.ToString() = "1" Then
                Button_hook.PerformClick()
            End If

            'Gamepad
            If Gamepad.ToString() = "True" Or Gamepad.ToString() = "1" Then
                Button_X.PerformClick()
            End If

            'Urami
            If Urami.ToString() = "True" Or Urami.ToString() = "1" Then
                Button_U.PerformClick()
            End If

            'BackColor
            Bgcolor_R = CInt(BgcolorR.ToString)
            Bgcolor_G = CInt(BgcolorG.ToString)
            Bgcolor_B = CInt(BgcolorB.ToString)

            'ForeColor
            Forecolor_s = Forecolor.ToString

            'Columuns
            Columns0_i = Integer.Parse(Columns0Width.ToString)
            Columns1_i = Integer.Parse(Columns1Width.ToString)
            Columns2_i = Integer.Parse(Columns2Width.ToString)
            Columns3_i = Integer.Parse(Columns3Width.ToString)
            Columns4_i = Integer.Parse(Columns4Width.ToString)
            Columns5_i = Integer.Parse(Columns5Width.ToString)
            Columns6_i = Integer.Parse(Columns6Width.ToString)

            'Columuns Sort Flag
            If C0_F.ToString() = "True" Then
                C0_Sort_F = True
            Else
                C0_Sort_F = False
            End If
            If C1_F.ToString() = "True" Then
                C1_Sort_F = True
            Else
                C1_Sort_F = False
            End If
            If C2_F.ToString() = "True" Then
                C2_Sort_F = True
            Else
                C2_Sort_F = False
            End If
            If C3_F.ToString() = "True" Then
                C3_Sort_F = True
            Else
                C3_Sort_F = False
            End If
            If C4_F.ToString() = "True" Then
                C4_Sort_F = True
            Else
                C4_Sort_F = False
            End If
            C6_Sort_F = (C6_F.ToString() = "True")
            If C5_F.ToString() = "True" Then
                C5_Sort_F = True
            Else
                C5_Sort_F = False
            End If

            'Last_Sort
            Last_Sort = Integer.Parse(Last_Sort_s.ToString)

            'Last_Selected
            Last_SelectedRow = Integer.Parse(Last_Selected_s.ToString)
            Last_SelectedRow_bin = Integer.Parse(Last_Selected_s.ToString)

            'FontSize
            FontSize_bin = Integer.Parse(FontSize.ToString)

            'Resolution_index
            Resolution_index_bin = Integer.Parse(Resolution_index.ToString)

            'New3DEngine
            If (cpuArchitecture = 12) Then
                ' ARM64
                RadioButton_new3d.Checked = True
                RadioButton_legacy.Checked = False
                RadioButton_legacy.Enabled = False
            ElseIf New3DEngine.ToString() = "True" Or New3DEngine.ToString() = "1" Then
                RadioButton_new3d.Checked = True
                RadioButton_legacy.Checked = False
            Else
                RadioButton_new3d.Checked = False
                RadioButton_legacy.Checked = True
            End If

            'VSync
            If VSync.ToString() = "True" Or VSync.ToString() = "1" Then
                CheckBox_vsync.Checked = True
            Else
                CheckBox_vsync.Checked = False
            End If

            'QuadRendering
            If QuadRendering.ToString() = "True" Or QuadRendering.ToString() = "1" Then
                CheckBox_quadrender.Checked = True
            Else
                CheckBox_quadrender.Checked = False
            End If

            'GPUMultiThreaded
            If GPUMultiThreaded.ToString() = "True" Or GPUMultiThreaded.ToString() = "1" Then
                CheckBox_gpumulti.Checked = True
            Else
                CheckBox_gpumulti.Checked = False
            End If

            'MultiThreaded
            If MultiThreaded.ToString() = "True" Or MultiThreaded.ToString() = "1" Then
                CheckBox_multishread.Checked = True
            Else
                CheckBox_multishread.Checked = False
            End If

            'MultiTexture
            If MultiTexture.ToString() = "True" Or MultiTexture.ToString() = "1" Then
                CheckBox_multitexture.Checked = True
            Else
                CheckBox_multitexture.Checked = False
            End If

            'Borderless
            If BorderlessWindow.ToString() = "True" Or BorderlessWindow.ToString() = "1" Then
                CheckBox_borderless.Checked = True
            Else
                CheckBox_borderless.Checked = False
            End If

            'Borderless
            If BorderlessWindow.ToString() = "True" Or BorderlessWindow.ToString() = "1" Then
                CheckBox_borderless.Checked = True
            Else
                CheckBox_borderless.Checked = False
            End If

            'FullScreen
            If FullScreen.ToString() = "True" Or FullScreen.ToString() = "1" Then
                CheckBox_fullscreen.Checked = True
            Else
                CheckBox_fullscreen.Checked = False
            End If

            'WideScreen
            If WideScreen.ToString() = "True" Or WideScreen.ToString() = "1" Then
                CheckBox_widescreen.Checked = True
            Else
                CheckBox_widescreen.Checked = False
            End If

            'WideBackground
            If WideBackground.ToString() = "True" Or WideBackground.ToString() = "1" Then
                CheckBox_widebg.Checked = True
            Else
                CheckBox_widebg.Checked = False
            End If

            'Stretch
            If Stretch.ToString() = "True" Or Stretch.ToString() = "1" Then
                CheckBox_stretch.Checked = True
            Else
                CheckBox_stretch.Checked = False
            End If

            'ShowFrameRate
            If ShowFrameRate.ToString() = "True" Or ShowFrameRate.ToString() = "1" Then
                CheckBox_showfrmerate.Checked = True
            Else
                CheckBox_showfrmerate.Checked = False
            End If

            'Throttle
            If Throttle.ToString() = "True" Or Throttle.ToString() = "1" Then
                CheckBox_throttle.Checked = True
            Else
                CheckBox_throttle.Checked = False
            End If

            'EmulateSound
            If EmulateSound.ToString() = "True" Or EmulateSound.ToString() = "1" Then
                CheckBox_emulatesound.Checked = True
            Else
                CheckBox_emulatesound.Checked = False
            End If

            'FlipStereo
            If FlipStereo.ToString() = "True" Or FlipStereo.ToString() = "1" Then
                CheckBox_flipstereo.Checked = True
            Else
                CheckBox_flipstereo.Checked = False
            End If

            'EmulateDSB
            If EmulateDSB.ToString() = "True" Or EmulateDSB.ToString() = "1" Then
                CheckBox_emuDSB.Checked = True
            Else
                CheckBox_emuDSB.Checked = False
            End If

            'LegacySoundDSP
            If LegacySoundDSP.ToString() = "True" Or LegacySoundDSP.ToString() = "1" Then
                CheckBox_legacyDSP.Checked = True
            Else
                CheckBox_legacyDSP.Checked = False
            End If

            'MusicVolume
            Label_Music.Text = MusicVolume.ToString()
            MusicBar.Value = CInt(MusicVolume.ToString())

            'MusicVolume
            Label_Sound.Text = SoundVolume.ToString()
            SoundBar.Value = CInt(SoundVolume.ToString())

            'Balance
            Label_Balance.Text = Balance.ToString()
            BalanceBar.Value = CInt(Balance.ToString())

            'RefreshRate
            Dim RR As String = RefreshRate.ToString
            If RR = "57.524158" Then
                CheckBox_TrueHz.Checked = True
            Else
                CheckBox_TrueHz.Checked = False
            End If
            Label_refreshrate.Text = RefreshRate.ToString()

            'true-ar
            If TrueAR.ToString() = "True" Or TrueAR.ToString() = "1" Then
                CheckBox_truear.Checked = True
            Else
                CheckBox_truear.Checked = False
            End If

            'PowerPCFrequency
            Dim PPC As String = PowerPCFrequency.ToString()
            If PPC = "0" Then
                PPC = "Auto"
            End If
            Label_PPC.Text = PPC
            PPC_Bar.Value = CInt(PowerPCFrequency.ToString())

            'Supersampling
            Label_SS.Text = Supersampling.ToString()
            SS_Bar.Value = CInt(Supersampling.ToString())

            'WindowsPosition
            Label_xPos.Text = WindowXPosition.ToString()
            Label_yPos.Text = WindowYPosition.ToString()

            'Resolution
            Label_xRes.Text = XResolution.ToString
            Label_yRes.Text = YResolution.ToString

            'HideCMD
            If HideCMD.ToString() = "True" Or HideCMD.ToString() = "1" Then
                CheckBox_hidecmd.Checked = True
            Else
                CheckBox_hidecmd.Checked = False
            End If
            'Debug("HideCMD" & HideCMD.ToString)

            'Dir
            Label_path.Text = Dir.ToString
            Roms_count(Dir.ToString)
            'Debug("Dir" & Dir.ToString)

            'Title
            TextBox_Title.Text = Title_SB.ToString

            'InputSystem
            ComboBox_input.Text = InputSystem.ToString
            'Crosshairs
            Select Case Crosshairs.ToString
                Case "0"
                    ComboBox_crosshair.Text = "Disable"
                Case "1"
                    ComboBox_crosshair.Text = "Player1"
                Case "2"
                    ComboBox_crosshair.Text = "Player2"
                Case "3"
                    ComboBox_crosshair.Text = "2Players"
            End Select

            'CrosshairStyle
            ComboBox_style.Text = CrosshairStyle.ToString

            'ForceFeedback
            If ForceFeedback.ToString() = "True" Or ForceFeedback.ToString() = "1" Then
                CheckBox18.Checked = True
            Else
                CheckBox18.Checked = False
            End If

            'NoWhiteFlash
            If NoWhiteFlash.ToString() = "True" Or NoWhiteFlash.ToString() = "1" Then
                CheckBox_nowhiteflash.Checked = True
            Else
                CheckBox_nowhiteflash.Checked = False
            End If

            'Outputs
            If Outputs.ToString() = "True" Or Outputs.ToString() = "1" Then
                CheckBox_outputs.Checked = True
            Else
                CheckBox_outputs.Checked = False
            End If

            'Network
            If Network.ToString() = "True" Or Network.ToString() = "1" Then
                CheckBox_network.Checked = True
            Else
                CheckBox_network.Checked = False
            End If

            'SimulateNet
            If SimulateNet.ToString() = "True" Or SimulateNet.ToString() = "1" Then
                CheckBox_simnetwork.Checked = True
            Else
                CheckBox_simnetwork.Checked = False
            End If

            'PortIn
            TextBox_Portin.Text = PortIn.ToString

            'PortOut
            TextBox_Portout.Text = PortOut.ToString

            'AddressOut
            TextBox_Addressout.Text = AddressOut.ToString

            'DirectInputConstForceLeftMax
            DConstLeft.Text = DirectInputConstForceLeftMax.ToString

            'DirectInputConstForceRightMax
            DConstRight.Text = DirectInputConstForceRightMax.ToString

            'DirectInputSelfCenterMax
            DCenter.Text = DirectInputSelfCenterMax.ToString

            'DirectInputFrictionMax
            DFriction.Text = DirectInputFrictionMax.ToString

            'DirectInputVibrateMax
            DViblate.Text = DirectInputVibrateMax.ToString

            'XInputConstForceThreshold
            XThreshold.Text = XInputConstForceThreshold.ToString

            'XInputConstForceMax
            XConst.Text = XInputConstForceMax.ToString

            'XInputVibrateMax
            XViblate.Text = XInputVibrateMax.ToString

            'Resolution
            ComboBox_resolution.Text = XResolution.ToString & "x" & YResolution.ToString

            Try
                Dim i As Integer = 0

                For Each s In System.Windows.Forms.Screen.AllScreens
                    'display device name
                    ScreenN(i) = s.DeviceName
                    'top left of display
                    Bx(i) = s.Bounds.X
                    By(i) = s.Bounds.Y
                    'Display size
                    Bw(i) = s.Bounds.Width
                    Label_wScreenRes.Text = CStr(s.Bounds.Width)
                    Bh(i) = s.Bounds.Height
                    Label_hScreenRes.Text = CStr(s.Bounds.Height)
                    'Debug(i & "::" & ScreenN(i))
                    i += 1
                Next
                Label_wScreenRes.Text = CStr(Screen.GetBounds(Me).Width)
                Label_hScreenRes.Text = CStr(Screen.GetBounds(Me).Height)
            Catch ex As Exception
                Label_wScreenRes.Text = 640
                Label_hScreenRes.Text = 480
            End Try



        Else
            MessageBox.Show("supermodel.ini not found.")
            Me.Close()
        End If
    End Sub

    'Where is the debug window? i hate it
    Public Sub Debug(S As String)
        Debugtext.AppendText(S & vbCrLf)
    End Sub


    Private Sub Button_ScreenPos_Click(sender As Object, e As EventArgs) Handles Button_screenpos.Click
        If My.Application.OpenForms("PosResWindow") IsNot Nothing Then

        Else
            If Integer.Parse(Label_wScreenRes.Text) < Integer.Parse(Label_xRes.Text) Or Integer.Parse(Label_hScreenRes.Text) < Integer.Parse(Label_yRes.Text) Then
                Dim result As DialogResult = MessageBox.Show("It's bigger than the screen size. Are you sure Lunch PosResWindow?",
                                             "confirmation",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Exclamation,
                                            MessageBoxDefaultButton.Button1)
                If result = DialogResult.No Then
                    Exit Sub
                End If
                Dim f As PosResWindow = New PosResWindow()
                f.StartPosition = FormStartPosition.CenterScreen
                If f.ShowDialog(Me) = DialogResult.OK Then
                End If
                f.Dispose()
            Else
                Dim f As PosResWindow = New PosResWindow()
                f.StartPosition = FormStartPosition.CenterScreen
                If f.ShowDialog(Me) = DialogResult.OK Then
                End If
                f.Dispose()
            End If
        End If
    End Sub

    Private Sub DataGridView1_SelectCellChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEnter
        uRoms = CStr(DataGridView1.CurrentRow.Cells(2).Value)
        Inputs = CStr(DataGridView1.CurrentRow.Cells(5).Value)
        PictureBox1.ImageLocation = "Snaps/" & uRoms & ".jpg"
        Last_SelectedRow = DataGridView1.CurrentRow.Index
    End Sub

    Private Sub DataGridView1_SelectCellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Console.WriteLine(e.RowIndex)
        If e.RowIndex <> -1 Then
            Last_SelectedItem = CStr(DataGridView1.CurrentCell.Value)
            Last_SelectedRow = DataGridView1.CurrentRow.Index
        End If

        'Debug(Last_SelectedRow)
    End Sub

    Private Sub PPC_Bar_Scroll(sender As Object, e As EventArgs) Handles PPC_Bar.Scroll
        If PPC_Bar.Value = 0 Then
            Label_PPC.Text = "Auto"
        Else
            Label_PPC.Text = CStr(PPC_Bar.Value)
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_resolution.SelectedIndexChanged
        Dim S_Select As String = CStr(ComboBox_resolution.SelectedItem)
        Dim S_Split() As String = Split(S_Select, "x")
        Label_xRes.Text = S_Split(0)
        Label_yRes.Text = S_Split(1)
    End Sub

    Private Sub Button_LoadRom_Click(sender As Object, e As EventArgs) Handles Button_loadrom.Click
        Load_Roms()
    End Sub
    Private Async Sub Load_Roms()
        If ShowFavoriteToolStripMenuItem.Text = "Show All" And Favorite_n = 0 Then
            MessageBox.Show("Boo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim flag As Boolean = False
        If ComboBox_input.SelectedItem = "rawinput" And Inputs = "analog_gun1" Then
            If My.Application.OpenForms("Gun") IsNot Nothing Then

            Else
                Dim f As Gun = New Gun()
                'f.Label_ConstLeft.Text = DConstLeft.Text
                'f.ConstLeftBar.Value = CInt(DConstLeft.Text)
                'f.Label_ConstRight.Text = DConstRight.Text
                'f.ConsRightBar.Value = CInt(DConstRight.Text)
                'f.Label_Center.Text = DCenter.Text
                'f.SelfBar.Value = CInt(DCenter.Text)
                'f.Label_Friction.Text = DFriction.Text
                'f.FrictionBar.Value = CInt(DFriction.Text)
                'f.Label_Viblate.Text = DViblate.Text
                'f.ViblateBar.Value = CInt(DViblate.Text)
                RawInput_hook.Text = "Disabled"
                RawInput_Enabled = False
                If (f.ShowDialog(Me) = DialogResult.OK) Then
                End If
                If (f.DialogResult = DialogResult.OK) Then
                    WriteGunIni()
                ElseIf (f.DialogResult = DialogResult.Cancel) Then
                    flag = True
                ElseIf (f.DialogResult = DialogResult.Ignore) Then
                    flag = False
                End If
                f.Dispose()
            End If

        End If

        If flag = True Then
            Exit Sub
        End If



        WriteIni()
        Dim ffb As String = ""
        Dim rec As String = ""
        Dim rep As String = ""
        Dim hide As String = ""
        If CheckBox_hidecmd.Checked Then
            If PonMi = True Then
                hide = "-hidecmd "
            End If
        End If
        If CheckBox18.Checked = True Then
            ffb = "-outputs=win "
        End If
        If REP_F Then
            Dim s As String = " Replays/" & ListBox1.SelectedItem.ToString
            uRoms = ListBox1.SelectedItem.ToString.Split("@"c)(0)
            rep = " -play " & s & " "
        End If
        If REC_F Then
            Dim dateTimeString As String = DateTime.Now.ToString("yyyyMMddHHmmss")
            Dim recFileName As String = "Replays/" & uRoms & "@" & dateTimeString & ".rec"
            Dim exeDir As String = Application.StartupPath
            Dim fullPath As String = IO.Path.Combine(exeDir, recFileName)
            IO.File.Create(fullPath).Close()
            Await getRecFiles()
            rec = " -record " & recFileName & " "
        End If

        Try
            Dim appPath As String = System.Windows.Forms.Application.StartupPath
            'Dim startInfo As New ProcessStartInfo(appPath & "/Supermodel.exe ", " """ & rep & " 0002.rec " & Label_path.Text & "/" & Roms & ".zip " & ffb & """ ")
            'Dim startInfo As New ProcessStartInfo(appPath & "/Supermodel.exe ", " """ & Label_path.Text & "/" & Roms & ".zip """)
            Dim startInfo As New ProcessStartInfo(appPath & "/Supermodel.exe ")
            startInfo.Arguments =
                        hide &
                        ffb &
                        rep &
                        rec &
                        """" & Label_path.Text & "/" & uRoms & ".zip """



            ' Console.WriteLine(" """ & rep & " 0002.rec " & Label_path.Text & "/" & Roms & ".zip " & ffb & """ ")
            '   Exit Sub
            startInfo.CreateNoWindow = CheckBox_hidecmd.Checked
            startInfo.UseShellExecute = False
            Process.Start(startInfo)
            loading.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        'End If

    End Sub


    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        If My.Application.OpenForms("About") IsNot Nothing Then
        Else
            Dim f As About = New About()
            If (f.ShowDialog(Me) = DialogResult.OK) Then
            End If
            f.Dispose()
        End If
    End Sub

    Private Sub MusicBar_Scroll(sender As Object, e As EventArgs) Handles MusicBar.Scroll
        Label_Music.Text = CStr(MusicBar.Value)
    End Sub

    Private Sub BalanceBar_Scroll(sender As Object, e As EventArgs) Handles BalanceBar.Scroll
        Label_Balance.Text = CStr(BalanceBar.Value)
    End Sub

    Private Sub SoundBar_Scroll(sender As Object, e As EventArgs) Handles SoundBar.Scroll
        Label_Sound.Text = CStr(SoundBar.Value)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim appPath As String = System.Windows.Forms.Application.StartupPath
        Process.Start(appPath & "/Supermodel.exe ", " -config-inputs")
    End Sub

    Private Sub Button_Folder_Click(sender As Object, e As EventArgs) Handles Button_folder.Click
        Dim fbd As New FolderBrowserDialog
        fbd.Description = "Select Roms folder."
        fbd.RootFolder = Environment.SpecialFolder.Desktop
        fbd.SelectedPath = Label_path.Text
        fbd.ShowNewFolderButton = True
        If fbd.ShowDialog(Me) = DialogResult.OK Then
            Label_path.Text = fbd.SelectedPath
            Roms_count(fbd.SelectedPath)
        End If
    End Sub


    Private Sub Roms_count(Dir As String)
        Dir &= "/"
        Try
            If DT_Roms.Rows.Count > 0 Then
                DT_Roms.Rows.Clear()
            End If
            Dim Roms_count As Integer = 0
            Dim FileCount As Integer = Directory.GetFiles(Dir, "*.zip", SearchOption.TopDirectoryOnly).Length
            If FileCount > 0 Then
                Dim files As IEnumerable(Of String) = System.IO.Directory.EnumerateFiles(Dir, "*.zip", System.IO.SearchOption.TopDirectoryOnly)
                'ファイルを列挙する

                For Each f As String In files
                    Dim f_split() As String
                    f_split = Split(f, "/")
                    Dim fl As Integer = f_split.Length - 1
                    Dim f_replace As String = f_split(fl).Replace(".zip", "")
                    DT_Roms.Rows.Add(f_replace)
                Next

                For i As Integer = 0 To GameData.Rows.Count - 1
                    GameData.Rows(i).Item("A-E") = " "
                Next



                Dim Roms_bin As String

                For i As Integer = 0 To GameData.Rows.Count - 1
                    Roms_bin = GameData.Rows(i).Item("Roms").ToString
                    For j As Integer = 0 To FileCount - 1
                        If Roms_bin = DT_Roms.Rows(j).Item(0).ToString Then
                            GameData.Rows(i).Item("A-E") = "o"
                            Roms_count += 1
                            Exit For
                        End If
                    Next
                Next
            Else
                For i As Integer = 0 To GameData.Rows.Count - 1
                    GameData.Rows(i).Item("A-E") = " "
                Next
            End If
            DataGridView1.DataSource = GameData
            Label_Roms.Text = Roms_count & " rom(s) available."
            Label_listed.Text = GameData.Rows.Count & " game(s) listed." 'DataGridView1.CurrentRow.Index + 1 & " / " &
        Catch ex As Exception

        End Try

    End Sub
    Private Sub TextBox1and2_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox_Portin.KeyPress, TextBox_Portout.KeyPress
        If (e.KeyChar < "0"c OrElse "9"c < e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBox3_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox_Addressout.KeyPress
        If (e.KeyChar < "0"c OrElse "9"c < e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back AndAlso e.KeyChar <> "."c Then
            e.Handled = True
        End If
    End Sub



    Private Sub Button11_Click(sender As Object, e As EventArgs)
        Dim result As DialogResult = MessageBox.Show("Do you want to overwrite the ini file?",
                                             "confirmation",
                                             MessageBoxButtons.OKCancel,
                                             MessageBoxIcon.Exclamation,
                                            MessageBoxDefaultButton.Button2)
        If result = DialogResult.OK Then
            WriteIni()
        End If
    End Sub

    Private Sub WriteGunIni()
        Dim iniFileName As New StringBuilder(300)
        iniFileName.Append("Config/Supermodel.ini")
        Dim Section As String = " Global "
        WritePrivateProfileString(Section, "InputAnalogJoyX", Label39.Text & "_XAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogJoyY", Label39.Text & "_YAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogJoyTrigger", Label39.Text & "_LEFT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogJoyEvent", Label39.Text & "_RIGHT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogJoyEvent2", Label39.Text & "_MIDDLE_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputGunX", Label39.Text & "_XAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputGunY", Label39.Text & "_YAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputTrigger", Label39.Text & "_LEFT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputOffscreen", Label39.Text & "_RIGHT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogGunX", Label39.Text & "_XAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogGunY", Label39.Text & "_YAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogTriggerLeft", Label39.Text & "_LEFT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogTriggerRight", Label39.Text & "_RIGHT_BUTTON", iniFileName)

        WritePrivateProfileString(Section, "InputGunX2", Label40.Text & "_XAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputGunY2", Label40.Text & "_YAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputTrigger2", Label40.Text & "_LEFT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputOffscreen2", Label40.Text & "_RIGHT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogGunX2", Label40.Text & "_XAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogGunY2", Label40.Text & "_YAXIS", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogTriggerLeft2", Label40.Text & "_LEFT_BUTTON", iniFileName)
        WritePrivateProfileString(Section, "InputAnalogTriggerRight2", Label40.Text & "_RIGHT_BUTTON", iniFileName)
    End Sub


    Private Sub WriteIni()
        Dim iniFileName As New StringBuilder(300)
        iniFileName.Append("Config/Supermodel.ini")
        Dim Section As String = " Global "
        WritePrivateProfileString(Section, "ScanlineStrength", TrackBar1.Value, iniFileName)
        WritePrivateProfileString(Section, "BarrelStrength", TrackBar2.Value, iniFileName)
        WritePrivateProfileString(Section, "RefreshRate", Label_refreshrate.Text, iniFileName)
        WritePrivateProfileString(Section, "XResolution", Label_xRes.Text, iniFileName)
        WritePrivateProfileString(Section, "YResolution", Label_yRes.Text, iniFileName)
        WritePrivateProfileString(Section, "WindowXPosition", Label_xPos.Text, iniFileName)
        WritePrivateProfileString(Section, "WindowYPosition", Label_yPos.Text, iniFileName)
        WritePrivateProfileString(Section, "BorderlessWindow", CheckBox_borderless.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "New3DEngine", RadioButton_new3d.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "QuadRendering", CheckBox_quadrender.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "WideScreen", CheckBox_widescreen.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "Stretch", CheckBox_stretch.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "WideBackground", CheckBox_widebg.Checked.ToString, iniFileName)

        WritePrivateProfileString(Section, "Crosshairs", CStr(ComboBox_crosshair.SelectedIndex), iniFileName)

        WritePrivateProfileString(Section, "GPUMultiThreaded", CheckBox_gpumulti.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "MultiThreaded", CheckBox_multishread.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "MultiTexture", CheckBox_multitexture.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "VSync", CheckBox_vsync.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "FullScreen", CheckBox_fullscreen.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "Throttle", CheckBox_throttle.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "ShowFrameRate", CheckBox_showfrmerate.Checked.ToString, iniFileName)
        If Label_PPC.Text = "Auto" Then
            WritePrivateProfileString(Section, "PowerPCFrequency", "0", iniFileName)
        Else
            WritePrivateProfileString(Section, "PowerPCFrequency", Label_PPC.Text, iniFileName)
        End If
        If RadioButton_new3d.Checked = True Then
            WritePrivateProfileString(Section, "Supersampling", Label_SS.Text, iniFileName)
            WritePrivateProfileString(Section, "CRTcolors", ComboBox1.SelectedIndex.ToString, iniFileName)
        Else
            WritePrivateProfileString(Section, "Supersampling", "1", iniFileName)
            WritePrivateProfileString(Section, "CRTcolors", "0", iniFileName)
        End If

        WritePrivateProfileString(Section, "UpscaleMode ", ComboBox2.SelectedIndex.ToString, iniFileName)

        WritePrivateProfileString(Section, "EmulateSound", CheckBox_emulatesound.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "EmulateDSB", CheckBox_emuDSB.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "FlipStereo", CheckBox_flipstereo.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "LegacySoundDSP", CheckBox_legacyDSP.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "MusicVolume", Label_Music.Text, iniFileName)
        WritePrivateProfileString(Section, "SoundVolume", Label_Sound.Text, iniFileName)
        WritePrivateProfileString(Section, "Balance", Label_Balance.Text, iniFileName)

        WritePrivateProfileString(Section, "ForceFeedback", CheckBox18.Checked.ToString, iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Outputs", CheckBox_outputs.Checked.ToString, iniFileName)

        WritePrivateProfileString(Section, "Network", CheckBox_network.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "SimulateNet", CheckBox_simnetwork.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "PortIn", TextBox_Portin.Text, iniFileName)
        WritePrivateProfileString(Section, "PortOut", TextBox_Portout.Text, iniFileName)
        WritePrivateProfileString(Section, "AddressOut", TextBox_Addressout.Text, iniFileName)

        WritePrivateProfileString(Section, "InputSystem", CStr(ComboBox_input.SelectedItem), iniFileName)
        WritePrivateProfileString(Section, "HideCMD", CheckBox_hidecmd.Checked.ToString, iniFileName)
        'WritePrivateProfileString(" Supermodel3 UI ", "HideCMD", CheckBox_hidecmd.Checked.ToString, iniFileName)
        WritePrivateProfileString(Section, "Dir", Label_path.Text, iniFileName)
        'WritePrivateProfileString(" Supermodel3 UI ", "Dir", Label_path.Text, iniFileName)
        If TextBox_Title.Text = "" Then
            TextBox_Title.Text = "Supermodel - PonMi"
        End If
        WritePrivateProfileString(Section, "Title", TextBox_Title.Text, iniFileName)
        WritePrivateProfileString(Section, "true-ar", CheckBox_truear.Checked.ToString, iniFileName)

        WritePrivateProfileString(" Supermodel3 UI ", "Columns0Width", CStr(DataGridView1.Columns(0).Width), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns1Width", CStr(DataGridView1.Columns(1).Width), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns2Width", CStr(DataGridView1.Columns(2).Width), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns3Width", CStr(DataGridView1.Columns(3).Width), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns4Width", CStr(DataGridView1.Columns(4).Width), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns5Width", CStr(DataGridView1.Columns(5).Width), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns6Width", CStr(DataGridView1.Columns(6).Width), iniFileName)

        WritePrivateProfileString(" Supermodel3 UI ", "Columns0Sort", CStr(C0_Sort_F), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns1Sort", CStr(C1_Sort_F), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns2Sort", CStr(C2_Sort_F), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns3Sort", CStr(C3_Sort_F), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns4Sort", CStr(C4_Sort_F), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns5Sort", CStr(C5_Sort_F), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Columns6Sort", CStr(C6_Sort_F), iniFileName)

        WritePrivateProfileString(" Supermodel3 UI ", "LastSort", CStr(Last_Sort), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "LastSelectedRow", CStr(Last_SelectedRow), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "FontSize", CStr(FontSize_bin), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Resolution_index", CStr(ComboBox_resolution.SelectedIndex), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "BackColor_R", CStr(Bgcolor_R), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "BackColor_G", CStr(Bgcolor_G), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "BackColor_B", CStr(Bgcolor_B), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "ForeColor", Forecolor_s, iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Scanline", CStr(Scanline_Enabled), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Gamepad", CStr(Surround1.Enabled), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Urami", CStr(Nya.ToString), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Opacity", CStr(Opacity_D), iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "SS", CheckBox_ss.Checked.ToString, iniFileName)
        WritePrivateProfileString(" Supermodel3 UI ", "Favorite", ShowFavoriteToolStripMenuItem.Text.ToString, iniFileName)

        WritePrivateProfileString(Section, "DirectInputConstForceLeftMax", DConstLeft.Text, iniFileName)
        WritePrivateProfileString(Section, "DirectInputConstForceRightMax", DConstRight.Text, iniFileName)
        WritePrivateProfileString(Section, "DirectInputSelfCenterMax", DCenter.Text, iniFileName)
        WritePrivateProfileString(Section, "DirectInputFrictionMax", DFriction.Text, iniFileName)
        WritePrivateProfileString(Section, "DirectInputVibrateMax", DViblate.Text, iniFileName)

        WritePrivateProfileString(Section, "XInputConstForceThreshold", XThreshold.Text, iniFileName)
        WritePrivateProfileString(Section, "XInputConstForceMax", XConst.Text, iniFileName)
        WritePrivateProfileString(Section, "XInputVibrateMax", XViblate.Text, iniFileName)

        WritePrivateProfileString(Section, "CrosshairStyle", CStr(ComboBox_style.SelectedItem), iniFileName)
        WritePrivateProfileString(Section, "NoWhiteFlash", CStr(CheckBox_nowhiteflash.Checked.ToString), iniFileName)
    End Sub

    Private Sub Me_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If _activeVideoForm IsNot Nothing Then
            Try
                _activeVideoForm.Close()
            Catch
            End Try
        End If
        _hostsSubscription?.Dispose()
        If IgnoreClose = False Then
            Try
                WriteIni()
            Catch

            End Try
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If My.Application.OpenForms("DinputForce") IsNot Nothing Then

        Else
            Dim f As DinputForce = New DinputForce()
            f.Label_ConstLeft.Text = DConstLeft.Text
            f.ConstLeftBar.Value = CInt(DConstLeft.Text)
            f.Label_ConstRight.Text = DConstRight.Text
            f.ConsRightBar.Value = CInt(DConstRight.Text)
            f.Label_Center.Text = DCenter.Text
            f.SelfBar.Value = CInt(DCenter.Text)
            f.Label_Friction.Text = DFriction.Text
            f.FrictionBar.Value = CInt(DFriction.Text)
            f.Label_Viblate.Text = DViblate.Text
            f.ViblateBar.Value = CInt(DViblate.Text)
            If (f.ShowDialog(Me) = DialogResult.OK) Then
            End If
            f.Dispose()
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If My.Application.OpenForms("XinputForce") IsNot Nothing Then

        Else
            Dim f As XinputForce = New XinputForce()
            f.Label_XThreshold.Text = XThreshold.Text
            f.ThresholdBar.Value = CInt(XThreshold.Text)
            f.Label_XConstMax.Text = XConst.Text
            f.ConstMaxBar.Value = CInt(XConst.Text)
            f.Label_XViblate.Text = XViblate.Text
            f.ViblateBar.Value = CInt(XViblate.Text)

            If (f.ShowDialog(Me) = DialogResult.OK) Then
            End If
            f.Dispose()
        End If
    End Sub
    Private Sub DataGridView1_HeaderClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        If e.RowIndex < 0 Then
            Dim N As Integer = e.ColumnIndex
            Last_Sort = N
            Select Case N
                Case 0
                    If C0_Sort_F = False Then
                        DataGridView1.Sort(DataGridView1.Columns(0), System.ComponentModel.ListSortDirection.Ascending)
                        GameData.DefaultView.Sort = "Games ASC"
                    Else
                        DataGridView1.Sort(DataGridView1.Columns(0), System.ComponentModel.ListSortDirection.Descending)
                        GameData.DefaultView.Sort = "Games DESC"
                    End If
                    C0_Sort_F = Not C0_Sort_F
                    Last_Sort = 0
                Case 1
                    If C1_Sort_F = False Then
                        DataGridView1.Sort(DataGridView1.Columns(1), System.ComponentModel.ListSortDirection.Ascending)
                        GameData.DefaultView.Sort = "Version ASC"
                    Else
                        DataGridView1.Sort(DataGridView1.Columns(1), System.ComponentModel.ListSortDirection.Descending)
                        GameData.DefaultView.Sort = "Version DESC"
                    End If
                    C1_Sort_F = Not C1_Sort_F
                    Last_Sort = 1
                Case 2
                    If C2_Sort_F = False Then
                        DataGridView1.Sort(DataGridView1.Columns(2), System.ComponentModel.ListSortDirection.Ascending)
                        GameData.DefaultView.Sort = "Roms ASC"
                    Else
                        DataGridView1.Sort(DataGridView1.Columns(2), System.ComponentModel.ListSortDirection.Descending)
                        GameData.DefaultView.Sort = "Roms DESC"
                    End If
                    C2_Sort_F = Not C2_Sort_F
                    Last_Sort = 2
                Case 3
                    If C3_Sort_F = False Then
                        DataGridView1.Sort(DataGridView1.Columns(3), System.ComponentModel.ListSortDirection.Ascending)
                        GameData.DefaultView.Sort = "Step ASC"
                    Else
                        DataGridView1.Sort(DataGridView1.Columns(3), System.ComponentModel.ListSortDirection.Descending)
                        GameData.DefaultView.Sort = "Step DESC"
                    End If
                    Last_Sort = 3
                    C3_Sort_F = Not C3_Sort_F
                Case 4
                    If C4_Sort_F = False Then
                        DataGridView1.Sort(DataGridView1.Columns(4), System.ComponentModel.ListSortDirection.Ascending)
                        GameData.DefaultView.Sort = "A-E ASC"
                    Else
                        DataGridView1.Sort(DataGridView1.Columns(4), System.ComponentModel.ListSortDirection.Descending)
                        GameData.DefaultView.Sort = "A-E DESC"
                    End If
                    Last_Sort = 4
                    C4_Sort_F = Not C4_Sort_F
                Case 5
                    If C5_Sort_F = False Then
                        DataGridView1.Sort(DataGridView1.Columns(5), System.ComponentModel.ListSortDirection.Ascending)
                        GameData.DefaultView.Sort = "Inputs ASC"
                    Else
                        DataGridView1.Sort(DataGridView1.Columns(5), System.ComponentModel.ListSortDirection.Descending)
                        GameData.DefaultView.Sort = "Inputs DESC"
                    End If
                    Last_Sort = 5
                    C5_Sort_F = Not C5_Sort_F
                Case 6
                    SortByPlatform()
                Case Else
            End Select
            UpdateDataGridView()
        End If

    End Sub


    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentDoubleClick
        'Console.WriteLine(e.RowIndex)
        If e.RowIndex >= 0 Then
            uRoms = CStr(DataGridView1.CurrentRow.Cells(2).Value)
            Inputs = CStr(DataGridView1.CurrentRow.Cells(5).Value)
            PictureBox1.ImageLocation = "Snaps/" & uRoms & ".jpg"
            Load_Roms()
        End If
    End Sub

    Private Sub CheckBox_TrueHz_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_TrueHz.CheckedChanged
        If CheckBox_TrueHz.Checked = False Then
            Label_refreshrate.Text = "60"
        Else
            Label_refreshrate.Text = "57.524158"
        End If
    End Sub

    Private Sub Get_Local_IPAddress(sender As Object, e As EventArgs) Handles Button_Get_Local_IPAddress.Click
        Dim hostname As String = Dns.GetHostName()
        Dim adrList As IPAddress() = Dns.GetHostAddresses(hostname)
        Dim adrLength = adrList.Count - 1
        Label_Local_IPaddress.Text = adrList(adrLength).ToString()
    End Sub

    Private Function Get_Global_IPaddress() As String
        Try
            Dim cmd As New System.Diagnostics.Process()
            cmd.StartInfo.FileName = System.Environment.GetEnvironmentVariable("ComSpec")
            cmd.StartInfo.UseShellExecute = False
            cmd.StartInfo.RedirectStandardOutput = True
            cmd.StartInfo.RedirectStandardInput = False
            cmd.StartInfo.CreateNoWindow = True
            cmd.StartInfo.Arguments = "/c curl inet-ip.info/ip"
            cmd.Start()
            Dim results As String = cmd.StandardOutput.ReadToEnd()
            cmd.WaitForExit()
            cmd.Close()
            Return results '.Trim() ※1
        Catch ex As Exception
            Return String.Empty
        End Try
    End Function

    Private Sub Header0_Click(sender As Object, e As EventArgs) Handles Header0.Click
        If C0_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(0), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "Games ASC"
            C0_Sort_F = True
        Else
            DataGridView1.Sort(DataGridView1.Columns(0), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "Games DESC"
            C0_Sort_F = False
        End If
        Last_Sort = 0
    End Sub
    Private Sub Header1_Click(sender As Object, e As EventArgs) Handles Header1.Click
        DataGridView1.ClearSelection()
        If C1_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(1), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "Version ASC"
            C1_Sort_F = True
        Else
            DataGridView1.Sort(DataGridView1.Columns(1), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "Version DESC"
            C1_Sort_F = False
        End If
        Last_Sort = 1

    End Sub
    Private Sub Header2_Click(sender As Object, e As EventArgs) Handles Header2.Click
        If C2_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(2), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "Roms ASC"
            C2_Sort_F = True
        Else
            DataGridView1.Sort(DataGridView1.Columns(2), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "Roms DESC"
            C2_Sort_F = False
        End If
        Last_Sort = 2
    End Sub
    Private Sub Header3_Click(sender As Object, e As EventArgs) Handles Header3.Click
        If C3_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(3), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "Step ASC"
            C3_Sort_F = True
        Else
            DataGridView1.Sort(DataGridView1.Columns(3), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "Step DESC"
            C3_Sort_F = False
        End If
        Last_Sort = 3
    End Sub

    Private Sub Header4_Click(sender As Object, e As EventArgs) Handles Header4.Click
        If C4_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(4), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "A-E ASC"
            C4_Sort_F = True
        Else
            DataGridView1.Sort(DataGridView1.Columns(4), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "A-E DESC"
            C4_Sort_F = False
        End If
        Last_Sort = 4
    End Sub

    ' Platform列の並べ替え(他の列のHeaderボタンと同じ動き)
    Private Sub SortByPlatform()
        If C6_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(6), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "Platform ASC"
        Else
            DataGridView1.Sort(DataGridView1.Columns(6), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "Platform DESC"
        End If
        C6_Sort_F = Not C6_Sort_F
        Last_Sort = 6
    End Sub

    Private Sub Header5_Click(sender As Object, e As EventArgs) Handles Header5.Click
        If C5_Sort_F = False Then
            DataGridView1.Sort(DataGridView1.Columns(5), System.ComponentModel.ListSortDirection.Ascending)
            GameData.DefaultView.Sort = "Inputs ASC"
            C5_Sort_F = True
        Else
            DataGridView1.Sort(DataGridView1.Columns(5), System.ComponentModel.ListSortDirection.Descending)
            GameData.DefaultView.Sort = "Inputs DESC"
            C5_Sort_F = False
        End If
        Last_Sort = 5
    End Sub

    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem8.Click
        FontSize_bin = 8
        GetAllControls(Me, Integer.Parse(CStr(FontSize_bin)))
    End Sub

    Private Sub ToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem10.Click
        FontSize_bin = 10
        GetAllControls(Me, Integer.Parse(CStr(FontSize_bin)))
    End Sub



    Private Sub GetAllControls(ByVal control As Control, size As Integer)
        If control.HasChildren Then
            For Each childControl As Control In control.Controls
                GetAllControls(childControl, size)
                childControl.Font = New Font("Cascadia Code", size, FontStyle.Regular)
            Next childControl
        End If
    End Sub

    Private Sub BGColorToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Dim cd As New ColorDialog()
        cd.Color = Me.BackColor
        cd.AllowFullOpen = True
        cd.SolidColorOnly = False
        If cd.ShowDialog() = DialogResult.OK Then
            Me.BackColor = cd.Color
            Label_path.BackColor = cd.Color
            Bgcolor_R = CInt(cd.Color.R.ToString)
            Bgcolor_G = CInt(cd.Color.G.ToString)
            Bgcolor_B = CInt(cd.Color.B.ToString)
        End If
    End Sub

    'Private Sub WhiteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WhiteToolStripMenuItem.Click
    '    Dim c As Object
    '    For Each c In Controls
    '        If TypeOf c Is IButtonControl Or TypeOf c Is MenuStrip Or TypeOf c Is TextBoxBase Then
    '            c.ForeColor = Color.Black
    '        Else
    '            c.ForeColor = Color.White
    '        End If
    '    Next
    '    For Each c In Panel8.Controls
    '        c.ForeColor = Color.White
    '        If TypeOf c Is IButtonControl Then
    '            c.ForeColor = Color.Black
    '        Else
    '            c.ForeColor = Color.White
    '        End If

    '    Next
    '    For Each c In TabControl1.Controls
    '        c.ForeColor = Color.White
    '        If TypeOf c Is ButtonBase Then
    '            c.ForeColor = Color.Black
    '        End If
    '        If c.name = "CheckBox18" Or c.name = "CheckBox_outputs" Then
    '            c.ForeColor = Color.White
    '        End If

    '        If c.name = "ComboBox_input" Then
    '            c.Forecolor = Color.Black
    '        End If
    '    Next
    '    'For Each c In Panel_Network.Controls
    '    '    c.ForeColor = Color.White
    '    '    If TypeOf c Is IButtonControl Then
    '    '        c.ForeColor = Color.Black
    '    '    Else
    '    '        c.ForeColor = Color.White
    '    '    End If
    '    'Next
    '    'For Each c In Panel_ponmi.Controls
    '    '    c.ForeColor = Color.White
    '    '    If TypeOf c Is IButtonControl Then
    '    '        c.ForeColor = Color.Black
    '    '    Else
    '    '        c.ForeColor = Color.White
    '    '    End If
    '    'Next
    '    Pub_Forecolor_s = Color.White
    '    Forecolor_s = "White"
    'End Sub

    'Private Sub BlackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BlackToolStripMenuItem.Click
    '    Dim c As Object
    '    For Each c In Me.Controls
    '        If TypeOf c Is DataGridView Then
    '            c.ForeColor = Color.White
    '        Else
    '            c.ForeColor = Color.Black
    '        End If
    '    Next
    '    For Each c In Panel_Video.Controls
    '        c.ForeColor = Color.Black
    '    Next
    '    For Each c In Panel_Sound.Controls
    '        c.ForeColor = Color.Black
    '    Next
    '    For Each c In Panel_Input.Controls
    '        c.ForeColor = Color.Black
    '    Next
    '    For Each c In Panel_Network.Controls
    '        c.ForeColor = Color.Black
    '        If TypeOf c Is TextBoxBase Then
    '            c.ForeColor = Color.White
    '        End If
    '    Next
    '    For Each c In Panel_ponmi.Controls
    '        c.ForeColor = Color.Black
    '    Next
    '    Pub_Forecolor_s = Color.Black
    '    Forecolor_s = "Black"
    'End Sub

    'Private Sub DefoultToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DefoultToolStripMenuItem.Click
    '    Bgcolor_R = 147
    '    Bgcolor_G = 0
    '    Bgcolor_B = 80
    '    Me.BackColor = Color.FromArgb(255, Bgcolor_R, Bgcolor_G, Bgcolor_B)
    '    Label_path.BackColor = Color.FromArgb(255, Bgcolor_R, Bgcolor_G, Bgcolor_B)
    '    WhiteToolStripMenuItem.PerformClick()
    'End Sub



    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        System.Diagnostics.Process.Start("https://github.com/BackPonBeauty/Supermodel3-PonMi?tab=readme-ov-file#ponmi")
    End Sub

    Private Sub Surround1_Tick(sender As Object, e As EventArgs) Handles Surround1.Tick
        SurroundingSub1()
    End Sub
    Private Sub Surround2_Tick(sender As Object, e As EventArgs) Handles Surround2.Tick
        SurroundingSub2()
    End Sub

    Sub Sounds(Rnd As String, leng As Integer)
        brdy = 1
        Timer3.Enabled = False
        Dim cmd As String
        cmd = "stop " + mysound
        mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        cmd = "close " + mysound
        mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        'Dim Rnd As String = "up"
        'Dim leng As Integer = 200
        Dim sond As String = "sound/" & Rnd & ".mp3"
        Dim fileNames As String = sond
        cmd = "open """ + fileNames + """ type mpegvideo alias " + mysound

        If mciSendString(cmd, Nothing, 0, IntPtr.Zero) <> 0 Then
            Return
        End If
        cmd = "play " + mysound
        mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        Timer3.Interval = leng
        Timer3.Enabled = True
    End Sub


    Dim Center_i As Integer = 0
    Dim lever32 As Integer
    Dim Button32_1 As Integer
    Dim Button32_2 As Integer
    Dim Button32_3 As Integer
    Dim rec_i As Integer = 0
    Public Sub SurroundingSub1()
        'Me.SuspendLayout()
        'rec_i += 1
        Dim controller = New SharpDX.XInput.Controller(SharpDX.XInput.UserIndex.One)
        If controller.IsConnected Then
            Dim state = controller.GetState()
            Dim a = state.Gamepad.Buttons
            If Rec Then
                Dim OneItem As New ListInfo
                OneItem.Lever_s = a

                List_Rec.Add(OneItem)
                Exit Sub
            End If

            Dim n As String = Convert.ToString((a), 2).PadLeft(16, CChar("0"))

            Dim lever As String = Strings.Right(n, 4)
            Dim n1 = "0"
            Dim n2 = "0"
            Dim n3 = "0"
            Dim n4 = "0"
            'Dim x = state.Gamepad.LeftThumbX
            'Dim y = state.Gamepad.LeftThumbY

            'If (y <> Center_i Or x <> Center_i) And lever = "0000" Then
            '    If y > Center_i * -1 Then
            '        n1 = "1"
            '    End If
            '    If y < Center_i Then
            '        n2 = "1"
            '    End If
            '    If x < Center_i Then
            '        n3 = "1"
            '    End If
            '    If x > Center_i * -1 Then
            '        n4 = "1"
            '    End If
            '    lever = n4 & n3 & n2 & n1
            'End If

            joybox1.Image = CType(My.Resources.ResourceManager.GetObject("_" & lever.ToString), Image)

            If lever = "0001" Then
                If brdy = 0 Then
                    Sounds("up", 200)
                End If
            End If
            If lever = "0010" Then
                If brdy = 0 Then
                    Sounds("down", 300)
                End If
            End If
            If lever = "0100" Then
                If brdy = 0 Then
                    Sounds("left", 300)
                End If
            End If
            If lever = "1000" Then
                If brdy = 0 Then
                    Sounds("right", 250)
                End If
            End If




            'Shift
            Dim ss As String = n.Substring(3, 1)
            If ss = "0" Then
                shiftbox1.Image = Nothing

            Else
                shiftbox1.Image = My.Resources.sd
                If brdy = 0 Then
                    Sounds("chu", 300)
                End If
            End If


            'Beat
            Dim bb As String = n.Substring(1, 1)
            If bb = "0" Then
                beatbox1.Image = Nothing

            Else
                beatbox1.Image = My.Resources.bd
                If brdy = 0 Then
                    Sounds("chu", 300)
                End If
            End If

            'Charge
            Dim cc As String = n.Substring(0, 1)
            If cc = "0" Then
                chargebox1.Image = Nothing

            Else
                chargebox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("nya", 200)
                End If
            End If


            'Jump
            Dim jj As String = n.Substring(6, 1)
            If jj = "0" Then
                jumpbox1.Image = Nothing

            Else
                jumpbox1.Image = My.Resources.jd
                If brdy = 0 Then
                    Sounds("one", 200)
                End If
            End If


            'Start
            Dim st As String = n.Substring(11, 1)
            If st = "0" Then
                Startbox1.Image = Nothing

            Else
                Startbox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("suzuki", 400)
                End If
            End If

            'Home
            Dim hm As String = n.Substring(10, 1)
            If hm = "0" Then
                Homebox1.Image = Nothing

            Else
                Homebox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("tanaka", 400)
                End If
            End If

            'B
            Dim b As String = n.Substring(2, 1)
            If b = "0" Then
                Bbox1.Image = Nothing

            Else
                Bbox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("nya", 200)
                End If
            End If

            'L_Sholder
            Dim ls As String = n.Substring(7, 1)
            If ls = "0" Then
                LSbox1.Image = Nothing

            Else
                LSbox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("one", 200)
                End If
            End If

            'RSB
            Dim rsb As String = n.Substring(8, 1)
            If rsb = "0" Then
                Rbox1.Image = Nothing

            Else
                Rbox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("suzuki", 400)
                End If
            End If

            'LSB
            Dim lsb As String = n.Substring(9, 1)
            If lsb = "0" Then
                Lbox1.Image = Nothing

            Else
                Lbox1.Image = My.Resources.cd
                If brdy = 0 Then
                    Sounds("tanaka", 400)
                End If
            End If
            'Dim rrr As String = n.Substring(9, 1)
            'If rrr = "1" And Rec = False Then
            '    Me.WindowState = FormWindowState.Minimized
            '    List_Rec.Clear()
            '    Button13.Text = "REC"
            '    Button13.ForeColor = Color.Red
            'End If
            'Dim sss As String = n.Substring(8, 1)
            'If sss = "1" And Rec = True Then
            '    Rec = False
            '    Button13.Text = "STOP"
            '    Button13.ForeColor = Color.Blue
            '    Me.WindowState = FormWindowState.Normal

            'End If

        Else
            joybox1.Image = Nothing
        End If
        'Me.ResumeLayout(True)
    End Sub

    Private Sub SurroundingSub2()
        Me.SuspendLayout()
        Dim controller = New SharpDX.XInput.Controller(SharpDX.XInput.UserIndex.Two)
        If controller.IsConnected Then
            Dim state = controller.GetState()
            Dim a = state.Gamepad.Buttons

            Dim n As String = Convert.ToString((a), 2).PadLeft(16, CChar("0"))

            Dim lever As String = Strings.Right(n, 4)
            Dim n1 = "0"
            Dim n2 = "0"
            Dim n3 = "0"
            Dim n4 = "0"
            Dim x = state.Gamepad.LeftThumbX
            Dim y = state.Gamepad.LeftThumbY

            If (y <> Center_i Or x <> Center_i) And lever = "0000" Then
                If y > Center_i Then
                    n1 = "1"
                End If
                If y < Center_i Then
                    n2 = "1"
                End If
                If x < Center_i Then
                    n3 = "1"
                End If
                If x > Center_i Then
                    n4 = "1"
                End If
                lever = n4 & n3 & n2 & n1
            End If

            joybox2.Image = CType(My.Resources.ResourceManager.GetObject("_" & lever.ToString), Image)

            'Shift
            Dim ss As String = n.Substring(3, 1)
            If ss = "0" Then
                shiftbox2.Image = Nothing

            Else
                shiftbox2.Image = My.Resources.sd

            End If


            'Beat
            Dim bb As String = n.Substring(1, 1)
            If bb = "0" Then
                beatbox2.Image = Nothing

            Else
                beatbox2.Image = My.Resources.bd

            End If

            'Charge
            Dim cc As String = n.Substring(0, 1)
            If cc = "0" Then
                chargebox2.Image = Nothing

            Else
                chargebox2.Image = My.Resources.cd

            End If


            'Jump
            Dim jj As String = n.Substring(6, 1)
            If jj = "0" Then
                jumpbox2.Image = Nothing

            Else
                jumpbox2.Image = My.Resources.jd

            End If


            'Start
            Dim st As String = n.Substring(11, 1)
            If st = "0" Then
                Startbox2.Image = Nothing

            Else
                Startbox2.Image = My.Resources.cd

            End If

            'Home
            Dim hm As String = n.Substring(10, 1)
            If hm = "0" Then
                Homebox2.Image = Nothing

            Else
                Homebox2.Image = My.Resources.cd

            End If

            'B
            Dim b As String = n.Substring(2, 1)
            If b = "0" Then
                Bbox2.Image = Nothing

            Else
                Bbox2.Image = My.Resources.cd

            End If

            'L_Sholder
            Dim ls As String = n.Substring(7, 1)
            If ls = "0" Then
                LSbox2.Image = Nothing

            Else
                LSbox2.Image = My.Resources.cd

            End If

            'RSB
            Dim rsb As String = n.Substring(8, 1)
            If rsb = "0" Then
                Rbox2.Image = Nothing

            Else
                Rbox2.Image = My.Resources.cd
            End If

            'LSB
            Dim lsb As String = n.Substring(9, 1)
            If lsb = "0" Then
                Lbox2.Image = Nothing

            Else
                Lbox2.Image = My.Resources.cd
            End If

        Else
            joybox2.Image = Nothing
        End If
        Me.ResumeLayout(True)
    End Sub

    'Private Function TentoTwo(ByVal value As String) As String
    '    If CBool(Math.Floor(CInt(value) / 2)) Then
    '        Return (CStr(Math.Floor(CInt(value) / 2))) + CStr(CInt(value) Mod 2)
    '    End If
    '    Return CStr(CInt(value) Mod 2)
    'End Function

    Private Sub ControlerX4_Click(sender As Object, e As EventArgs) Handles Button_X.Click
        If Button_X.Text = "Disabled" Then
            'x_timer.Change(0, interval)
            Surround1.Enabled = True
            Button_X.Text = "Enabled"
            XTimer_F = True
            Panel7.Left = -240
        Else
            'x_timer.Change(Timeout.Infinite, Timeout.Infinite)
            Surround1.Enabled = False
            Button_X.Text = "Disabled"
            joybox1.Image = Nothing
            XTimer_F = False
        End If
    End Sub


    Public scanline_type As String = "PICTURE" 'Or "PICTURE"
    Dim control_F As Boolean = False
    Sub KeybordHooker1_KeyDown(sender As Object, e As KeyBoardHookerEventArgs) Handles KeyboardHooker1.KeyDown1
        Dim Tabb As String = CStr(e.vkCode)
        Label2.Text = Tabb
        If Tabb = "162" Then
            control_F = True
        End If

        If control_F Then
            If Tabb = "73" Then
                If Front_F = False Then
                    Front_F = True
                    Me.BringToFront()
                Else
                    Front_F = False
                    Me.SendToBack()
                End If

            End If
            If Tabb = "83" Then
                'Debug(Process.GetProcessesByName("Supermodel").Count)
                'If Process.GetProcessesByName("Supermodel").Count <> 0 Then
                If ScanLine_F = False Then
                    If scanline_type = "PICTURE" Then
                        scanline_type = "LINE1"
                    ElseIf scanline_type = "LINE1" Then
                        scanline_type = "LINE2"
                    ElseIf scanline_type = "LINE2" Then
                        scanline_type = "PICTURE"
                        ScanLine_F = True
                    End If
                    ScanLine.Width = Integer.Parse(Label_xRes.Text.ToString)
                    ScanLine.Height = Integer.Parse(Label_yRes.Text.ToString)
                    ScanLine.Top = Integer.Parse(Label_yPos.Text.ToString)
                    ScanLine.Left = Integer.Parse(Label_xPos.Text.ToString)
                    ScanLine.PictureBox1.Top = 0
                    ScanLine.PictureBox1.Left = 0
                    ScanLine.PictureBox1.Width = Integer.Parse(Label_xRes.Text.ToString)
                    ScanLine.PictureBox1.Height = Integer.Parse(Label_yRes.Text.ToString)

                    ScanLine.Top = Integer.Parse(Label_yPos.Text.ToString)
                    ScanLine.Left = Integer.Parse(Label_xPos.Text.ToString)
                    ScanLine.Draw_Scanline(scanline_type)
                    ScanLine.Show()
                Else
                    ScanLine_F = False
                    ScanLine.Close()
                    ScanLine.Dispose()
                End If

            End If

            If Tabb = "79" Then
                If Opacity_D > 1 Then
                    Opacity_D -= 1
                    ScanLine.Opacity -= 0.1
                End If
            End If
            If Tabb = "80" Then
                If Opacity_D < 10 Then
                    Opacity_D += 1
                    ScanLine.Opacity += 0.1
                End If
            End If
        End If
    End Sub

    Sub KeybordHooker1_Keyup(sender As Object, e As KeyBoardHookerEventArgs) Handles KeyboardHooker1.KeyUp1
        Dim Tabb As String = CStr(e.vkCode)
        Label2.Text = Tabb
        If Tabb = "162" Then
            control_F = False
        End If
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button_hook.Click
        If KeyboardHooker1.Hooked = False Then
            If KeyboardHooker1.MouseHookStart() = True Then
                Button_hook.Text = "Enabled"
                Scanline_Enabled = True
            End If
        Else
            If KeyboardHooker1.MouseHookEnd() = True Then
                Button_hook.Text = "Disabled"
                Scanline_Enabled = False
            End If
        End If
    End Sub

    Private Sub Button1_Click_2(sender As Object, e As EventArgs) Handles Button_Get_Global_IPAddress.Click
        Label_Global_IPaddress.Text = Get_Global_IPaddress()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim ofd As New OpenFileDialog()

        'はじめのファイル名を指定する
        'はじめに「ファイル名」で表示される文字列を指定する
        ofd.FileName = ".rep"
        'はじめに表示されるフォルダを指定する
        '指定しない（空の文字列）の時は、現在のディレクトリが表示される
        Dim appPath As String = System.Reflection.Assembly.GetExecutingAssembly().Location
        ofd.InitialDirectory = appPath
        '[ファイルの種類]に表示される選択肢を指定する
        '指定しないとすべてのファイルが表示される
        ofd.Filter = "replayfile(*.rep)|*.rep*|すべてのファイル(*.*)|*.*"
        '[ファイルの種類]ではじめに選択されるものを指定する
        '2番目の「すべてのファイル」が選択されているようにする
        ofd.FilterIndex = 1
        'タイトルを設定する
        ofd.Title = "select file"
        'ダイアログボックスを閉じる前に現在のディレクトリを復元するようにする
        ofd.RestoreDirectory = True
        '存在しないファイルの名前が指定されたとき警告を表示する
        'デフォルトでTrueなので指定する必要はない
        ofd.CheckFileExists = True
        '存在しないパスが指定されたとき警告を表示する
        'デフォルトでTrueなので指定する必要はない
        ofd.CheckPathExists = True

        'ダイアログを表示する
        If ofd.ShowDialog() = DialogResult.OK Then
            'OKボタンがクリックされたとき、選択されたファイル名を表示する
            Console.WriteLine(ofd.FileName)
            Dim line As String

            Dim al As New ArrayList

            Using sr As StreamReader = New StreamReader(ofd.FileName, Encoding.GetEncoding("UTF-8"))

                line = sr.ReadLine()
                Do Until line Is Nothing
                    Dim OneItem As New ListInfo
                    OneItem.Lever_s = line
                    List_Rec.Add(OneItem)
                    line = sr.ReadLine()
                Loop
            End Using
        End If
    End Sub

    Dim Cn As Integer = 2
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Dim P1 = vGen.PlugIn(CUInt(Cn))

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim enc As Encoding = Encoding.GetEncoding("UTF-8")
        Dim Fname As String = DateTime.Now.ToString("yy_MM_dd_HHmmss") & ".rep"
        Using writer As StreamWriter = New StreamWriter(Fname, False, enc)
            For i As Integer = 0 To List_Rec.Count - 1
                writer.WriteLine(List_Rec(i).Lever_s)
            Next
        End Using

    End Sub

    Private Sub Button11_Click_1(sender As Object, e As EventArgs) Handles Button11.Click
        'Dim U1 = vGen.UnPlugForce(CUInt(Cn))
        If List_Rec.Count > 0 Then
            N = 0

            XTimer_F = False
            x_timer.Change(Timeout.Infinite, Timeout.Infinite)
            'x2_timer.Change(0, interval)
            rep_timer.Change(0, interval)

            Panel7.Left = 53
            Button_X.Text = "Disabled"

        End If



    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        rep_timer.Change(Timeout.Infinite, Timeout.Infinite)
        x2_timer.Change(Timeout.Infinite, Timeout.Infinite)
        'Dim U1 = vGen.UnPlugForce(CUInt(Cn))
    End Sub

    Public Sub DemoPlay()

        Dim Len As Integer = List_Rec.Count - 1
        If N < Len Then
            N += 1
        Else
            N = 0
            List_dammy.Clear()
        End If
        Keys_Demo_Play()

    End Sub

    Dim nn As Integer = 0
    Private Sub Keys_Demo_Play()
        Dim lever As Integer = CUShort(CInt(List_Rec(N).Lever_s)) Mod 16
        Dim button As Integer = CUShort(CInt(List_Rec(N).Lever_s)) - lever

        'vGen.SetDpad(CUInt(Cn), CByte(lever))
        'vGen.SetButton(CUInt(Cn), CUShort(button), True)
        'vGen.SetButton(CUInt(Cn), CUShort(62448 - button), False)
        'Dim OneItem As New ListInfo2
        'OneItem.Lever_s = lever
        'List_dammy.Add(OneItem)

    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If Rec = False Then
            If XTimer_F = False Then
                Exit Sub
            End If
            List_Rec.Clear()
            Button13.Text = "REC"
            Button13.ForeColor = Color.Red
            Rec = True
        Else

            Button13.Text = "STOP"
            Button13.ForeColor = Color.Gray
            Rec = False
        End If
    End Sub

    'Private Sub CheckBox_ss_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_ss.CheckedChanged
    '    If CheckBox_ss.Checked = True Then
    '        Write_ss_Ini()
    '    Else
    '        Delete_ss_Ini()
    '    End If
    'End Sub

    'Private Sub Write_ss_Ini()
    '    Dim iniFileName As New StringBuilder(300)
    '    iniFileName.Append("Config/Supermodel.ini")
    '    Dim Section As String = " Global "
    '    WritePrivateProfileString(Section, "Supersampling", Label_SS.Text, iniFileName)
    'End Sub

    'Private Sub Delete_ss_Ini()
    '    Dim iniFileName As New StringBuilder(300)
    '    iniFileName.Append("Config/Supermodel.ini")
    '    Dim Section As String = " Global "
    '    WritePrivateProfileString(Section, "Supersampling", Nothing, iniFileName)
    'End Sub

    Private Sub ComboBox_input_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_input.SelectedIndexChanged
        Dim N As String = ComboBox_input.SelectedItem
        Console.WriteLine(N)
        Dim iniFileName As New StringBuilder(300)
        iniFileName.Append("Config/Supermodel.ini")
        Dim Section As String = " Global "
        WritePrivateProfileString(Section, "InputSystem", N, iniFileName)
    End Sub

    Private Sub RawInput_hook_Click(sender As Object, e As EventArgs) Handles RawInput_hook.Click
        RawInput_Enabled = Not RawInput_Enabled
        If RawInput_Enabled = True Then
            RegisterRawInputDevices()
            InitializeMouseDevices()
            RawInput_hook.Text = "Enabled"
        Else
            RawInput_hook.Text = "Disabled"
        End If
    End Sub

    Private Sub ShowFavoriteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowFavoriteToolStripMenuItem.Click
        If ShowFavoriteToolStripMenuItem.Text = "Show Favorites" Then
            ShowFavoriteToolStripMenuItem.Text = "Show All"
            ' favorite.txtの内容を読み込む
            Dim filePath As String = "favorite.txt"
            Dim favoriteItems As New HashSet(Of String)(File.ReadAllLines(filePath))
            Favorite_n = 0
            ' DataGridView1の現在のデータソースを取得
            Dim originalData As DataTable = CType(DataGridView1.DataSource, DataTable)

            ' フィルタリングされたデータを格納するための新しいDataTableを作成
            Dim filteredData As New DataTable
            For Each column As DataColumn In originalData.Columns
                filteredData.Columns.Add(column.ColumnName, column.DataType)
            Next

            ' favorite.txtに含まれるカラム1の値を持つ行を追加
            For Each row As DataRow In originalData.Rows
                If favoriteItems.Contains(row(2).ToString()) Then
                    Favorite_n += 1
                    filteredData.ImportRow(row)
                End If
            Next

            ' DataGridView1のデータソースをフィルタリングされたデータに更新
            DataGridView1.DataSource = filteredData
            DataGridView1.Columns(6).DisplayIndex = 1
        Else
            ShowFavoriteToolStripMenuItem.Text = "Show Favorites"
            DataGridView_Setting()
            UpdateDataGridView()
        End If

    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click

        'Button14.Top = -100
        If Capture_F = True Then
            Capture_F = False

            captureForm.StopCapture()
            'Dim result As DialogResult = MessageBox.Show("Close Window?",
            '                                 "Question",
            '                                 MessageBoxButtons.OKCancel,
            '                                 MessageBoxIcon.Exclamation,
            '                                 MessageBoxDefaultButton.Button2)
            'If result = DialogResult.OK Then
            'Capture_F = False
            captureForm.Close()
            captureForm.Dispose()
            'ElseIf result = DialogResult.Cancel Then
            '    captureForm.StartCapture()
            '    captureForm.BringToFront()
            'End If
        Else
            If Process.GetProcessesByName("Supermodel").Count <> 0 Then


                'Dim w As Integer = GetSupermodelWidth()
                'Dim h As Integer = GetSupermodelHeight()
                'Console.WriteLine("w:" & w)
                'If w <> 683 Or h <> 384 Then
                Button14.Enabled = False
                'Else
                Capture_F = True
                captureForm.Show()
                'End If
            End If
        End If



        ''Console.WriteLine(Process.GetProcessesByName("supermodel").Count)
        'If Process.GetProcessesByName("supermodel").Count <> 0 Then

        '    Dim w As Integer = GetSupermodelWidth()
        '    Dim h As Integer = GetSupermodelHeight()
        '    Console.WriteLine("w:" & w)
        '    If w <> 640 Or h <> 360 Then

        '    Else
        '        Capture_F = True
        '        captureForm.Show()
        '    End If
        'Else
        'End If

    End Sub

    Private Sub timer_buttonProcess_Tick(sender As Object, e As EventArgs) Handles timer_buttonProcess.Tick
        timer_buttonProcess.Enabled = False
        Button14.Enabled = True
        Button14.Top = 32
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        Timer3.Enabled = False
        'If Tabb = 96 Then
        Dim cmd As String
        '再生しているWAVEを停止する
        cmd = "stop " + mysound
        mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        '  閉じる
        cmd = "close " + mysound
        mciSendString(cmd, Nothing, 0, IntPtr.Zero)
        'End If
        brdy = 0
        Console.WriteLine("ttt:::" & brdy)

    End Sub

    Private Sub Button_U_Click(sender As Object, e As EventArgs) Handles Button_U.Click
        If brdy = 1 Then
            Button_U.BackColor = Color.White
            brdy = 0
        Else
            Button_U.BackColor = Color.Gray
            brdy = 1
        End If
    End Sub


    Private Sub Button_REC_Click(sender As Object, e As EventArgs) Handles Button15.Click
        REC_F = Not REC_F
        If REC_F Then
            Button15.ForeColor = Color.Red
            REP_F = False
            Button16.ForeColor = Color.Black
        Else
            Button15.ForeColor = Color.Black
        End If
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        REP_F = Not REP_F
        If REP_F Then
            Button16.ForeColor = Color.Green
            REC_F = False
            Button15.ForeColor = Color.Black
        Else
            Button16.ForeColor = Color.Black
        End If
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        Console.WriteLine(ListBox1.SelectedItem)
    End Sub

    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles ButtonDelete.Click
        If ListBox1.SelectedItem Is Nothing Then
            MessageBox.Show(
                "Please select a .rec file to delete.",
                "Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Return
        End If

        Dim index As Integer = ListBox1.SelectedIndex
        Dim fileName As String = ListBox1.SelectedItem.ToString()

        ' ===== 削除確認 =====
        Dim result As DialogResult = MessageBox.Show(
            $"Are you sure you want to delete this file?{vbCrLf}{fileName}",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )

        If result <> DialogResult.Yes Then Return

        Dim fullPath As String = IO.Path.Combine(Application.StartupPath, "Replays/" & fileName)

        Try
            IO.File.Delete(fullPath)

            ' ListBox から削除
            ListBox1.Items.RemoveAt(index)

            ' ===== 削除後の自動選択 =====
            If ListBox1.Items.Count > 0 Then
                If index < ListBox1.Items.Count Then
                    ListBox1.SelectedIndex = index
                Else
                    ListBox1.SelectedIndex = ListBox1.Items.Count - 1
                End If
            End If

        Catch ex As UnauthorizedAccessException
            MessageBox.Show(
                "You do not have permission to delete this file.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        Catch ex As IOException
            MessageBox.Show(
                "The file is currently in use and cannot be deleted.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        Catch ex As Exception
            MessageBox.Show(
                "An unexpected error occurred while deleting the file." & vbCrLf & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Sub TrackBar1_Scroll(sender As Object, e As EventArgs) Handles TrackBar1.Scroll
        Label49.Text = TrackBar1.Value
    End Sub

    Private Sub TrackBar2_Scroll(sender As Object, e As EventArgs) Handles TrackBar2.Scroll
        Label50.Text = TrackBar2.Value
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        System.Diagnostics.Process.Start("https://github.com/sponsors/BackPonBeauty")
    End Sub

    Private Sub Button4_Move(sender As Object, e As EventArgs) Handles Button4.MouseHover
        btnToolTip.SetToolTip(Button4, "Buy me a coffee")
    End Sub

    Private Sub SS_Bar_Scroll_1(sender As Object, e As EventArgs) Handles SS_Bar.Scroll
        Label_SS.Text = SS_Bar.Value
    End Sub

    ' =========================================================================
    ' REMOTE STREAM PLAY INTEGRATION
    ' =========================================================================

    ' Remoteタブは無効(タブを押しても開かない)。戻すときはTrueにする
    Private ReadOnly RemoteTabEnabled As Boolean = False

    Private Sub TabControl1_Selecting(sender As Object, e As TabControlCancelEventArgs) Handles TabControl1.Selecting
        If e.TabPage Is TabPage7 AndAlso Not RemoteTabEnabled Then e.Cancel = True
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        If TabControl1.SelectedTab Is TabPage7 Then
            Dim res = MessageBox.Show("Discord 認証が必要ですが本当に開きますか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If res = DialogResult.Yes Then
                InitRemoteTab()
                _lastTabSelectedIndex = TabControl1.SelectedIndex
            Else
                ' Go back to the previous tab
                TabControl1.SelectedIndex = _lastTabSelectedIndex
            End If
        Else
            _lastTabSelectedIndex = TabControl1.SelectedIndex
        End If
    End Sub

    Private Async Sub InitRemoteTab()
        If _remoteInitialized Then Return
        _remoteInitialized = True

        ' Build UI inside TabPage7
        BuildCyberUI()

        ' Start Discord Auth
        SetRemoteStatus("Discord auth in progress...", Color.FromArgb(0, 180, 220))
        pnlHostList.Enabled = False
        pnlConnect.Enabled = False

        Dim authResult = Await DiscordAuth.AuthenticateAndCheckMembershipAsync(
            Sub(statusMsg)
                Me.BeginInvoke(Sub() SetRemoteStatus(statusMsg, Color.FromArgb(0, 180, 220)))
            End Sub
        )

        If Not authResult.Success Then
            MessageBox.Show("An error occurred during Discord authentication." & vbCrLf & authResult.ErrorMessage, "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            SetRemoteStatus("Discord auth failed.", Color.FromArgb(220, 60, 60))
            Return
        End If

        If Not authResult.UserJoined Then
            Dim inviteUrl = DiscordAuth.GetInviteUrl()
            Dim msg = $"To connect to the host, you must join our Discord server.{vbCrLf}{vbCrLf}Current User: {authResult.Username}{vbCrLf}{vbCrLf}Would you like to join the server?"
            Dim dialogResult = MessageBox.Show(msg, "Not a Server Member", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If dialogResult = DialogResult.Yes AndAlso Not String.IsNullOrEmpty(inviteUrl) AndAlso inviteUrl.StartsWith("http") Then
                Try
                    Process.Start(inviteUrl)
                Catch ex As Exception
                    MessageBox.Show("Could not open the invite URL in browser: " & ex.Message)
                End Try
            End If
            SetRemoteStatus("Access denied: Not a server member.", Color.FromArgb(220, 140, 0))
            Return
        End If

        ' Success
        _discordUsername = authResult.Username
        If txtNick IsNot Nothing Then
            txtNick.Text = authResult.Username
        End If
        SetRemoteStatus($"Discord Auth Success: {authResult.Username}", Color.FromArgb(0, 220, 100))

        ' Initialize Firebase
        pnlHostList.Enabled = True
        pnlConnect.Enabled = True
        SetRemoteStatus("Connecting to Firebase...", Color.FromArgb(100, 100, 100))

        _firebase = New FirebaseMatchingClient()
        Await _firebase.InitializeAsync()

        ' Fetch Hosts
        SetRemoteStatus("Fetching hosts...", Color.FromArgb(100, 100, 100))
        StartHostsSubscription()

        Dim initialHosts = Await _firebase.GetActiveHostsAsync()
        _hosts = If(initialHosts, New Dictionary(Of String, HostInfo)())
        UpdateHostsListView()

        If Not System.IO.File.Exists("ffmpeg.exe") Then
            Dim ffmpegPath As String = FindFfmpegInPath()
            If Not String.IsNullOrEmpty(ffmpegPath) Then
                Try
                    System.IO.File.Copy(ffmpegPath, "ffmpeg.exe", True)
                Catch ex As Exception
                    ' Ignore copying errors
                End Try
            End If
        End If

        If Not System.IO.File.Exists("ffmpeg.exe") Then
            MessageBox.Show("ffmpeg.exe not found in Sega Model 3 UI folder. Please place ffmpeg.exe there to use remote streaming.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Function FindFfmpegInPath() As String
        Dim commonPaths As String() = {
            "C:\msys64\mingw64\bin\ffmpeg.exe",
            "C:\ffmpeg\bin\ffmpeg.exe"
        }
        For Each path In commonPaths
            If System.IO.File.Exists(path) Then Return path
        Next

        Dim pathEnv As String = Environment.GetEnvironmentVariable("PATH")
        If Not String.IsNullOrEmpty(pathEnv) Then
            For Each pathDir In pathEnv.Split(";"c)
                Dim cleanDir = pathDir.Trim()
                If Not String.IsNullOrEmpty(cleanDir) Then
                    Try
                        Dim fullPath = System.IO.Path.Combine(cleanDir, "ffmpeg.exe")
                        If System.IO.File.Exists(fullPath) Then Return fullPath
                    Catch ex As Exception
                    End Try
                End If
            Next
        End If
        Return Nothing
    End Function

    Private Sub BuildCyberUI()
        TabPage7.BackColor = Color.FromArgb(10, 14, 26)

        pnlHostList = New CyberPanel() With {
            .Title = "HOST LIST",
            .Location = New Point(7, 7),
            .Size = New Size(425, 175)
        }
        TabPage7.Controls.Add(pnlHostList)

        btnRefresh = New CyberButton() With {
            .Text = "REFRESH",
            .Location = New Point(320, 2),
            .Size = New Size(94, 20),
            .GlowColor = Color.FromArgb(0, 180, 220),
            .Enabled = False
        }
        AddHandler btnRefresh.Click, AddressOf btnRefresh_Click
        pnlHostList.Controls.Add(btnRefresh)

        lvHosts = New CyberListView() With {
            .Location = New Point(7, 28),
            .Size = New Size(411, 140),
            .Font = New Font("MS Gothic", 7.0F)
        }
        lvHosts.Columns.Add("SERVER", 180)
        lvHosts.Columns.Add("P1", 55)
        lvHosts.Columns.Add("P2", 55)
        lvHosts.Columns.Add("P3", 55)
        lvHosts.Columns.Add("P4", 55)
        AddHandler lvHosts.RowClicked, AddressOf lvHosts_RowClicked
        AddHandler lvHosts.SlotClicked, AddressOf lvHosts_SlotClicked
        pnlHostList.Controls.Add(lvHosts)

        pnlConnect = New CyberPanel() With {
            .Title = "CONNECT",
            .Location = New Point(7, 188),
            .Size = New Size(425, 75)
        }
        TabPage7.Controls.Add(pnlConnect)

        lblSlot = New Label() With {
            .Text = "SLOT:",
            .Location = New Point(10, 15),
            .Size = New Size(40, 20),
            .ForeColor = Color.FromArgb(0, 180, 220),
            .Font = New Font("Consolas", 8, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent
        }
        pnlConnect.Controls.Add(lblSlot)

        cmbSlot = New ComboBox() With {
            .Location = New Point(55, 13),
            .Size = New Size(55, 20),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(3, 10, 22),
            .ForeColor = Color.FromArgb(0, 238, 255),
            .Font = New Font("Consolas", 8),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        pnlConnect.Controls.Add(cmbSlot)

        btnLocalMode = New CyberButton() With {
            .Name = "btnLocalMode",
            .Text = "WAN",
            .Location = New Point(115, 12),
            .Size = New Size(40, 22),
            .GlowColor = Color.FromArgb(0, 180, 220),
            .ForeColor = Color.FromArgb(0, 180, 220)
        }
        AddHandler btnLocalMode.Click, AddressOf btnLocalMode_Click
        pnlConnect.Controls.Add(btnLocalMode)

        btnOption = New CyberButton() With {
            .Name = "btnOption",
            .Text = "KEY",
            .Location = New Point(160, 12),
            .Size = New Size(40, 22),
            .GlowColor = Color.FromArgb(0, 180, 220),
            .ForeColor = Color.FromArgb(0, 180, 220)
        }
        AddHandler btnOption.Click, AddressOf btnOption_Click
        pnlConnect.Controls.Add(btnOption)

        btnConnect = New CyberButton() With {
            .Text = "CONNECT",
            .Location = New Point(205, 12),
            .Size = New Size(100, 22),
            .GlowColor = Color.FromArgb(0, 210, 80),
            .ForeColor = Color.FromArgb(0, 210, 80),
            .Enabled = False
        }
        AddHandler btnConnect.Click, AddressOf btnConnect_Click
        pnlConnect.Controls.Add(btnConnect)

        btnDisconnect = New CyberButton() With {
            .Text = "DISCONNECT",
            .Location = New Point(310, 12),
            .Size = New Size(100, 22),
            .GlowColor = Color.FromArgb(210, 40, 40),
            .ForeColor = Color.FromArgb(210, 40, 40),
            .Enabled = False
        }
        AddHandler btnDisconnect.Click, AddressOf btnDisconnect_Click
        pnlConnect.Controls.Add(btnDisconnect)

        ' Nickname label and textbox
        Dim lblNick As New Label() With {
            .Text = "NICK:",
            .Location = New Point(10, 45),
            .Size = New Size(40, 20),
            .ForeColor = Color.FromArgb(0, 180, 220),
            .Font = New Font("Consolas", 8, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent
        }
        pnlConnect.Controls.Add(lblNick)

        txtNick = New TextBox() With {
            .Name = "txtNick",
            .Location = New Point(55, 43),
            .Size = New Size(80, 20),
            .BackColor = Color.FromArgb(3, 10, 22),
            .ForeColor = Color.FromArgb(0, 238, 255),
            .Font = New Font("Consolas", 8),
            .BorderStyle = BorderStyle.FixedSingle,
            .Text = If(String.IsNullOrEmpty(_discordUsername), "guest", _discordUsername),
            .ReadOnly = True
        }
        pnlConnect.Controls.Add(txtNick)

        ' Local IP label and textbox
        lblLocalIp = New Label() With {
            .Text = "IP:",
            .Location = New Point(145, 45),
            .Size = New Size(24, 20),
            .ForeColor = Color.FromArgb(0, 180, 220),
            .Font = New Font("Consolas", 8, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent,
            .Visible = False
        }
        pnlConnect.Controls.Add(lblLocalIp)

        txtLocalIp = New TextBox() With {
            .Name = "txtLocalIp",
            .Location = New Point(175, 43),
            .Size = New Size(90, 20),
            .BackColor = Color.FromArgb(3, 10, 22),
            .ForeColor = Color.FromArgb(255, 160, 0),
            .Font = New Font("Consolas", 8),
            .BorderStyle = BorderStyle.FixedSingle,
            .Text = "127.0.0.1",
            .Visible = False
        }
        pnlConnect.Controls.Add(txtLocalIp)

        ' Sponsor Button
        Dim btnSponsor As New CyberButton() With {
            .Name = "btnSponsor",
            .Text = "SPONSOR",
            .Location = New Point(310, 42),
            .Size = New Size(100, 22),
            .GlowColor = Color.FromArgb(255, 80, 160),
            .ForeColor = Color.FromArgb(255, 80, 160)
        }
        AddHandler btnSponsor.Click, AddressOf btnSponsor_Click
        pnlConnect.Controls.Add(btnSponsor)

        ' Status bar label
        lblStatus = New Label() With {
            .Text = "INITIALIZING...",
            .Location = New Point(7, 268),
            .Size = New Size(425, 15),
            .ForeColor = Color.FromArgb(0, 180, 120),
            .Font = New Font("Consolas", 8),
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent
        }
        TabPage7.Controls.Add(lblStatus)
    End Sub

    Private Sub btnSponsor_Click(sender As Object, e As EventArgs)
        Using sf As New SponsorForm()
            sf.ShowDialog(Me)
        End Using
    End Sub

    Private Sub SetRemoteStatus(msg As String, clr As Color)
        If lblStatus IsNot Nothing Then
            lblStatus.Text = msg.ToUpper()
            lblStatus.ForeColor = clr
        End If
    End Sub

    Private Sub StartHostsSubscription()
        _hostsSubscription?.Dispose()
        If _hosts Is Nothing Then
            _hosts = New Dictionary(Of String, HostInfo)()
        End If
        Dim onNext As New Action(Of FirebaseEvent(Of HostInfo))(
            Sub(hostEvent)
                If hostEvent.Object IsNot Nothing Then
                    Dim key = hostEvent.Key
                    Me.BeginInvoke(Sub()
                                       If hostEvent.EventType = Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate Then
                                           _hosts(key) = hostEvent.Object
                                       ElseIf hostEvent.EventType = Firebase.Database.Streaming.FirebaseEventType.Delete Then
                                           If _hosts.ContainsKey(key) Then _hosts.Remove(key)
                                       End If
                                       UpdateHostsListView()
                                   End Sub)
                End If
            End Sub
        )
        Dim onError As New Action(Of Exception)(
            Sub(ex)
                System.Diagnostics.Debug.WriteLine("[ERROR] Hosts subscription error: " & ex.Message)
            End Sub
        )
        _hostsSubscription = _firebase.GetHostsObservable().Subscribe(onNext, onError)
    End Sub

    Private Sub UpdateHostsListView()
        If lvHosts IsNot Nothing AndAlso lvHosts.InvokeRequired Then
            Me.BeginInvoke(Sub() UpdateHostsListView())
            Return
        End If
        If lvHosts Is Nothing Then Return

        Dim prevSelectedHostId = _selectedHostId
        Dim prevSelectedSlotText = If(cmbSlot.SelectedItem IsNot Nothing, cmbSlot.SelectedItem.ToString(), "")

        lvHosts.Items.Clear()
        cmbSlot.Items.Clear()
        btnConnect.Enabled = False

        Dim nowUnix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        Dim timeoutMs = 10 * 60 * 1000L
        Dim activeCount As Integer = 0

        For Each kvp In _hosts
            Dim hostId = kvp.Key
            Dim host = kvp.Value

            Dim elapsed = nowUnix - host.Timestamp
            If elapsed > timeoutMs Then Continue For

            activeCount += 1
            Dim ip = host.Ip
            Dim namePart = If(String.IsNullOrEmpty(host.ServerName), ip, host.ServerName)

            Dim pingStr As String = "---"
            If _pingCache.ContainsKey(ip) Then
                pingStr = _pingCache(ip)
            End If

            If Not _pingCache.ContainsKey(ip) Then
                _pingCache(ip) = "Measuring..."
                Dim targetIp = ip
                Task.Run(Async Function()
                             Dim ping As Integer = -1
                             For Each testPort As Integer In {55001, 55005, 55009, 55013}
                                 ping = Await MeasurePingAsync(targetIp, testPort)
                                 If ping >= 0 Then Exit For
                             Next
                             Dim pStr = If(ping >= 0, $"{ping}ms", "---")
                             Me.BeginInvoke(Sub()
                                                _pingCache(targetIp) = pStr
                                                UpdateHostsListView()
                                            End Sub)
                         End Function)
            End If

            Dim displayName = If(String.IsNullOrEmpty(host.GameTitle),
                 $"{namePart} [{pingStr}]",
                 $"{namePart} [{host.GameTitle}] {pingStr}")

            Dim item = New ListViewItem(displayName)
            item.Tag = hostId

            For Each slot In {1, 2, 3, 4}
                Dim slotKey = "slot" & slot.ToString()
                If host.Slots IsNot Nothing AndAlso host.Slots.ContainsKey(slotKey) Then
                    Dim slotInfo = host.Slots(slotKey)
                    If slotInfo.Available Then
                        Dim userCount = 0
                        If Not String.IsNullOrEmpty(slotInfo.User) Then
                            Dim users = slotInfo.User.Split(New String() {", "}, StringSplitOptions.RemoveEmptyEntries)
                            userCount = users.Length
                        End If
                        item.SubItems.Add("●" & userCount.ToString())
                    Else
                        item.SubItems.Add("×")
                    End If
                Else
                    item.SubItems.Add("")
                End If
            Next

            lvHosts.Items.Add(item)

            If hostId = prevSelectedHostId Then
                _selectedHostId = hostId
                If host.Slots IsNot Nothing Then
                    For Each slotKvp In host.Slots
                        If slotKvp.Value.Available Then
                            Dim uCount = 0
                            If Not String.IsNullOrEmpty(slotKvp.Value.User) Then
                                Dim users = slotKvp.Value.User.Split(New String() {", "}, StringSplitOptions.RemoveEmptyEntries)
                                uCount = users.Length
                            End If
                            If uCount < 2 Then
                                cmbSlot.Items.Add($"P{slotKvp.Key.Replace("slot", "")}")
                            End If
                        End If
                    Next
                End If
                If Not String.IsNullOrEmpty(prevSelectedSlotText) Then
                    Dim idx = cmbSlot.Items.IndexOf(prevSelectedSlotText)
                    If idx >= 0 Then
                        cmbSlot.SelectedIndex = idx
                        btnConnect.Enabled = True
                    End If
                End If
            End If
        Next

        If activeCount = 0 Then
            SetRemoteStatus("No hosts found.", Color.FromArgb(220, 140, 0))
        Else
            SetRemoteStatus($"{activeCount} host(s) found.", Color.FromArgb(0, 200, 100))
        End If
    End Sub

    Private Async Function MeasurePingAsync(ip As String, port As Integer) As Task(Of Integer)
        Try
            Using client As New UdpClient()
                client.Client.ReceiveTimeout = 1000
                Dim ep As New IPEndPoint(IPAddress.Any, 0)
                Dim total As Long = 0
                Dim count As Integer = 0

                For i = 1 To 2
                    Dim t1 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                    Dim msg = $"PING {t1}"
                    Dim data = System.Text.Encoding.ASCII.GetBytes(msg)
                    client.Send(data, data.Length, ip, port)

                    Try
                        Dim recv = client.Receive(ep)
                        Dim t2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                        total += (t2 - t1) \ 2
                        count += 1
                    Catch ex As SocketException
                        ' Timeout
                    End Try
                Next

                If count > 0 Then
                    Return CInt(total / count)
                End If
            End Using
        Catch
        End Try
        Return -1
    End Function

    Private Sub lvHosts_SlotClicked(slotIndex As Integer, item As ListViewItem)
        _selectedHostId = item.Tag.ToString()
        cmbSlot.Items.Clear()
        Dim host = _hosts(_selectedHostId)

        Dim slotKey = "slot" & slotIndex.ToString()
        If host.Slots IsNot Nothing AndAlso host.Slots.ContainsKey(slotKey) Then
            Dim slotInfo = host.Slots(slotKey)
            Dim userCount = 0
            If Not String.IsNullOrEmpty(slotInfo.User) Then
                Dim users = slotInfo.User.Split(New String() {", "}, StringSplitOptions.RemoveEmptyEntries)
                userCount = users.Length
            End If
            If userCount >= 2 Then
                btnConnect.Enabled = False
                SetRemoteStatus($"Slot P{slotIndex} full. Connection blocked.", Color.FromArgb(255, 60, 60))
                Return
            End If
        End If

        If host.Slots IsNot Nothing Then
            For Each kvp In host.Slots
                If kvp.Value.Available Then
                    Dim uCount = 0
                    If Not String.IsNullOrEmpty(kvp.Value.User) Then
                        Dim users = kvp.Value.User.Split(New String() {", "}, StringSplitOptions.RemoveEmptyEntries)
                        uCount = users.Length
                    End If
                    If uCount < 2 Then
                        cmbSlot.Items.Add($"P{kvp.Key.Replace("slot", "")}")
                    End If
                End If
            Next
        End If
        Dim idx = cmbSlot.Items.IndexOf($"P{slotIndex}")
        If idx >= 0 Then
            cmbSlot.SelectedIndex = idx
            btnConnect.Enabled = True
            SetRemoteStatus($"Slot P{slotIndex} selected.", Color.FromArgb(0, 200, 255))
        End If
    End Sub

    Private Sub lvHosts_RowClicked(item As ListViewItem)
        _selectedHostId = item.Tag.ToString()
        cmbSlot.Items.Clear()
        Dim host = _hosts(_selectedHostId)
        If host.Slots Is Nothing Then Return
        For Each kvp In host.Slots
            If kvp.Value.Available Then
                Dim uCount = 0
                If Not String.IsNullOrEmpty(kvp.Value.User) Then
                    Dim users = kvp.Value.User.Split(New String() {", "}, StringSplitOptions.RemoveEmptyEntries)
                    uCount = users.Length
                End If
                If uCount < 2 Then
                    cmbSlot.Items.Add($"P{kvp.Key.Replace("slot", "")}")
                End If
            End If
        Next
        If cmbSlot.Items.Count > 0 Then
            cmbSlot.SelectedIndex = 0
            btnConnect.Enabled = True
        Else
            btnConnect.Enabled = False
            SetRemoteStatus("No available slots.", Color.FromArgb(220, 140, 0))
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
        UpdateHostsListView()
    End Sub

    Private Sub btnLocalMode_Click(sender As Object, e As EventArgs)
        _isLocalMode = Not _isLocalMode
        If _isLocalMode Then
            btnLocalMode.Text = "LOCAL"
            btnLocalMode.GlowColor = Color.FromArgb(255, 160, 0)
            btnLocalMode.ForeColor = Color.FromArgb(255, 160, 0)
            If lblLocalIp IsNot Nothing Then lblLocalIp.Visible = True
            If txtLocalIp IsNot Nothing Then txtLocalIp.Visible = True
        Else
            btnLocalMode.Text = "WAN"
            btnLocalMode.GlowColor = Color.FromArgb(0, 180, 220)
            btnLocalMode.ForeColor = Color.FromArgb(0, 180, 220)
            If lblLocalIp IsNot Nothing Then lblLocalIp.Visible = False
            If txtLocalIp IsNot Nothing Then txtLocalIp.Visible = False
        End If
    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs)
        Dim f = New KeyConfigForm()
        f.ShowDialog(Me)
    End Sub

    Private Async Sub btnConnect_Click(sender As Object, e As EventArgs)
        If _selectedHostId = "" OrElse cmbSlot.SelectedItem Is Nothing Then Return
        Dim slotStr = cmbSlot.SelectedItem.ToString().Replace("P", "")
        _selectedSlot = CInt(slotStr)
        Dim slotKey = "slot" & slotStr
        Dim host = _hosts(_selectedHostId)
        Dim slotInfo = host.Slots(slotKey)

        Dim nameToWrite = If(String.IsNullOrEmpty(_discordUsername), "guest", _discordUsername)

        If nameToWrite <> "back_ponmi" Then
            For Each otherHostKvp In _hosts
                Dim otherHost = otherHostKvp.Value
                If otherHost.Slots IsNot Nothing Then
                    For Each slotKvp In otherHost.Slots
                        Dim slotInfoItem = slotKvp.Value
                        If slotInfoItem IsNot Nothing Then
                            Dim slotName = slotInfoItem.User
                            If Not String.IsNullOrEmpty(slotName) Then
                                Dim users = slotName.Split(New String() {", "}, StringSplitOptions.RemoveEmptyEntries)
                                If users.Contains(nameToWrite) Then
                                    Dim otherServerName = If(String.IsNullOrEmpty(otherHost.ServerName), otherHost.Ip, otherHost.ServerName)
                                    Dim slotNum = slotKvp.Key.Replace("slot", "")
                                    SetRemoteStatus($"Already in P{slotNum} on server '{otherServerName}'.", Color.FromArgb(255, 60, 60))
                                    Return
                                End If
                            End If
                        End If
                    Next
                End If
            Next
        End If

        _portXInput = slotInfo.XInput
        _portHS = slotInfo.Handshake
        _portVideo = slotInfo.Video
        _portAudio = slotInfo.Audio

        If Not _isLocalMode Then
            Await UPnPHelper.OpenPorts(_portXInput, _portHS, _portVideo, _portAudio)
        End If

        btnConnect.Enabled = False
        btnLocalMode.Enabled = False
        btnOption.Enabled = False
        btnRefresh.Enabled = False

        SetRemoteStatus("Connecting...", Color.FromArgb(200, 200, 0))

        Dim t As New Thread(Sub() DoHandshake(host.Ip))
        t.IsBackground = True
        t.Start()
    End Sub

    Private Sub DoHandshake(ip As String)
        If _isLocalMode Then
            Dim localIpInput = If(txtLocalIp IsNot Nothing, txtLocalIp.Text.Trim(), "")
            ip = If(String.IsNullOrEmpty(localIpInput), "127.0.0.1", localIpInput)
        End If
        Try
            _handshakeClient = New UdpClient()
            Dim addresses = Dns.GetHostAddresses(ip)
            If addresses.Length = 0 Then Return
            Dim resolvedIP = addresses(0).ToString()
            _handshakeClient.Connect(resolvedIP, _portHS)
            Dim hello() As Byte = System.Text.Encoding.ASCII.GetBytes("HELLO")
            Dim ep As New IPEndPoint(IPAddress.Any, 0)
            For i = 1 To 10
                _handshakeClient.Send(hello, hello.Length)
                _handshakeClient.Client.ReceiveTimeout = 1000
                Try
                    Dim recv() As Byte = _handshakeClient.Receive(ep)
                    Dim msg = System.Text.Encoding.ASCII.GetString(recv)
                    If msg.StartsWith("OK") Then
                        Dim parts = msg.Split(" "c)
                        Dim w As Integer = 960
                        Dim h As Integer = 540
                        If parts.Length >= 3 Then
                            Integer.TryParse(parts(1), w)
                            Integer.TryParse(parts(2), h)
                        End If
                        Dim codec As String = "H265"
                        If parts.Length >= 4 Then
                            codec = parts(3).Trim()
                        End If
                        _videoUdp = New UdpClient(_portVideo)
                        _audioUdp = New UdpClient(_portAudio)
                        Thread.Sleep(500)
                        Dim dummy As Byte() = {0, 0, 0, 0}
                        For ii = 1 To 10
                            _videoUdp.Send(dummy, dummy.Length, New IPEndPoint(IPAddress.Parse(resolvedIP), _portVideo))
                            _audioUdp.Send(dummy, dummy.Length, New IPEndPoint(IPAddress.Parse(resolvedIP), _portAudio))
                        Next
                        Thread.Sleep(200)
                        Me.BeginInvoke(Sub()
                                           SetRemoteStatus("CONNECTED", Color.FromArgb(0, 220, 100))
                                           btnDisconnect.Enabled = True

                                           Dim nameToWrite = If(String.IsNullOrEmpty(_discordUsername), "guest", _discordUsername)

                                           _firebase.UpdateSlotUserAsync(_selectedHostId, _selectedSlot, nameToWrite, True)
                                           _firebase.SendChatMessageAsync(_selectedHostId, "SYSTEM", $"<P{_selectedSlot}><{nameToWrite}> joined")

                                           _activeVideoForm = New VideoForm(resolvedIP, w, h, codec, _videoUdp, _audioUdp, _selectedSlot, _selectedHostId, _firebase, _discordUsername, _isLocalMode, _portXInput, _portHS, _portVideo, _portAudio, _handshakeClient, Me)
                                           _activeVideoForm.Show()
                                       End Sub)
                        Return
                    End If
                Catch ex As SocketException
                    ' Timeout
                End Try
            Next
            Try
                _handshakeClient?.Close()
                _handshakeClient = Nothing
            Catch
            End Try
            Me.BeginInvoke(Sub()
                               SetRemoteStatus("Connection failed.", Color.FromArgb(220, 60, 60))
                               btnConnect.Enabled = True
                               btnLocalMode.Enabled = True
                               btnOption.Enabled = True
                               btnRefresh.Enabled = False
                           End Sub)
        Catch ex As Exception
            Try
                _handshakeClient?.Close()
                _handshakeClient = Nothing
            Catch
            End Try
            Me.BeginInvoke(Sub()
                               SetRemoteStatus("Error: " & ex.Message, Color.FromArgb(220, 60, 60))
                               btnConnect.Enabled = True
                               btnLocalMode.Enabled = True
                               btnOption.Enabled = True
                               btnRefresh.Enabled = False
                           End Sub)
        End Try
    End Sub

    Public Sub OnStreamingDisconnected()
        _activeVideoForm = Nothing
        btnDisconnect.Enabled = False
        btnConnect.Enabled = True
        btnLocalMode.Enabled = True
        btnOption.Enabled = True
        btnRefresh.Enabled = False
        SetRemoteStatus("Disconnected.", Color.FromArgb(150, 150, 150))
        UpdateHostsListView()
    End Sub

    Private Async Sub btnDisconnect_Click(sender As Object, e As EventArgs)
        If _activeVideoForm IsNot Nothing Then
            _activeVideoForm.Close()
        Else
            If Not _isLocalMode Then
                Await UPnPHelper.ClosePorts(_portXInput, _portHS, _portVideo, _portAudio)
            End If
            Dim nameToWrite = If(String.IsNullOrEmpty(_discordUsername), "guest", _discordUsername)
            If Not String.IsNullOrEmpty(_selectedHostId) Then
                Await _firebase.UpdateSlotUserAsync(_selectedHostId, _selectedSlot, nameToWrite, False)
            End If
            OnStreamingDisconnected()
        End If
    End Sub

End Class

Module ControlExtensions
    <Extension()>
    Public Sub DoubleBuffered(ctrl As Control, enabled As Boolean)
        Dim prop = GetType(Control).GetProperty(
            "DoubleBuffered",
            Reflection.BindingFlags.NonPublic Or Reflection.BindingFlags.Instance)
        prop.SetValue(ctrl, enabled, Nothing)
    End Sub
End Module

Public Class SponsorForm
    Inherits Form

    Public Sub New()
        Me.Text = "Sponsor - PonMi"
        Me.Size = New Size(400, 480)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.BackColor = Color.FromArgb(10, 14, 26)
        Me.ForeColor = Color.White
        Me.Font = New Font("MS Gothic", 9.0F)

        ' PictureBox for sponsor image
        Dim pbImage As New PictureBox() With {
            .Location = New Point(15, 15),
            .Size = New Size(370, 330),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent
        }
        
        Try
            pbImage.Image = My.Resources.Service_coupon
        Catch ex As Exception
            Debug.WriteLine("[ERROR] Failed to load sponsor image from resources: " & ex.Message)
        End Try
        Me.Controls.Add(pbImage)

        ' System language detection
        Dim isJapanese As Boolean = False
        Try
            Dim lang = System.Globalization.CultureInfo.CurrentUICulture.Name.ToLower()
            If lang.StartsWith("ja") Then
                isJapanese = True
            End If
        Catch
        End Try

        Dim lnkSponsor As New LinkLabel() With {
            .Text = If(isJapanese, "かっちゃんの大衆酒場the STAND", "Kacchan's Popular Pub the STAND"),
            .Location = New Point(15, 360),
            .Size = New Size(370, 20),
            .TextAlign = ContentAlignment.MiddleCenter,
            .LinkColor = Color.FromArgb(0, 180, 255),
            .ActiveLinkColor = Color.White,
            .VisitedLinkColor = Color.FromArgb(0, 180, 255),
            .Font = New Font("Consolas", 9.5F, FontStyle.Bold)
        }
        AddHandler lnkSponsor.LinkClicked, Sub()
                                               Try
                                                   Process.Start("https://katchan-the-stand.com/")
                                               Catch ex As Exception
                                                   MessageBox.Show("Could not open link: " & ex.Message)
                                               End Try
                                           End Sub
        Me.Controls.Add(lnkSponsor)

        Dim btnOk As New CyberButton() With {
            .Text = "OK",
            .Location = New Point(150, 395),
            .Size = New Size(100, 30),
            .GlowColor = Color.FromArgb(0, 210, 80),
            .ForeColor = Color.FromArgb(0, 210, 80)
        }
        AddHandler btnOk.Click, Sub()
                                    Me.Close()
                                End Sub
        Me.Controls.Add(btnOk)
    End Sub
End Class


