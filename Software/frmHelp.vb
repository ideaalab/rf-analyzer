Public Class frmHelp
	Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		rtbHelp.Rtf = My.Resources.Help
	End Sub
End Class