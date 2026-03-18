Imports System
Imports System.Web.UI

Partial Class _Default
    Inherits Page

    Private ReadOnly _predictionEngine As New PredictionEngine()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            pnlResult.Visible = False
            lblValidationMessage.Visible = False
        End If
    End Sub

    Protected Sub btnPredict_Click(ByVal sender As Object, ByVal e As EventArgs)
        lblValidationMessage.Visible = False

        ' Basic field validators (RequiredFieldValidator controls)
        Page.Validate()
        If Not Page.IsValid Then
            pnlResult.Visible = False
            Return
        End If

        Dim teamA As String = txtTeamA.Text.Trim()
        Dim teamB As String = txtTeamB.Text.Trim()

        ' Custom validation rules kept out of markup for beginner readability.
        If String.Equals(teamA, teamB, StringComparison.OrdinalIgnoreCase) Then
            ShowValidationError("Team A and Team B cannot be the same.")
            pnlResult.Visible = False
            Return
        End If

        Dim tossWinnerSelection As String = ddlTossWinner.SelectedValue
        Dim battingFirstSelection As String = ddlBattingFirst.SelectedValue
        Dim venueType As String = ddlVenueType.SelectedValue

        If tossWinnerSelection <> "TeamA" AndAlso tossWinnerSelection <> "TeamB" Then
            ShowValidationError("Toss winner must be Team A or Team B.")
            pnlResult.Visible = False
            Return
        End If

        If battingFirstSelection <> "TeamA" AndAlso battingFirstSelection <> "TeamB" Then
            ShowValidationError("Please select batting first team.")
            pnlResult.Visible = False
            Return
        End If

        Dim tossWinner As String = If(tossWinnerSelection = "TeamA", teamA, teamB)
        Dim battingFirst As String = If(battingFirstSelection = "TeamA", teamA, teamB)

        Dim result As PredictionResult = _predictionEngine.PredictMatch(teamA, teamB, tossWinner, battingFirst, venueType)

        lblWinner.Text = result.PredictedWinner
        lblProbability.Text = result.WinProbability.ToString() & "%"
        lblConfidence.Text = result.Confidence
        lblInsight.Text = result.Insight
        lblCommentary.Text = result.Commentary

        pnlResult.Visible = True
    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As EventArgs)
        txtTeamA.Text = String.Empty
        txtTeamB.Text = String.Empty

        ddlTossWinner.SelectedIndex = 0
        ddlBattingFirst.SelectedIndex = 0
        ddlVenueType.SelectedIndex = 0

        lblWinner.Text = String.Empty
        lblProbability.Text = String.Empty
        lblConfidence.Text = String.Empty
        lblInsight.Text = String.Empty
        lblCommentary.Text = String.Empty

        lblValidationMessage.Text = String.Empty
        lblValidationMessage.Visible = False

        pnlResult.Visible = False
    End Sub

    Private Sub ShowValidationError(ByVal message As String)
        lblValidationMessage.Text = message
        lblValidationMessage.Visible = True
    End Sub
End Class
