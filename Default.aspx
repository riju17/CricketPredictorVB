<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="_Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Cricket Match Predictor</title>
    <link href="Content/Styles.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="page-wrapper">
            <section class="app-card">
                <header class="app-header">
                    <h1>Cricket Match Predictor</h1>
                    <p>Pick match conditions and get a fun winner prediction in seconds.</p>
                </header>

                <asp:ValidationSummary
                    ID="ValidationSummary1"
                    runat="server"
                    CssClass="validation-summary"
                    HeaderText="Please correct these inputs:"
                    DisplayMode="BulletList" />

                <asp:Label ID="lblValidationMessage" runat="server" CssClass="inline-validation" Visible="false"></asp:Label>

                <section class="form-grid">
                    <div class="field-group">
                        <label for="txtTeamA">Team A</label>
                        <asp:TextBox ID="txtTeamA" runat="server" CssClass="input-control" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator
                            ID="rfvTeamA"
                            runat="server"
                            ControlToValidate="txtTeamA"
                            ErrorMessage="Team A name is required."
                            CssClass="field-error"
                            Display="Dynamic" />
                    </div>

                    <div class="field-group">
                        <label for="txtTeamB">Team B</label>
                        <asp:TextBox ID="txtTeamB" runat="server" CssClass="input-control" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator
                            ID="rfvTeamB"
                            runat="server"
                            ControlToValidate="txtTeamB"
                            ErrorMessage="Team B name is required."
                            CssClass="field-error"
                            Display="Dynamic" />
                    </div>

                    <div class="field-group">
                        <label for="ddlTossWinner">Toss Winner</label>
                        <asp:DropDownList ID="ddlTossWinner" runat="server" CssClass="input-control">
                            <asp:ListItem Text="Select toss winner" Value=""></asp:ListItem>
                            <asp:ListItem Text="Team A" Value="TeamA"></asp:ListItem>
                            <asp:ListItem Text="Team B" Value="TeamB"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvTossWinner"
                            runat="server"
                            ControlToValidate="ddlTossWinner"
                            InitialValue=""
                            ErrorMessage="Please select toss winner."
                            CssClass="field-error"
                            Display="Dynamic" />
                    </div>

                    <div class="field-group">
                        <label for="ddlBattingFirst">Batting First</label>
                        <asp:DropDownList ID="ddlBattingFirst" runat="server" CssClass="input-control">
                            <asp:ListItem Text="Select batting first team" Value=""></asp:ListItem>
                            <asp:ListItem Text="Team A" Value="TeamA"></asp:ListItem>
                            <asp:ListItem Text="Team B" Value="TeamB"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvBattingFirst"
                            runat="server"
                            ControlToValidate="ddlBattingFirst"
                            InitialValue=""
                            ErrorMessage="Please select batting first team."
                            CssClass="field-error"
                            Display="Dynamic" />
                    </div>

                    <div class="field-group field-full">
                        <label for="ddlVenueType">Venue Type</label>
                        <asp:DropDownList ID="ddlVenueType" runat="server" CssClass="input-control">
                            <asp:ListItem Text="Select venue type" Value=""></asp:ListItem>
                            <asp:ListItem Text="Neutral" Value="Neutral"></asp:ListItem>
                            <asp:ListItem Text="Home of Team A" Value="Home of Team A"></asp:ListItem>
                            <asp:ListItem Text="Home of Team B" Value="Home of Team B"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvVenueType"
                            runat="server"
                            ControlToValidate="ddlVenueType"
                            InitialValue=""
                            ErrorMessage="Please select venue type."
                            CssClass="field-error"
                            Display="Dynamic" />
                    </div>
                </section>

                <section class="button-row">
                    <asp:Button ID="btnPredict" runat="server" Text="Predict" CssClass="btn btn-primary" OnClick="btnPredict_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" CausesValidation="false" />
                </section>

                <asp:Panel ID="pnlResult" runat="server" CssClass="result-card" Visible="false">
                    <h2>Prediction Result</h2>
                    <div class="result-row">
                        <span class="result-label">Predicted Winner</span>
                        <asp:Label ID="lblWinner" runat="server" CssClass="result-value"></asp:Label>
                    </div>
                    <div class="result-row">
                        <span class="result-label">Win Probability</span>
                        <asp:Label ID="lblProbability" runat="server" CssClass="result-value"></asp:Label>
                    </div>
                    <div class="result-row">
                        <span class="result-label">Confidence</span>
                        <asp:Label ID="lblConfidence" runat="server" CssClass="confidence-badge"></asp:Label>
                    </div>
                    <div class="result-text">
                        <h3>Match Insight</h3>
                        <asp:Label ID="lblInsight" runat="server"></asp:Label>
                    </div>
                    <div class="result-text commentary">
                        <h3>Commentary</h3>
                        <asp:Label ID="lblCommentary" runat="server"></asp:Label>
                    </div>
                </asp:Panel>
            </section>
        </main>
    </form>
</body>
</html>
