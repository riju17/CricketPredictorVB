Imports System
Imports System.Collections.Generic

Public Class PredictionResult
    Public Property PredictedWinner As String
    Public Property WinProbability As Integer
    Public Property Confidence As String
    Public Property Insight As String
    Public Property Commentary As String
End Class

Public Class PredictionEngine
    Private ReadOnly _random As Random

    Public Sub New()
        ' Time-based random is enough for this beginner-friendly demo.
        _random = New Random()
    End Sub

    Public Function PredictMatch(
        ByVal teamA As String,
        ByVal teamB As String,
        ByVal tossWinner As String,
        ByVal battingFirst As String,
        ByVal venueType As String) As PredictionResult

        Dim scoreTeamA As Integer = 50
        Dim scoreTeamB As Integer = 50

        If tossWinner = teamA Then
            scoreTeamA += 5
        ElseIf tossWinner = teamB Then
            scoreTeamB += 5
        End If

        If battingFirst = teamA Then
            scoreTeamA += 4
            scoreTeamB += 3 ' Team B will chase.
        ElseIf battingFirst = teamB Then
            scoreTeamB += 4
            scoreTeamA += 3 ' Team A will chase.
        End If

        Select Case venueType
            Case "Home of Team A"
                scoreTeamA += 8
            Case "Home of Team B"
                scoreTeamB += 8
        End Select

        scoreTeamA += _random.Next(-5, 6)
        scoreTeamB += _random.Next(-5, 6)

        If scoreTeamA = scoreTeamB Then
            scoreTeamA += _random.Next(0, 2)
            scoreTeamB += _random.Next(0, 2)
            If scoreTeamA = scoreTeamB Then
                scoreTeamA += 1
            End If
        End If

        Dim predictedWinner As String
        Dim rawWinProbability As Integer

        If scoreTeamA > scoreTeamB Then
            predictedWinner = teamA
            rawWinProbability = CalculateRawProbability(scoreTeamA, scoreTeamB)
        Else
            predictedWinner = teamB
            rawWinProbability = CalculateRawProbability(scoreTeamB, scoreTeamA)
        End If

        Dim finalWinProbability As Integer = Clamp(rawWinProbability, 35, 65)
        Dim confidence As String = GetConfidence(finalWinProbability)

        Dim insight As String = BuildInsight(teamA, teamB, tossWinner, battingFirst, venueType)
        Dim commentary As String = BuildCommentary(predictedWinner)

        Return New PredictionResult With {
            .PredictedWinner = predictedWinner,
            .WinProbability = finalWinProbability,
            .Confidence = confidence,
            .Insight = insight,
            .Commentary = commentary
        }
    End Function

    Private Function CalculateRawProbability(ByVal winnerScore As Integer, ByVal loserScore As Integer) As Integer
        Dim total As Integer = winnerScore + loserScore
        If total <= 0 Then
            Return 50
        End If

        Return CInt(Math.Round((winnerScore / CDbl(total)) * 100, MidpointRounding.AwayFromZero))
    End Function

    Private Function Clamp(ByVal value As Integer, ByVal minValue As Integer, ByVal maxValue As Integer) As Integer
        If value < minValue Then
            Return minValue
        End If

        If value > maxValue Then
            Return maxValue
        End If

        Return value
    End Function

    Private Function GetConfidence(ByVal probability As Integer) As String
        If probability <= 44 Then
            Return "Low"
        End If

        If probability <= 54 Then
            Return "Medium"
        End If

        Return "High"
    End Function

    Private Function BuildInsight(
        ByVal teamA As String,
        ByVal teamB As String,
        ByVal tossWinner As String,
        ByVal battingFirst As String,
        ByVal venueType As String) As String

        Dim insights As New List(Of String)()

        If tossWinner = battingFirst Then
            insights.Add("Toss advantage strengthened the batting-first game plan.")
        Else
            insights.Add("Toss advantage improved the chasing side's balance.")
        End If

        Select Case venueType
            Case "Home of Team A"
                insights.Add("Home conditions slightly favor " & teamA & ".")
            Case "Home of Team B"
                insights.Add("Home conditions slightly favor " & teamB & ".")
            Case Else
                insights.Add("Neutral venue makes the contest more open.")
        End Select

        If battingFirst = teamA Then
            insights.Add(teamA & " may try to build scoreboard pressure early.")
            insights.Add(teamB & " could benefit from a measured chase under lights.")
        Else
            insights.Add(teamB & " may try to build scoreboard pressure early.")
            insights.Add(teamA & " could benefit from a measured chase under lights.")
        End If

        insights.Add("Small momentum swings in the middle overs may decide the match.")
        insights.Add("Powerplay discipline and death-over execution remain key factors.")
        insights.Add("The matchup looks tactical, with toss and venue both influencing tempo.")

        Return insights(_random.Next(0, insights.Count))
    End Function

    Private Function BuildCommentary(ByVal winner As String) As String
        Dim commentaryLines As New List(Of String)() From {
            winner & " look set to edge this one with better match control.",
            "Momentum appears to be leaning toward " & winner & " tonight.",
            winner & " might close this out if they handle the middle overs smartly.",
            "This feels like a " & winner & " game if pressure moments go their way.",
            winner & " have the sharper balance on paper for this setup.",
            "Early breakthroughs could put " & winner & " firmly in command.",
            winner & " seem ready to capitalize on key turning points.",
            "If execution stays tidy, " & winner & " should finish on top.",
            winner & " carry a slight tactical edge into this matchup.",
            "Expect " & winner & " to push ahead when the game tightens."
        }

        Return commentaryLines(_random.Next(0, commentaryLines.Count))
    End Function
End Class
