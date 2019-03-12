'Imports System.Diagnostics

Public Class frmMain
	Dim Learning As Boolean         'tells if the remote is fixed of learning code
	Dim Buttons As Byte             'keeps the value of the buttons pressed
	Dim ButtonsLo As Byte           'keeps the low value of the butons pressed for 6ch remote
	Dim AddressHi As Byte           'keeps the address of the remote
	Dim AddressMi As Byte           'keeps the address of the remote
	Dim AddressLo As Byte           'keeps the address of the remote

	Private Sub frmMain_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Puertos()
		Activar()
		GetVisualValue()

		Call btnAbrir_Click(Nothing, Nothing)

		CheckForIllegalCrossThreadCalls = False

	End Sub

	Private Sub Puertos()
		cmbPuertos.Items.Clear()    'borra

		' Show all available COM ports.
		For Each sp As String In My.Computer.Ports.SerialPortNames
			cmbPuertos.Items.Add(sp)
		Next

		If cmbPuertos.Items.Count > 0 Then
			cmbPuertos.SelectedIndex = 0
		End If
	End Sub

	Private Sub btnAbrir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAbrir.Click

		Try
			'Com = My.Computer.Ports.OpenSerialPort(cmbPuertos.Text, 19200, IO.Ports.Parity.None, 8, 1)

			Com.Close()
			Com.PortName = cmbPuertos.Text
			'Com.BaudRate = 19200
			Com.BaudRate = 115200
			Com.Parity = IO.Ports.Parity.None
			Com.DataBits = 8
			Com.StopBits = 1
			Com.ReadTimeout = 1000
			Com.Open()

			'descarta el buffer
			Com.DiscardInBuffer()
			'Com.ReadLine()

		Catch ex As TimeoutException
			Debug.Print("Timeout Exception")
		Catch ex As InvalidCastException
			Debug.Print("Invalid Cast Exception")
		Catch ex As OverflowException
			Debug.Print("Overflow Exception")
		Catch
			Debug.Print("Excepcion no controlada")
			Call btnCerrar_Click()
			MsgBox("No se pudo abrir el puerto.", MsgBoxStyle.Exclamation)
		End Try

		Call Activar()  'habilita o deshabilita los controles segun haya abierto el puerto o no

	End Sub

	Private Sub btnCerrar_Click() Handles btnCerrar.Click
		Com.Close()
		Call Activar()  'desactiva todos los controles
		Call Puertos()  'vuelve a mirar los puertos disponibles
	End Sub

	Private Sub Activar()
		btnAbrir.Enabled = Not Com.IsOpen
		cmbPuertos.Enabled = Not Com.IsOpen
		btnCerrar.Enabled = Com.IsOpen

		grpCommunications.Enabled = Com.IsOpen
		grpChannels.Enabled = Com.IsOpen
		grpData.Enabled = Com.IsOpen
		grpTiming.Enabled = Com.IsOpen
		grpButtons.Enabled = Com.IsOpen
		grpAddress.Enabled = Com.IsOpen
		grpCfg.Enabled = Com.IsOpen
		grpVisualSend.Enabled = Com.IsOpen
		grpHexSend.Enabled = Com.IsOpen

	End Sub

	Private Sub btnLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
		txtComm.Text = ""

	End Sub

	Private Sub Com_DataReceived(ByVal sender As Object, ByVal e As System.IO.Ports.SerialDataReceivedEventArgs) Handles Com.DataReceived
		'Static Recibido As Byte         'valor recibido ahora
		'Static Anterior As Byte         'valor recibido antes
		'Static flagHeaderOK As Boolean  'flag indica si se recibio el header
		'Static RxLen As Integer         'bytes recibidos
		Dim x As Integer

		'--- Leer datos ---
		Try
			While Com.BytesToRead > 0
				'Anterior = Recibido
				'Recibido = Com.ReadByte
				'Debug.Print(Recibido)

				'If flagHeaderOK = True Then         'ya recibio el header
				'	If RxLen = 2 Then               'si se lee el 3º byte
				'		RxBuff(0) = HEADER1         'coloca el header en las dos primeras...
				'		RxBuff(1) = HEADER2         '...posiciones del buffer
				'		RxBuff(2) = Recibido
				'	Else
				'		RxBuff(RxLen) = Recibido    'coloca byte recibido en el siguiente espacio del buffer
				'	End If

				'	If RxLen = RX_BUFF_SIZE Then   'si el byte recibido es el ultimo
				'		Dim Received As String
				'		'------ imprime en el textbox -----------
				'		Received = "Received: "

				'		For x As Integer = 0 To (RX_BUFF_SIZE - 1) Step 1
				'			Received = Received & "0x" & Hex(RxBuff(x)).PadLeft(2, "0"c) & " "
				'		Next

				'		txtComm.Text = Received & vbCrLf & vbCrLf & txtComm.Text
				'		'----------------------------------------

				'		Call DecodeData()

				'		'resetea la recepcion
				'		RxLen = 0
				'		flagHeaderOK = False

				'		'Analizar(RxBuff, Me)           'analiza buffer
				'	Else
				'		RxLen = RxLen + 1   'suma una posicion a la recepcion
				'	End If
				'End If

				'If (Anterior = HEADER1) And (Recibido = HEADER2) Then
				'	flagHeaderOK = True
				'	RxLen = 2
				'End If

				'move all bytes one position down
				For x = 0 To (RX_BUFF_SIZE - 1) Step 1
					RxBuff(x) = RxBuff(x + 1)
				Next

				'save received byte on last position
				RxBuff(RX_BUFF_SIZE - 1) = Com.ReadByte
				Debug.Print("0x" & Hex(RxBuff(RX_BUFF_SIZE - 1)).PadLeft(2, "0"))   'show received on console

				'if first two bytes match header then decode data
				If (RxBuff(0) = HEADER1) And (RxBuff(1) = HEADER2) Then
					Dim Received As String
					'------ print on textbox -----------
					Received = "Received: "

					For x = 0 To (RX_BUFF_SIZE - 1) Step 1
						Received = Received & "0x" & Hex(RxBuff(x)).PadLeft(2, "0"c) & " "
					Next

					txtComm.Text = Received & vbCrLf & vbCrLf & txtComm.Text
					'-----------------------------------

					Call DecodeData()
				End If

			End While

		Catch ex As TimeoutException
			Debug.Print("Timeout Exception")
		Catch ex As InvalidCastException
			Debug.Print("Invalid Cast Exception")
		Catch ex As OverflowException
			Debug.Print("Overflow Exception")
		Catch
			Debug.Print("Excepcion no controlada")
			'Call btnCerrar_Click()
		End Try
		'------------------
	End Sub

	Private Sub DecodeData()
		lbRcvDat.Text = "0b " & Convert.ToString(RxBuff(2), 2).PadLeft(8, "0"c) & " " & Convert.ToString(RxBuff(3), 2).PadLeft(8, "0"c) & " " & Convert.ToString(RxBuff(4), 2).PadLeft(8, "0"c) & " (0x " & Hex(RxBuff(2)).PadLeft(2, "0"c) & " " & Hex(RxBuff(3)).PadLeft(2, "0"c) & " " & Hex(RxBuff(4)).PadLeft(2, "0"c) & ")"

		Buttons = RxBuff(2) >> 4    'only to check if its a learning remote
		ButtonsLo = RxBuff(3) >> 4  'only for 6ch remotes

		'check if its a learning o fixed code remote
		If (Buttons = 1) Or (Buttons = 2) Or (Buttons = 4) Or (Buttons = 8) Then
			Learning = True
			lbCode.Text = "Learning (4 bits buttons / 20 bits address)"
			lbOrder.Text = "     | Btn |              Address              |"
			lbPattern.Text = "D3 ~ D0 / A19 ~ A0 <- LSB sent first"

		Else
			Learning = False

			If rb4CH.Checked = True Then
				lbPattern.Text = "D0 ~ D3 / A7 ~ A0 <- LSB sent first"
				lbCode.Text = "Fixed (8 bits buttons / 16 bits address)"
				lbOrder.Text = "     |     Btn     |          Address          |"
			End If

			If rb6CH.Checked = True Then
				lbPattern.Text = "D0 ~ D5 / A5 ~ A0 <- LSB sent first"
				lbCode.Text = "Fixed (12 bits buttons / 12 bits address)"
				lbOrder.Text = "     |         Btn          |     Address      |"
			End If

			If rb8CH.Checked = True Then
				lbPattern.Text = "Data / A7 ~ A0 <- LSB sent first"
				lbCode.Text = "Fixed (8 bits buttons / 16 bits address)"
				lbOrder.Text = "     |     Btn     |          Address          |"
			End If
			Buttons = RxBuff(2)
		End If

		'BUTTON DECODING -------------------------
		Dim State As Integer

		'reset values
		'If rb8CH.Checked = True Then
		btnD7.BackColor = Color.White
		btnD6.BackColor = Color.White
		btnD5.BackColor = Color.White
		btnD4.BackColor = Color.White
		'End If

		'If rb6CH.Checked = True Then
		'	btnD5.BackColor = Color.White
		'	btnD4.BackColor = Color.White
		'End If

		btnD3.BackColor = Color.White
		btnD2.BackColor = Color.White
		btnD1.BackColor = Color.White
		btnD0.BackColor = Color.White


		If Learning = False Then '--- decode fixed code button ---
			'show visual representation of 4ch buttons
			If rb4CH.Checked = True Then
				lbBtn.Text = "0b " & Convert.ToString(Buttons, 2).PadLeft(8, "0"c) & " (0x " & Hex(Buttons).PadLeft(2, "0"c) & ")"

				For Index As Byte = 0 To 6 Step 2
					State = (Buttons >> Index) And 3

					If State = 3 Then
						Select Case Index
							Case 0
								btnD3.BackColor = Color.Green
							Case 2
								btnD2.BackColor = Color.Green
							Case 4
								btnD1.BackColor = Color.Green
							Case 6
								btnD0.BackColor = Color.Green
						End Select
					End If
				Next
			End If

			'show visual representation of 6ch buttons
			If rb6CH.Checked = True Then
				lbBtn.Text = "0b " & Convert.ToString(Buttons, 2).PadLeft(8, "0"c) & " " & Convert.ToString(ButtonsLo, 2).PadLeft(4, "0"c) & " (0x " & Hex(Buttons).PadLeft(2, "0"c) & " " & Hex(ButtonsLo).PadLeft(1, "0"c) & ")"

				For Index As Byte = 0 To 6 Step 2
					State = (Buttons >> Index) And 3

					If State = 3 Then
						Select Case Index
							Case 0
								btnD3.BackColor = Color.Green
							Case 2
								btnD2.BackColor = Color.Green
							Case 4
								btnD1.BackColor = Color.Green
							Case 6
								btnD0.BackColor = Color.Green
						End Select
					End If
				Next

				For Index As Byte = 0 To 2 Step 2
					State = (ButtonsLo >> Index) And 3

					If State = 3 Then
						Select Case Index
							Case 0
								btnD5.BackColor = Color.Green
							Case 2
								btnD4.BackColor = Color.Green
						End Select
					End If
				Next
			End If

			'show visual representation of 8ch buttons
			If rb8CH.Checked = True Then
				Dim Val8Ch = 0

				lbBtn.Text = "0b " & Convert.ToString(Buttons, 2).PadLeft(8, "0"c) & " (0x " & Hex(Buttons).PadLeft(2, "0"c) & ")"

				For Index As Byte = 0 To 6 Step 2
					State = (Buttons >> Index) And 3

					If State = 3 Then
						If chk8CHinv.Checked = False Then

							Select Case Index
								Case 0
									Val8Ch = Val8Ch + 8
								Case 2
									Val8Ch = Val8Ch + 4
								Case 4
									Val8Ch = Val8Ch + 2
								Case 6
									Val8Ch = Val8Ch + 1
							End Select
						Else
							Select Case Index
								Case 0
									Val8Ch = Val8Ch + 1
								Case 2
									Val8Ch = Val8Ch + 2
								Case 4
									Val8Ch = Val8Ch + 4
								Case 6
									Val8Ch = Val8Ch + 8
							End Select
						End If
					End If

				Next

				Select Case Val8Ch
					Case 1
						btnD0.BackColor = Color.Green
					Case 2
						btnD1.BackColor = Color.Green
					Case 3
						btnD2.BackColor = Color.Green
					Case 4
						btnD3.BackColor = Color.Green
					Case 5
						btnD4.BackColor = Color.Green
					Case 6
						btnD5.BackColor = Color.Green
					Case 7
						btnD6.BackColor = Color.Green
					Case 8
						btnD7.BackColor = Color.Green
				End Select
			End If
		Else '--- decode learning code buttons ---
			lbBtn.Text = "0b " & Convert.ToString(Buttons, 2).PadLeft(4, "0"c) & " (0x " & Hex(Buttons) & ")"

			Select Case Buttons
				Case 1
					btnD0.BackColor = Color.Green
				Case 2
					btnD1.BackColor = Color.Green
				Case 4
					btnD2.BackColor = Color.Green
				Case 8
					btnD3.BackColor = Color.Green
			End Select
		End If

		'ADDRESS DECODING -------------------------
		AddressHi = RxBuff(2) And 15    'only used if its learning remote

		If rb6CH.Checked = False Then
			AddressMi = RxBuff(3)
		Else
			AddressMi = RxBuff(3) And 15
		End If

		AddressLo = RxBuff(4)

		If Learning = False Then    '12 or 16 bits wide
			If rb6CH.Checked = True Then    '6ch remote / 12 bits wide address
				'binary part
				lbAddr.Text = "0b " & Convert.ToString(AddressMi, 2).PadLeft(4, "0"c) & " " & Convert.ToString(AddressLo, 2).PadLeft(8, "0"c)
				'hex part
				lbAddr.Text = lbAddr.Text & " (0x " & Hex(AddressMi).PadLeft(1, "0"c) & " " & Hex(AddressLo).PadLeft(2, "0"c) & ")"
			Else    '4ch or 8ch remote / 16 bits wide address
				'binary part
				lbAddr.Text = "0b " & Convert.ToString(AddressMi, 2).PadLeft(8, "0"c) & " " & Convert.ToString(AddressLo, 2).PadLeft(8, "0"c)
				'hex part
				lbAddr.Text = lbAddr.Text & " (0x " & Hex(AddressMi).PadLeft(2, "0"c) & " " & Hex(AddressLo).PadLeft(2, "0"c) & ")"
			End If

		Else    '20 bits wide
			'binary part
			lbAddr.Text = "0b " & Convert.ToString(AddressHi, 2).PadLeft(4, "0"c) & " " & Convert.ToString(AddressMi, 2).PadLeft(8, "0"c) & " " & Convert.ToString(AddressLo, 2).PadLeft(8, "0"c)
			'hex part
			lbAddr.Text = lbAddr.Text & " (0x " & Hex(AddressHi) & " " & Hex(AddressMi).PadLeft(2, "0"c) & " " & Hex(AddressLo).PadLeft(2, "0"c) & ")"
		End If

		'SHOW FIXED CODE ADDRESS -----------------
		grpAddr_Paint(Nothing, Nothing)

		'SHOW TIMING -----------------------------
		Dim TotTime As Integer = (CInt(RxBuff(5)) << 24) Or (CInt(RxBuff(6)) << 16) Or (CInt(RxBuff(7)) << 8) Or RxBuff(8)
		Dim TBS As Integer = (CInt(RxBuff(9)) << 24) Or (CInt(RxBuff(10)) << 16) Or (CInt(RxBuff(11)) << 8) Or RxBuff(12)

		'lbTotTime.Text = TotTime.ToString("N0") & " uS / " & (TotTime.ToString / 1000).ToString("N2") & " mS"
		lbTotTime.Text = (TotTime.ToString / 1000).ToString("N2") & " mS"
		'lbBitTime.Text = (TotTime / 32).ToString("N0") & " uS / " & (TotTime.ToString / 32 / 1000).ToString("N2") & " mS"
		lbBitTime.Text = (TotTime / 32).ToString("N0") & " uS"
		'lbSyncTime.Text = (TotTime / 32 * 8).ToString("N0") & " uS / " & (TotTime.ToString / 32 * 8 / 1000).ToString("N2") & " mS"
		lbSyncTime.Text = (TotTime.ToString / 32 * 8 / 1000).ToString("N2") & " mS"
		lbTBS.Text = (TBS.ToString / 1000).ToString("N2") & " mS"

		If Learning = True Then
			lbOscClk.Text = (TotTime / 4096).ToString("N0") & " uS"
		Else
			lbOscClk.Text = (TotTime / 16384).ToString("N0") & " or " & (TotTime / 512).ToString("N0") & " uS"
		End If

	End Sub

	Private Sub grpAddr_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles grpAddress.Paint
		Dim CountTo As Integer = IIf(Learning = False, 7, 9)    'count up to 7 or 9, used on the FOR loops

		'drawing constants
		Const GrpCeroX As Integer = 5
		Const GrpCeroY As Integer = 15

		Dim CeroX As Integer = GrpCeroX + IIf(Learning = False, 20, 15)
		Const CeroY As Integer = GrpCeroY + 20
		Dim MaxX As Integer = grpAddress.Width - GrpCeroX - 5
		Dim MaxY As Integer = grpAddress.Height - GrpCeroY - 5

		Const SqWidth As Integer = 10
		Const SqHeight As Integer = 10
		Dim SepX As Integer = IIf(Learning = False, 5, 3)
		Const SepY As Integer = 5

		Dim LbHeight As Integer = lbAddr1.Height
		Dim LbWidth As Integer = lbAddr1.Width

		'drawing tools
		Dim myGraphic As System.Drawing.Graphics = Me.grpAddress.CreateGraphics()
		Dim ClearBrush As New SolidBrush(Color.FromKnownColor(KnownColor.Control))
		Dim GrayBrush As New SolidBrush(Color.DarkGray)
		Dim RedBrush As New SolidBrush(Color.Red)

		'draw red box inside group
		'myGraphic.DrawRectangle(Pens.Red, GrpCeroX, GrpCeroY, MaxX, MaxY)

		'clean groupbox
		myGraphic.FillRectangle(ClearBrush, GrpCeroX, GrpCeroY, MaxX, MaxY)

		'position pin labels
		lbAddr9.Visible = Learning
		lbAddr10.Visible = Learning

		If chkInvPins.Checked = False Then
			lbAddr1.Location = New Point(CeroX + SqWidth * 0 + SepX * 0, CeroY - LbHeight)
			lbAddr2.Location = New Point(CeroX + SqWidth * 1 + SepX * 1, CeroY - LbHeight)
			lbAddr3.Location = New Point(CeroX + SqWidth * 2 + SepX * 2, CeroY - LbHeight)
			lbAddr4.Location = New Point(CeroX + SqWidth * 3 + SepX * 3, CeroY - LbHeight)
			lbAddr5.Location = New Point(CeroX + SqWidth * 4 + SepX * 4, CeroY - LbHeight)
			lbAddr6.Location = New Point(CeroX + SqWidth * 5 + SepX * 5, CeroY - LbHeight)
			lbAddr7.Location = New Point(CeroX + SqWidth * 6 + SepX * 6 + SqWidth / 2 - lbAddr7.Width / 2, CeroY - LbHeight)
			lbAddr8.Location = New Point(CeroX + SqWidth * 7 + SepX * 7 + SqWidth / 2 - lbAddr8.Width / 2, CeroY - LbHeight)
			If (Learning = True) Then
				lbAddr9.Location = New Point(CeroX + SqWidth * 8 + SepX * 8 + SqWidth / 2 - lbAddr9.Width / 2, CeroY - LbHeight)
				lbAddr10.Location = New Point(CeroX + SqWidth * 9 + SepX * 9 + SqWidth / 2 - lbAddr10.Width / 2, CeroY - LbHeight)
			End If

		Else
			If (Learning = True) Then
				lbAddr10.Location = New Point(CeroX + SqWidth * 0 + SepX * 0 + SqWidth / 2 - lbAddr10.Width / 2, CeroY - LbHeight)
				lbAddr9.Location = New Point(CeroX + SqWidth * 1 + SepX * 1 + SqWidth / 2 - lbAddr9.Width / 2, CeroY - LbHeight)
				lbAddr8.Location = New Point(CeroX + SqWidth * 2 + SepX * 2, CeroY - LbHeight)
				lbAddr7.Location = New Point(CeroX + SqWidth * 3 + SepX * 3, CeroY - LbHeight)
				lbAddr6.Location = New Point(CeroX + SqWidth * 4 + SepX * 4, CeroY - LbHeight)
				lbAddr5.Location = New Point(CeroX + SqWidth * 5 + SepX * 5, CeroY - LbHeight)
				lbAddr4.Location = New Point(CeroX + SqWidth * 6 + SepX * 6, CeroY - LbHeight)
				lbAddr3.Location = New Point(CeroX + SqWidth * 7 + SepX * 7, CeroY - LbHeight)
				lbAddr2.Location = New Point(CeroX + SqWidth * 8 + SepX * 8, CeroY - LbHeight)
				lbAddr1.Location = New Point(CeroX + SqWidth * 9 + SepX * 9, CeroY - LbHeight)
			Else
				lbAddr8.Location = New Point(CeroX + SqWidth * 0 + SepX * 0, CeroY - LbHeight)
				lbAddr7.Location = New Point(CeroX + SqWidth * 1 + SepX * 1, CeroY - LbHeight)
				lbAddr6.Location = New Point(CeroX + SqWidth * 2 + SepX * 2, CeroY - LbHeight)
				lbAddr5.Location = New Point(CeroX + SqWidth * 3 + SepX * 3, CeroY - LbHeight)
				lbAddr4.Location = New Point(CeroX + SqWidth * 4 + SepX * 4, CeroY - LbHeight)
				lbAddr3.Location = New Point(CeroX + SqWidth * 5 + SepX * 5, CeroY - LbHeight)
				lbAddr2.Location = New Point(CeroX + SqWidth * 6 + SepX * 6, CeroY - LbHeight)
				lbAddr1.Location = New Point(CeroX + SqWidth * 7 + SepX * 7, CeroY - LbHeight)
			End If

		End If

		'position H/L labels
		If chkInvHL.Checked = False Then
			lbAddrH.Location = New Point(CeroX - LbWidth - IIf(Learning = False, 5, 3), CeroY)
			lbAddrL.Location = New Point(CeroX - LbWidth - IIf(Learning = False, 5, 3), CeroY + SqHeight * 2 + SepY)
		Else
			lbAddrL.Location = New Point(CeroX - LbWidth - IIf(Learning = False, 5, 3), CeroY)
			lbAddrH.Location = New Point(CeroX - LbWidth - IIf(Learning = False, 5, 3), CeroY + SqHeight * 2 + SepY)
		End If

		'draw empty squares
		For x As Integer = 0 To CountTo Step 1
			myGraphic.DrawRectangle(Pens.Gray, CeroX + (x * SepX) + (x * SqWidth), CeroY, SqWidth - 1, SqHeight - 1)
			myGraphic.DrawRectangle(Pens.Gray, CeroX + (x * SepX) + (x * SqWidth), CeroY + SqHeight + SepY, SqWidth - 1, SqHeight - 1)
			myGraphic.DrawRectangle(Pens.Gray, CeroX + (x * SepX) + (x * SqWidth), CeroY + SqHeight + SepY + SqHeight + SepY, SqWidth - 1, SqHeight - 1)
		Next

		'draw filled squares
		Dim BitPair As Byte
		Dim PairCounter As Byte
		Dim WorkingPairCounter As Byte

		For PairCounter = 0 To CountTo Step 1
			'inverse pins checked
			If chkInvPins.Checked = True Then
				WorkingPairCounter = CountTo - PairCounter
			Else
				WorkingPairCounter = PairCounter
			End If

			'choose byte
			'If WorkingPairCounter < 4 Then
			'	BitPair = ((RxBuff(4) >> (WorkingPairCounter * 2)) And 3)
			'ElseIf WorkingPairCounter < 8 Then
			'	BitPair = ((RxBuff(3) >> (WorkingPairCounter - 4) * 2) And 3)
			'Else
			'	BitPair = ((RxBuff(2) >> (WorkingPairCounter - 8) * 2) And 3)
			'End If

			If WorkingPairCounter < 4 Then
				BitPair = (AddressLo >> (WorkingPairCounter * 2)) And 3
			ElseIf WorkingPairCounter < 8 Then
				BitPair = (AddressMi >> (WorkingPairCounter - 4) * 2) And 3
			Else
				BitPair = (AddressHi >> (WorkingPairCounter - 8) * 2) And 3
			End If

			'inverse H/L if checked
			If chkInvHL.Checked = True Then
				If BitPair = 0 Then
					BitPair = 3
				ElseIf BitPair = 3 Then
					BitPair = 0
				End If
			End If

			Select Case BitPair
				Case 0  'bit pair is LOW (0b00)
					myGraphic.FillRectangle(GrayBrush, CeroX + (PairCounter * SepX) + (PairCounter * SqWidth), CeroY + SepY + SqHeight, SqWidth, SqHeight * 2 + SepY)
				Case 1  'bit pair is from a learning remote (0b01). Fixed code dont use this bit pair
					myGraphic.FillRectangle(RedBrush, CeroX + (PairCounter * SepX) + (PairCounter * SqWidth), CeroY + SepY + SqHeight, SqWidth, SqHeight)
				Case 2  'bit pair is FLOAT (010)
					myGraphic.FillRectangle(GrayBrush, CeroX + (PairCounter * SepX) + (PairCounter * SqWidth), CeroY + SepY + SqHeight, SqWidth, SqHeight)
				Case 3  'bit pair is HIGH (0b11)
					myGraphic.FillRectangle(GrayBrush, CeroX + (PairCounter * SepX) + (PairCounter * SqWidth), CeroY, SqWidth, SqHeight * 2 + SepY)
			End Select
		Next

		'remove pins 7 and 8 from address drawing
		If rb6CH.Checked = True Then
			lbAddr7.Visible = False
			lbAddr8.Visible = False

			'erase pin 7 and 8 from drawing
			If chkInvPins.Checked = False Then
				myGraphic.FillRectangle(ClearBrush, CeroX + (6 * SqWidth + 6 * SepX), CeroY, (2 * SqWidth + 1 * SepX), (3 * SqHeight + 2 * SepY))
			Else
				myGraphic.FillRectangle(ClearBrush, CeroX, CeroY, (2 * SqWidth + 1 * SepX), (3 * SqHeight + 2 * SepY))
			End If

		Else
			lbAddr7.Visible = True
			lbAddr8.Visible = True
		End If

		myGraphic.Dispose()
	End Sub

	Private Sub chkInvHL_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkInvHL.CheckedChanged
		grpAddr_Paint(Nothing, Nothing)
	End Sub

	Private Sub chkInvPins_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkInvPins.CheckedChanged
		grpAddr_Paint(Nothing, Nothing)
	End Sub

	Private Sub rbChannels_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb4CH.CheckedChanged, rb6CH.CheckedChanged, rb8CH.CheckedChanged
		If rb4CH.Checked = True Then
			'change color of receiving buttons
			btnD4.BackColor = Color.FromKnownColor(KnownColor.Control)
			btnD5.BackColor = Color.FromKnownColor(KnownColor.Control)
			btnD6.BackColor = Color.FromKnownColor(KnownColor.Control)
			btnD7.BackColor = Color.FromKnownColor(KnownColor.Control)

			'uncheck sending buttons D4, D5, D6 and D7
			chkD4.Checked = False
			chkD5.Checked = False
			chkD6.Checked = False
			chkD7.Checked = False

			'disable corresponding sending buttons
			chkD4.Enabled = False
			chkD5.Enabled = False
			chkD6.Enabled = False
			chkD7.Enabled = False

			'enable address bits 7 and 8
			pnl7.Enabled = True
			pnl8.Enabled = True

			'enable visual send learning checkbox
			chkLearning.Enabled = True

		ElseIf rb6CH.Checked = True Then
			'change color of receiving buttons
			btnD4.BackColor = Color.White
			btnD5.BackColor = Color.White
			btnD6.BackColor = Color.FromKnownColor(KnownColor.Control)
			btnD7.BackColor = Color.FromKnownColor(KnownColor.Control)

			'uncheck sending buttons D6 and D7
			chkD6.Checked = False
			chkD7.Checked = False

			'enable corresponding sending buttons
			chkD4.Enabled = True
			chkD5.Enabled = True
			chkD6.Enabled = False
			chkD7.Enabled = False

			'disable address bits 7 and 8
			pnl7.Enabled = False
			pnl8.Enabled = False

			'disable visual send learning checkbox
			chkLearning.Enabled = False
			chkLearning.Checked = False

		ElseIf rb8CH.Checked = True Then
			'change color of receiving buttons
			btnD4.BackColor = Color.White
			btnD5.BackColor = Color.White
			btnD6.BackColor = Color.White
			btnD7.BackColor = Color.White

			'enable corresponding sending buttons
			chkD4.Enabled = True
			chkD5.Enabled = True
			chkD6.Enabled = True
			chkD7.Enabled = True

			'enable address bits 7 and 8
			pnl7.Enabled = True
			pnl8.Enabled = True

			'disable visual send learning checkbox
			chkLearning.Enabled = False
			chkLearning.Checked = False
		End If

		chk8CHinv.Enabled = rb8CH.Checked

		If sender.Checked = True Then
			DecodeData()
		End If

		GetVisualValue()
	End Sub

	'Private Sub rb4CH_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb4CH.CheckedChanged
	'	'change color of receiving buttons
	'	btnD4.BackColor = Color.FromKnownColor(KnownColor.Control)
	'	btnD5.BackColor = Color.FromKnownColor(KnownColor.Control)
	'	btnD6.BackColor = Color.FromKnownColor(KnownColor.Control)
	'	btnD7.BackColor = Color.FromKnownColor(KnownColor.Control)

	'	'uncheck buttons
	'	chkD4.Checked = False
	'	chkD5.Checked = False
	'	chkD6.Checked = False
	'	chkD7.Checked = False

	'	'enable corresponding sending buttons
	'	chkD4.Enabled = False
	'	chkD5.Enabled = False
	'	chkD6.Enabled = False
	'	chkD7.Enabled = False

	'	'enable address bits 7 and 8
	'	pnl7.Enabled = True
	'	pnl8.Enabled = True

	'	'enable visual send checkbox
	'	chkLearning.Enabled = True

	'	If rb4CH.Checked = True Then
	'		DecodeData()
	'	End If

	'	GetVisualValue()
	'End Sub

	'Private Sub rb6CH_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb6CH.CheckedChanged
	'	'change color of receiving buttons
	'	btnD4.BackColor = Color.White
	'	btnD5.BackColor = Color.White
	'	btnD6.BackColor = Color.FromKnownColor(KnownColor.Control)
	'	btnD7.BackColor = Color.FromKnownColor(KnownColor.Control)

	'	'uncheck buttons
	'	chkD6.Checked = False
	'	chkD7.Checked = False

	'	'disable address bits 7 and 8
	'	pnl7.Enabled = False
	'	pnl8.Enabled = False

	'	'enable corresponding sending buttons
	'	chkD4.Enabled = True
	'	chkD5.Enabled = True
	'	chkD6.Enabled = False
	'	chkD7.Enabled = False

	'	'disable visual send checkbox
	'	chkLearning.Enabled = False
	'	chkLearning.Checked = False

	'	If rb6CH.Checked = True Then
	'		DecodeData()
	'	End If
	'End Sub

	'Private Sub rb8CH_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb8CH.CheckedChanged
	'	'change color of receiving buttons
	'	btnD4.BackColor = Color.White
	'	btnD5.BackColor = Color.White
	'	btnD6.BackColor = Color.White
	'	btnD7.BackColor = Color.White

	'	'enable corresponding sending buttons
	'	chkD4.Enabled = True
	'	chkD5.Enabled = True
	'	chkD6.Enabled = True
	'	chkD7.Enabled = True

	'	'enable address bits 7 and 8
	'	pnl7.Enabled = True
	'	pnl8.Enabled = True

	'	'disable visual send checkbox
	'	chkLearning.Enabled = False
	'	chkLearning.Checked = False

	'	If rb8CH.Checked = True Then
	'		chk8CHinv.Enabled = True
	'		DecodeData()
	'	Else
	'		chk8CHinv.Enabled = False
	'	End If
	'End Sub

	Private Sub chk8CHinv_CheckedChanged(sender As Object, e As EventArgs) Handles chk8CHinv.CheckedChanged
		DecodeData()
		GetVisualValue()
	End Sub

	Private Sub txtHexSend_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHexSend.KeyPress
		'only allow hex characters
		If (e.KeyChar >= "0") And (e.KeyChar <= "9") Then
			'allowed, nothing to do
		ElseIf (e.KeyChar >= "a") And (e.KeyChar <= "f") Then
			e.KeyChar = Char.ToUpper(e.KeyChar) 'convert to upper case
		ElseIf (e.KeyChar >= "A") And (e.KeyChar <= "F") Then
			'allowed, nothing to do
		ElseIf e.KeyChar = Convert.ToChar(Keys.Back) Then
			'allowed, nothing to do
		Else
			e.Handled = True
		End If
	End Sub

	Private Sub txtHexSend_LostFocus(sender As Object, e As EventArgs) Handles txtHexSend.LostFocus
		txtHexSend.Text = txtHexSend.Text.Replace(" ", "")  'remove spaces

		Dim AddZeros As Byte = 6 - txtHexSend.Text.Length
		'Dim x As Byte = 0

		'For x = 0 To AddZeros - 1 Step 1
		'    txtHexSend.Text = txtHexSend.Text.Insert(0, "0")
		'    'txtHexSend.Text = "0" & txtHexSend.Text
		'Next x
		Select Case AddZeros
			Case 1
				txtHexSend.Text = txtHexSend.Text.Insert(0, "0")
			Case 2
				txtHexSend.Text = txtHexSend.Text.Insert(0, "00")
			Case 3
				txtHexSend.Text = txtHexSend.Text.Insert(0, "000")
			Case 4
				txtHexSend.Text = txtHexSend.Text.Insert(0, "0000")
			Case 5
				txtHexSend.Text = txtHexSend.Text.Insert(0, "00000")
			Case 6
				txtHexSend.Text = txtHexSend.Text.Insert(0, "000000")

		End Select

		txtHexSend.MaxLength = 8
		txtHexSend.Text = txtHexSend.Text.Insert(2, " ")
		txtHexSend.Text = txtHexSend.Text.Insert(5, " ")
	End Sub

	Private Sub txtHexSend_GotFocus(sender As Object, e As EventArgs) Handles txtHexSend.GotFocus
		txtHexSend.Text = txtHexSend.Text.Replace(" ", "")  'remove spaces
		txtHexSend.MaxLength = 6
	End Sub

	Private Sub btnHexClear_Click(sender As Object, e As EventArgs) Handles btnHexClear.Click
		txtHexSend.Text = ""
		txtHexSend.Focus()

	End Sub

	Private Sub btnHexSend_Click(sender As Object, e As EventArgs) Handles btnHexSend.Click
		Dim s As String = txtHexSend.Text
		Dim Sent As String
		Dim PulsLen As Byte

		'remove any spaces from, e.g. "A0 20 34 34"
		s = s.Replace(" "c, "")

		'make sure we have an even number of digits
		If (s.Length And 1) = 1 Then
			Throw New FormatException("Odd string length when even string length is required.")
		End If

		'calculate the length of the byte array and dim an array to that
		Dim nBytes = s.Length \ 2
		Dim txBuff(TX_BUFF_SIZE) As Byte

		txBuff(0) = HEADER1         'place header on the first...
		txBuff(1) = HEADER2         '...two possitions

		'pick out every two bytes and convert them from hex representation
		For i = 0 To nBytes - 1
			txBuff(i + 2) = Convert.ToByte(s.Substring(i * 2, 2), 16)
		Next

		'choose PulseLenght according to user selection
		If rd16mS.Checked = True Then
			PulsLen = 16
		ElseIf rd32mS.Checked = True Then
			PulsLen = 32
		ElseIf rd48mS.Checked = True Then
			PulsLen = 48
		ElseIf rd64mS.Checked = True Then
			PulsLen = 64
		End If

		txBuff(5) = PulsLen             'store the pulse length
		txBuff(6) = txtNumPulses.Value  'store the number of pulses

		Com.Write(txBuff, 0, TX_BUFF_SIZE)  'send trough COM

		'------ print on textbox -----------
		Sent = "Sent: "

		For x As Integer = 0 To (TX_BUFF_SIZE - 1) Step 1
			Sent = Sent & "0x" & Hex(txBuff(x)).PadLeft(2, "0"c) & " "
		Next

		txtComm.Text = Sent & vbCrLf & vbCrLf & txtComm.Text
		'-----------------------------------
	End Sub

	Private Sub chkLearning_CheckedChanged(sender As Object, e As EventArgs) Handles chkLearning.CheckedChanged
		'enable or disable the learning floating option (red dot) in the radio buttons
		rbA1Fl.Enabled = chkLearning.Checked
		rbA2Fl.Enabled = chkLearning.Checked
		rbA3Fl.Enabled = chkLearning.Checked
		rbA4Fl.Enabled = chkLearning.Checked
		rbA5Fl.Enabled = chkLearning.Checked
		rbA6Fl.Enabled = chkLearning.Checked
		rbA7Fl.Enabled = chkLearning.Checked
		rbA8Fl.Enabled = chkLearning.Checked

		'enable or disable the 9 and 10th address possitions
		pnl9.Enabled = chkLearning.Checked
		pnl10.Enabled = chkLearning.Checked

		'if any of the radio buttons is in the red dot possion, and learning is unchecked, then change rb to fixed learning option
		If chkLearning.Checked = False Then
			If rbA1Fl.Checked = True Then
				rbA1F.Checked = True
			End If
			If rbA2Fl.Checked = True Then
				rbA2F.Checked = True
			End If
			If rbA3Fl.Checked = True Then
				rbA3F.Checked = True
			End If
			If rbA4Fl.Checked = True Then
				rbA4F.Checked = True
			End If
			If rbA5Fl.Checked = True Then
				rbA5F.Checked = True
			End If
			If rbA6Fl.Checked = True Then
				rbA6F.Checked = True
			End If
			If rbA7Fl.Checked = True Then
				rbA7F.Checked = True
			End If
			If rbA8Fl.Checked = True Then
				rbA8F.Checked = True
			End If
		End If

		GetVisualValue()
	End Sub

	Private Sub GetVisualValue()
		Dim Data(3) As Byte
		Dim tmp As Byte

		'A0
		If rbA1L.Checked = True Then        'low
			tmp = &B0
		ElseIf rbA1Fl.Checked = True Then   'learning float
			tmp = &B1
		ElseIf rbA1F.Checked = True Then    'float
			tmp = &B10
		ElseIf rbA1H.Checked = True Then    'high
			tmp = &B11
		End If

		Data(0) = tmp

		'A1
		If rbA2L.Checked = True Then        'low
			tmp = &B0
		ElseIf rbA2Fl.Checked = True Then   'learning float
			tmp = &B1
		ElseIf rbA2F.Checked = True Then    'float
			tmp = &B10
		ElseIf rbA2H.Checked = True Then    'high
			tmp = &B11
		End If

		Data(0) = (tmp << 2) Or Data(0)

		'A2
		If rbA3L.Checked = True Then        'low
			tmp = &B0
		ElseIf rbA3Fl.Checked = True Then   'learning float
			tmp = &B1
		ElseIf rbA3F.Checked = True Then    'float
			tmp = &B10
		ElseIf rbA3H.Checked = True Then    'high
			tmp = &B11
		End If

		Data(0) = (tmp << 4) Or Data(0)

		'A3
		If rbA4L.Checked = True Then        'low
			tmp = &B0
		ElseIf rbA4Fl.Checked = True Then   'learning float
			tmp = &B1
		ElseIf rbA4F.Checked = True Then    'float
			tmp = &B10
		ElseIf rbA4H.Checked = True Then    'high
			tmp = &B11
		End If

		Data(0) = (tmp << 6) Or Data(0)

		'A4
		If rbA5L.Checked = True Then        'low
			tmp = &B0
		ElseIf rbA5Fl.Checked = True Then   'learning float
			tmp = &B1
		ElseIf rbA5F.Checked = True Then    'float
			tmp = &B10
		ElseIf rbA5H.Checked = True Then    'high
			tmp = &B11
		End If

		Data(1) = tmp Or Data(1)

		'A5
		If rbA6L.Checked = True Then        'low
			tmp = &B0
		ElseIf rbA6Fl.Checked = True Then   'learning float
			tmp = &B1
		ElseIf rbA6F.Checked = True Then    'float
			tmp = &B10
		ElseIf rbA6H.Checked = True Then    'high
			tmp = &B11
		End If

		Data(1) = (tmp << 2) Or Data(1)

		'for 6ch we dont need A6 and A7
		If rb6CH.Checked = False Then
			'A6
			If rbA7L.Checked = True Then        'low
				tmp = &B0
			ElseIf rbA7Fl.Checked = True Then   'learning float
				tmp = &B1
			ElseIf rbA7F.Checked = True Then    'float
				tmp = &B10
			ElseIf rbA7H.Checked = True Then    'high
				tmp = &B11
			End If

			Data(1) = (tmp << 4) Or Data(1)

			'A7
			If rbA8L.Checked = True Then        'low
				tmp = &B0
			ElseIf rbA8Fl.Checked = True Then   'learning float
				tmp = &B1
			ElseIf rbA8F.Checked = True Then    'float
				tmp = &B10
			ElseIf rbA8H.Checked = True Then    'high
				tmp = &B11
			End If

			Data(1) = (tmp << 6) Or Data(1)

		Else    'for 6ch we use D4 and D5
			tmp = IIf(chkD4.Checked = True, &B11000000, 0)      'D4
			tmp = tmp + IIf(chkD5.Checked = True, &B110000, 0)  'D5

			Data(1) = (tmp << 4) Or Data(1)
		End If

		'learning remote has A8 and A9 address
		If chkLearning.Checked = True Then
			'A8
			If rbA9L.Checked = True Then        'low
				tmp = &B0
			ElseIf rbA9Fl.Checked = True Then   'learning float
				tmp = &B1
			ElseIf rbA9F.Checked = True Then    'float
				tmp = &B10
			ElseIf rbA9H.Checked = True Then    'high
				tmp = &B11
			End If

			Data(2) = tmp Or Data(2)

			'A9
			If rbA10L.Checked = True Then       'low
				tmp = &B0
			ElseIf rbA10Fl.Checked = True Then       'learning float
				tmp = &B1
			ElseIf rbA10F.Checked = True Then   'float
				tmp = &B10
			ElseIf rbA10H.Checked = True Then   'high
				tmp = &B11
			End If

			Data(2) = (tmp << 2) Or Data(2)

			'buttons
			tmp = IIf(chkD0.Checked = True, 1, 0)       'D0
			tmp = tmp + IIf(chkD1.Checked = True, 2, 0) 'D1
			tmp = tmp + IIf(chkD2.Checked = True, 4, 0) 'D2
			tmp = tmp + IIf(chkD3.Checked = True, 8, 0) 'D3

			Data(2) = (tmp << 4) Or Data(2)
		Else
			'4ch and 6ch buttons
			If rb8CH.Checked = False Then
				tmp = IIf(chkD0.Checked = True, &B11000000, 0)      'D0
				tmp = tmp + IIf(chkD1.Checked = True, &B110000, 0)  'D1
				tmp = tmp + IIf(chkD2.Checked = True, &B1100, 0)    'D2
				tmp = tmp + IIf(chkD3.Checked = True, &B11, 0)      'D3

			Else
				'non inverted 8ch
				If chk8CHinv.Checked = False Then
					tmp = IIf(chkD7.Checked = True, &B11, 0)            'D7
					tmp = IIf(chkD6.Checked = True, &B1100, tmp)        'D6
					tmp = IIf(chkD5.Checked = True, &B1111, tmp)        'D5
					tmp = IIf(chkD4.Checked = True, &B110000, tmp)      'D4
					tmp = IIf(chkD3.Checked = True, &B110011, tmp)      'D3
					tmp = IIf(chkD2.Checked = True, &B111100, tmp)      'D2
					tmp = IIf(chkD1.Checked = True, &B111111, tmp)      'D1
					tmp = IIf(chkD0.Checked = True, &B11000000, tmp)    'D0
				Else    'inverted 8ch
					tmp = IIf(chkD0.Checked = True, &B11, 0)            'D0
					tmp = IIf(chkD1.Checked = True, &B1100, tmp)        'D1
					tmp = IIf(chkD2.Checked = True, &B1111, tmp)        'D2
					tmp = IIf(chkD3.Checked = True, &B110000, tmp)      'D3
					tmp = IIf(chkD4.Checked = True, &B110011, tmp)      'D4
					tmp = IIf(chkD5.Checked = True, &B111100, tmp)      'D5
					tmp = IIf(chkD6.Checked = True, &B111111, tmp)      'D6
					tmp = IIf(chkD7.Checked = True, &B11000000, tmp)    'D7
				End If

			End If

			Data(2) = tmp
		End If

		lbHexVisualSend.Text = "0x " & Hex(Data(2)).PadLeft(2, "0") & " " & Hex(Data(1)).PadLeft(2, "0") & " " & Hex(Data(0)).PadLeft(2, "0")

	End Sub

	Private Sub btnVisualSend_Click(sender As Object, e As EventArgs) Handles btnVisualSend.Click
		GetVisualValue()
	End Sub

	Private Sub chkButtons_Click(sender As Object, e As EventArgs) Handles chkD0.Click, chkD1.Click, chkD2.Click, chkD3.Click, chkD4.Click, chkD5.Click, chkD6.Click, chkD7.Click
		'8ch only allow one button at a time
		If rb8CH.Checked = True Then
			Dim state As Boolean = sender.checked   'save new state

			'uncheck all buttons
			chkD0.Checked = False
			chkD1.Checked = False
			chkD2.Checked = False
			chkD3.Checked = False
			chkD4.Checked = False
			chkD5.Checked = False
			chkD6.Checked = False
			chkD7.Checked = False

			sender.checked = state  'restore state
		End If

		GetVisualValue()    'show hex value
	End Sub

	Private Sub rbAddr(sender As Object, e As EventArgs) Handles rbA1H.Click, rbA2H.Click, rbA3H.Click, rbA4H.Click, rbA5H.Click, rbA6H.Click, rbA7H.Click, rbA8H.Click, rbA9H.Click, rbA10H.Click,
																	rbA1F.Click, rbA2F.Click, rbA3F.Click, rbA4F.Click, rbA5F.Click, rbA6F.Click, rbA7F.Click, rbA8F.Click, rbA9F.Click, rbA10F.Click,
																	rbA1Fl.Click, rbA2Fl.Click, rbA3Fl.Click, rbA4Fl.Click, rbA5Fl.Click, rbA6Fl.Click, rbA7Fl.Click, rbA8Fl.Click, rbA9Fl.Click, rbA10Fl.Click,
																	rbA1L.Click, rbA2L.Click, rbA3L.Click, rbA4L.Click, rbA5L.Click, rbA6L.Click, rbA7L.Click, rbA8L.Click, rbA9L.Click, rbA10L.Click


		GetVisualValue()    'show hex value
	End Sub
End Class



