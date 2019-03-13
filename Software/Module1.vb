Option Strict On

Module Module1
    Public Const HEADER1 As Byte = &HFF
    Public Const HEADER2 As Byte = &H55

    Public Const RX_BUFF_SIZE As Byte = 13
    Public Const TX_BUFF_SIZE As Byte = 7

	'Public flagRecibido As Boolean = False  'respuesta recibida
	'Public flagEsperando As Boolean = False 'esperando respuesta

	Public RxBuff(RX_BUFF_SIZE) As Byte     'RX buffer
	Public TxBuff(TX_BUFF_SIZE) As Byte     'TX buffer

	Public HexDataTx(3) As Byte             'store the value of hex send
	Public VisualDataTx(3) As Byte          'store the value of visual send

	Public Sub TxSend(ByVal TxArray() As Byte)
		Dim Sent As String
		Dim PulsLen As Byte

		'choose PulseLenght according to user selection
		If frmMain.rd16mS.Checked = True Then
			PulsLen = 16
		ElseIf frmmain.rd32mS.Checked = True Then
			PulsLen = 32
		ElseIf frmMain.rd48mS.Checked = True Then
			PulsLen = 48
		ElseIf frmMain.rd64mS.Checked = True Then
			PulsLen = 64
		End If

		'header
		TxBuff(0) = HEADER1         'place header on the first...
		TxBuff(1) = HEADER2         '...two possitions

		'data
		TxBuff(2) = TxArray(0)      'low
		TxBuff(3) = TxArray(1)      'mid
		TxBuff(4) = TxArray(2)      'high

		'pulse lenght and number
		TxBuff(5) = PulsLen                                     'store the pulse length
		TxBuff(6) = Convert.ToByte(frmMain.txtNumPulses.Value)  'store the number of pulses

		frmMain.Com.Write(TxBuff, 0, TX_BUFF_SIZE)  'send trough COM

		'------ print on textbox -----------
		Sent = "Sent: "

		For x As Integer = 0 To (TX_BUFF_SIZE - 1) Step 1
			Sent = Sent & "0x" & Hex(TxBuff(x)).PadLeft(2, "0"c) & " "
		Next

		frmMain.txtComm.Text = Sent & vbCrLf & vbCrLf & frmMain.txtComm.Text
		'-----------------------------------


	End Sub

	'Public Sub Enviar(ByRef Matriz() As Byte, ByVal Elementos As Integer)
	'       Dim Enviar As String

	'       '------ envia e imprime en el textbox -----------
	'       'frmMain.txtComm.Text = frmMain.txtComm.Text & "Enviado ---> "
	'       Enviar = "Enviado ---> "

	'       For x As Integer = 0 To Elementos - 1 Step 1
	'           frmMain.Com.Write(Matriz, x, 1)
	'           'frmMain.txtComm.Text = frmMain.txtComm.Text & "0x" & Hex(Matriz(x)) & " "
	'           'frmMain.txtComm.AppendText("0x" & Hex(Matriz(x)) & " ")
	'           Enviar = Enviar & "0x" & Hex(Matriz(x)) & " "
	'       Next

	'       'frmMain.txtComm.Text = frmMain.txtComm.Text & vbCrLf
	'       frmMain.txtComm.Text = Enviar & vbCrLf & frmMain.txtComm.Text
	'       '------------------------------------------------
	'   End Sub

	'Public Sub Analizar(ByVal Matriz() As Byte, ByRef frmMain As frmMain)
	'    Dim Data As Integer = Matriz(3)

	'End Sub

	'Public Sub Analizar2(ByVal Matriz() As Byte, ByRef frmMain As frmMain)
	'       Dim CadenaCorrecta As Boolean
	'       Dim Header As Integer   'int16
	'       Dim Lenght As Byte
	'       Dim Mode As Byte
	'       Dim Command As Integer  'int16
	'       Dim Checksum As Byte

	'       Header = (CInt(Matriz(0)) << 8) Or Matriz(1)    '0 y 1
	'       Lenght = Matriz(2)                              '2
	'       Mode = Matriz(3)                                '3
	'       Command = (CInt(Matriz(4)) << 8) Or Matriz(5)   '4 y 5
	'       'Command = Matriz(5)                         '4 y 5
	'       Checksum = Matriz(Lenght + 3)

	'       'comprueba que la cadena este correcta
	'       If Header = &HFF55 Then
	'           Dim Resta As Integer = &H100

	'           'calcula checksum
	'           For x As Byte = 2 To CByte(Lenght + 2)
	'               Resta = Resta - Matriz(x)
	'           Next

	'           Resta = Resta And &HFF  'checksum

	'           If Resta = Checksum Then
	'               CadenaCorrecta = True
	'           Else
	'               CadenaCorrecta = False
	'           End If
	'       End If

	'       If CadenaCorrecta = True Then

	'           Dim LenSong As Int32    'duracion en mS de la cancion
	'           Dim Elapsed As Int32    'tiempo transcurrido en mS

	'           LenSong = (CInt(Matriz(6)) << 24) Or (CInt(Matriz(7)) << 16) Or (CInt(Matriz(8)) << 8) Or Matriz(9)
	'           Elapsed = (CInt(Matriz(10)) << 24) Or (CInt(Matriz(11)) << 16) Or (CInt(Matriz(12)) << 8) Or Matriz(13)

	'       End If
	'   End Sub

	'   Public Function StringToByteArray(s As String) As Byte()
	'       ' remove any spaces from, e.g. "A0 20 34 34"
	'       s = s.Replace(" "c, "")
	'       ' make sure we have an even number of digits
	'       If (s.Length And 1) = 1 Then
	'           Throw New FormatException("Odd string length when even string length is required.")
	'       End If

	'       ' calculate the length of the byte array and dim an array to that
	'       Dim nBytes = s.Length \ 2
	'       Dim a(nBytes - 1) As Byte

	'       ' pick out every two bytes and convert them from hex representation
	'       For i = 0 To nBytes - 1
	'           a(i) = Convert.ToByte(s.Substring(i * 2, 2), 16)
	'       Next

	'       Return a

	'   End Function
End Module
