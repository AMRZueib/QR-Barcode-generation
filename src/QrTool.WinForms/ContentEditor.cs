using QrTool.Core.Payloads;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace barcode_Form
{
    /// <summary>
    /// Selects a structured content type, shows only its fields, and validates them live.
    /// </summary>
    public sealed class ContentEditor : UserControl
    {
        private enum ContentKind
        {
            Text,
            Url,
            Wifi,
            Email,
            Phone,
            Sms,
            Geo,
            VCard
        }

        private static readonly Font LabelFont = new("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Font FieldFont = new("Segoe UI", 10.5F);
        private static readonly Font TextFont = new("Segoe UI", 14F);
        private static readonly Font ErrorFont = new("Segoe UI", 8.25F);

        private readonly ComboBox cmbType = new();
        private readonly Panel pnlFields = new();
        private readonly Label lblValidation = new();

        private readonly TextBox txtText = CreateTextBox(multiline: true, TextFont);
        private readonly TextBox txtUrl = CreateTextBox(false, FieldFont);
        private readonly TextBox txtSsid = CreateTextBox(false, FieldFont);
        private readonly TextBox txtWifiPassword = CreateTextBox(false, FieldFont);
        private readonly ComboBox cmbWifiSecurity = new();
        private readonly CheckBox chkHidden = new();
        private readonly TextBox txtEmailAddress = CreateTextBox(false, FieldFont);
        private readonly TextBox txtEmailSubject = CreateTextBox(false, FieldFont);
        private readonly TextBox txtEmailBody = CreateTextBox(false, FieldFont);
        private readonly TextBox txtPhone = CreateTextBox(false, FieldFont);
        private readonly TextBox txtSmsNumber = CreateTextBox(false, FieldFont);
        private readonly TextBox txtSmsMessage = CreateTextBox(false, FieldFont);
        private readonly TextBox txtLatitude = CreateTextBox(false, FieldFont);
        private readonly TextBox txtLongitude = CreateTextBox(false, FieldFont);
        private readonly TextBox txtFirstName = CreateTextBox(false, FieldFont);
        private readonly TextBox txtLastName = CreateTextBox(false, FieldFont);
        private readonly TextBox txtOrganization = CreateTextBox(false, FieldFont);
        private readonly TextBox txtVCardPhone = CreateTextBox(false, FieldFont);
        private readonly TextBox txtVCardEmail = CreateTextBox(false, FieldFont);
        private readonly TextBox txtVCardUrl = CreateTextBox(false, FieldFont);
        private readonly TextBox txtStreet = CreateTextBox(false, FieldFont);
        private readonly TextBox txtCity = CreateTextBox(false, FieldFont);
        private readonly TextBox txtRegion = CreateTextBox(false, FieldFont);
        private readonly TextBox txtPostalCode = CreateTextBox(false, FieldFont);
        private readonly TextBox txtCountry = CreateTextBox(false, FieldFont);

        private readonly Dictionary<ContentKind, Control> fieldPanels = new();

        public ContentEditor()
        {
            txtWifiPassword.UseSystemPasswordChar = true;
            SuspendLayout();

            BackColor = Color.Transparent;
            AutoScaleMode = AutoScaleMode.Inherit;
            Margin = new Padding(0);
            Padding = new Padding(0);

            cmbType.Dock = DockStyle.Fill;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Font = FieldFont;
            cmbType.Margin = new Padding(3);
            cmbType.Items.AddRange(new object[]
            {
                Loc.T("ContentType.Text"),
                Loc.T("ContentType.Url"),
                Loc.T("ContentType.Wifi"),
                Loc.T("ContentType.Email"),
                Loc.T("ContentType.Phone"),
                Loc.T("ContentType.Sms"),
                Loc.T("ContentType.Geo"),
                Loc.T("ContentType.VCard")
            });

            cmbWifiSecurity.Dock = DockStyle.Fill;
            cmbWifiSecurity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWifiSecurity.Font = FieldFont;
            cmbWifiSecurity.Margin = new Padding(3);
            cmbWifiSecurity.Items.AddRange(new object[]
            {
                Loc.T("Wifi.SecurityWpa"),
                Loc.T("Wifi.SecurityWep"),
                Loc.T("Wifi.SecurityNone")
            });

            chkHidden.AutoSize = true;
            chkHidden.Font = FieldFont;
            chkHidden.ForeColor = Color.Gainsboro;
            chkHidden.Margin = new Padding(3);
            chkHidden.Text = Loc.T("Wifi.Hidden");

            var root = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                RowCount = 3
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            var tlpType = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 6),
                RowCount = 1
            };
            tlpType.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpType.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var lblType = new Label
            {
                Dock = DockStyle.Fill,
                Font = LabelFont,
                ForeColor = Color.Gainsboro,
                Margin = new Padding(3),
                Text = Loc.T("Content.TypeLabel"),
                TextAlign = ContentAlignment.MiddleRight
            };

            tlpType.Controls.Add(lblType, 0, 0);
            tlpType.Controls.Add(cmbType, 1, 0);

            pnlFields.AutoScroll = true;
            pnlFields.BackColor = Color.Transparent;
            pnlFields.Dock = DockStyle.Fill;
            pnlFields.Margin = new Padding(0);

            lblValidation.Dock = DockStyle.Fill;
            lblValidation.Font = ErrorFont;
            lblValidation.ForeColor = Color.Gold;
            lblValidation.Margin = new Padding(0);
            lblValidation.TextAlign = ContentAlignment.MiddleRight;

            root.Controls.Add(tlpType, 0, 0);
            root.Controls.Add(pnlFields, 0, 1);
            root.Controls.Add(lblValidation, 0, 2);
            Controls.Add(root);

            BuildFieldPanels();
            HookLiveValidation();

            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            cmbType.SelectedIndex = 0;

            Loc.ApplyDirection(this);
            Loc.ApplyAccessibility(this);

            ResumeLayout(performLayout: true);
        }

        /// <summary>The current validation message shown under the fields.</summary>
        public string ValidationMessage => lblValidation.Text;

        /// <summary>Focuses the first input of the selected content type.</summary>
        public void FocusFirstInput() =>
            pnlFields.SelectNextControl(null, forward: true, tabStopOnly: true, nested: true, wrap: true);

        /// <summary>Builds the selected payload and exposes any validation error in the label.</summary>
        public bool TryGetPayload(out IQrPayload payload)
        {
            if (!HasAnyInput())
            {
                payload = null;
                lblValidation.Text = "⚠ " + RequiredMessage(SelectedKind);
                return false;
            }

            return TryBuildPayload(out payload);
        }

        private ContentKind SelectedKind =>
            cmbType.SelectedIndex >= 0 ? (ContentKind)cmbType.SelectedIndex : ContentKind.Text;

        private void BuildFieldPanels()
        {
            var textPanel = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RowCount = 1
            };
            textPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            textPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            textPanel.Controls.Add(txtText, 0, 0);
            fieldPanels[ContentKind.Text] = textPanel;

            fieldPanels[ContentKind.Url] = CreateFormPanel((Loc.T("Field.Url"), txtUrl));

            fieldPanels[ContentKind.Wifi] = CreateFormPanel(
                (Loc.T("Field.Ssid"), txtSsid),
                (Loc.T("Field.Password"), txtWifiPassword),
                (Loc.T("Field.Security"), cmbWifiSecurity),
                (Loc.T("Field.Hidden"), chkHidden));

            fieldPanels[ContentKind.Email] = CreateFormPanel(
                (Loc.T("Field.EmailAddress"), txtEmailAddress),
                (Loc.T("Field.Subject"), txtEmailSubject),
                (Loc.T("Field.Body"), txtEmailBody));

            fieldPanels[ContentKind.Phone] = CreateFormPanel((Loc.T("Field.PhoneNumber"), txtPhone));

            fieldPanels[ContentKind.Sms] = CreateFormPanel(
                (Loc.T("Field.PhoneNumber"), txtSmsNumber),
                (Loc.T("Field.Message"), txtSmsMessage));

            fieldPanels[ContentKind.Geo] = CreateFormPanel(
                (Loc.T("Field.Latitude"), txtLatitude),
                (Loc.T("Field.Longitude"), txtLongitude));

            fieldPanels[ContentKind.VCard] = CreateFormPanel(
                (Loc.T("Field.FirstName"), txtFirstName),
                (Loc.T("Field.LastName"), txtLastName),
                (Loc.T("Field.Organization"), txtOrganization),
                (Loc.T("Field.Phone"), txtVCardPhone),
                (Loc.T("Field.Email"), txtVCardEmail),
                (Loc.T("Field.Website"), txtVCardUrl),
                (Loc.T("Field.Street"), txtStreet),
                (Loc.T("Field.City"), txtCity),
                (Loc.T("Field.Region"), txtRegion),
                (Loc.T("Field.PostalCode"), txtPostalCode),
                (Loc.T("Field.Country"), txtCountry));
        }

        private static TableLayoutPanel CreateFormPanel(params (string Label, Control Control)[] fields)
        {
            var panel = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Dock = DockStyle.Top,
                Margin = new Padding(0),
                Padding = new Padding(0),
                RowCount = fields.Length
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            for (var index = 0; index < fields.Length; index++)
            {
                var label = new Label
                {
                    Dock = DockStyle.Fill,
                    Font = LabelFont,
                    ForeColor = Color.Gainsboro,
                    Margin = new Padding(3, 6, 3, 3),
                    Text = fields[index].Label,
                    TextAlign = ContentAlignment.MiddleRight
                };

                fields[index].Control.Dock = DockStyle.Fill;

                panel.Controls.Add(label, 0, index);
                panel.Controls.Add(fields[index].Control, 1, index);
                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            return panel;
        }

        private static TextBox CreateTextBox(bool multiline, Font font) => new()
        {
            AcceptsReturn = multiline,
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = font,
            ForeColor = Color.Black,
            Margin = new Padding(3),
            Multiline = multiline,
            ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None
        };

        private void HookLiveValidation()
        {
            foreach (var textBox in new[]
                     {
                         txtText, txtUrl, txtSsid, txtWifiPassword, txtEmailAddress, txtEmailSubject,
                         txtEmailBody, txtPhone, txtSmsNumber, txtSmsMessage, txtLatitude, txtLongitude,
                         txtFirstName, txtLastName, txtOrganization, txtVCardPhone, txtVCardEmail,
                         txtVCardUrl, txtStreet, txtCity, txtRegion, txtPostalCode, txtCountry
                     })
            {
                textBox.TextChanged += (_, _) => UpdateValidation();
            }

            cmbWifiSecurity.SelectedIndexChanged += (_, _) => UpdateValidation();
            chkHidden.CheckedChanged += (_, _) => UpdateValidation();
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelectedPanel();
            UpdateValidation();
        }

        private void ShowSelectedPanel()
        {
            var kind = SelectedKind;

            pnlFields.SuspendLayout();
            pnlFields.Controls.Clear();

            var panel = fieldPanels[kind];
            panel.Dock = kind == ContentKind.Text ? DockStyle.Fill : DockStyle.Top;
            pnlFields.Controls.Add(panel);

            pnlFields.ResumeLayout(performLayout: true);
        }

        private void UpdateValidation()
        {
            if (!HasAnyInput())
            {
                lblValidation.Text = string.Empty;
                return;
            }

            TryBuildPayload(out _);
        }

        private bool TryBuildPayload(out IQrPayload payload)
        {
            try
            {
                payload = BuildPayload();
                _ = payload.ToContent();
                lblValidation.Text = string.Empty;
                return true;
            }
            catch (ArgumentException ex)
            {
                payload = null;
                lblValidation.Text = "⚠ " + ValidationMessageFor(SelectedKind, ex);
                return false;
            }
        }

        private IQrPayload BuildPayload()
        {
            switch (SelectedKind)
            {
                case ContentKind.Text:
                    return new TextPayload(txtText.Text.Trim());

                case ContentKind.Url:
                    return new UrlPayload(txtUrl.Text);

                case ContentKind.Wifi:
                    return new WifiPayload(
                        txtSsid.Text.Trim(),
                        txtWifiPassword.Text,
                        SecurityFromIndex(),
                        chkHidden.Checked);

                case ContentKind.Email:
                    return new EmailPayload(
                        txtEmailAddress.Text.Trim(),
                        txtEmailSubject.Text,
                        txtEmailBody.Text);

                case ContentKind.Phone:
                    return new PhonePayload(txtPhone.Text);

                case ContentKind.Sms:
                    return new SmsPayload(txtSmsNumber.Text, txtSmsMessage.Text);

                case ContentKind.Geo:
                    if (!double.TryParse(
                            txtLatitude.Text.Trim(),
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out var latitude) ||
                        !double.TryParse(
                            txtLongitude.Text.Trim(),
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out var longitude))
                    {
                        throw new ArgumentException(Loc.T("Validation.GeoFormat"));
                    }

                    return new GeoPayload(latitude, longitude);

                case ContentKind.VCard:
                    var firstName = txtFirstName.Text.Trim();
                    var lastName = txtLastName.Text.Trim();

                    if (firstName.Length == 0 && lastName.Length == 0)
                    {
                        throw new ArgumentException(Loc.T("Validation.VCardName"));
                    }

                    return new VCardPayload(
                        firstName,
                        lastName,
                        EmptyToNull(txtOrganization.Text),
                        EmptyToNull(txtVCardPhone.Text),
                        EmptyToNull(txtVCardEmail.Text),
                        EmptyToNull(txtVCardUrl.Text),
                        HasAddress()
                            ? new VCardAddress(
                                txtStreet.Text.Trim(),
                                txtCity.Text.Trim(),
                                txtRegion.Text.Trim(),
                                txtPostalCode.Text.Trim(),
                                txtCountry.Text.Trim())
                            : null);

                default:
                    throw new ArgumentOutOfRangeException(nameof(SelectedKind));
            }
        }

        private WifiSecurity SecurityFromIndex() => cmbWifiSecurity.SelectedIndex switch
        {
            1 => WifiSecurity.Wep,
            2 => WifiSecurity.NoPass,
            _ => WifiSecurity.Wpa
        };

        private bool HasAnyInput() => SelectedKind switch
        {
            ContentKind.Text => !string.IsNullOrWhiteSpace(txtText.Text),
            ContentKind.Url => !string.IsNullOrWhiteSpace(txtUrl.Text),
            ContentKind.Wifi => !string.IsNullOrWhiteSpace(txtSsid.Text) ||
                                !string.IsNullOrWhiteSpace(txtWifiPassword.Text),
            ContentKind.Email => !string.IsNullOrWhiteSpace(txtEmailAddress.Text) ||
                                 !string.IsNullOrWhiteSpace(txtEmailSubject.Text) ||
                                 !string.IsNullOrWhiteSpace(txtEmailBody.Text),
            ContentKind.Phone => !string.IsNullOrWhiteSpace(txtPhone.Text),
            ContentKind.Sms => !string.IsNullOrWhiteSpace(txtSmsNumber.Text) ||
                               !string.IsNullOrWhiteSpace(txtSmsMessage.Text),
            ContentKind.Geo => !string.IsNullOrWhiteSpace(txtLatitude.Text) ||
                               !string.IsNullOrWhiteSpace(txtLongitude.Text),
            ContentKind.VCard => !string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                                 !string.IsNullOrWhiteSpace(txtLastName.Text) ||
                                 !string.IsNullOrWhiteSpace(txtOrganization.Text) ||
                                 !string.IsNullOrWhiteSpace(txtVCardPhone.Text) ||
                                 !string.IsNullOrWhiteSpace(txtVCardEmail.Text) ||
                                 !string.IsNullOrWhiteSpace(txtVCardUrl.Text) ||
                                 HasAddress(),
            _ => false
        };

        private bool HasAddress() =>
            !string.IsNullOrWhiteSpace(txtStreet.Text) ||
            !string.IsNullOrWhiteSpace(txtCity.Text) ||
            !string.IsNullOrWhiteSpace(txtRegion.Text) ||
            !string.IsNullOrWhiteSpace(txtPostalCode.Text) ||
            !string.IsNullOrWhiteSpace(txtCountry.Text);

        private static string RequiredMessage(ContentKind kind) => kind switch
        {
            ContentKind.Text => Loc.T("Validation.RequiredText"),
            ContentKind.Url => Loc.T("Validation.RequiredUrl"),
            ContentKind.Wifi => Loc.T("Validation.RequiredWifi"),
            ContentKind.Email => Loc.T("Validation.RequiredEmail"),
            ContentKind.Phone => Loc.T("Validation.RequiredPhone"),
            ContentKind.Sms => Loc.T("Validation.RequiredSms"),
            ContentKind.Geo => Loc.T("Validation.RequiredGeo"),
            ContentKind.VCard => Loc.T("Validation.RequiredVCard"),
            _ => Loc.T("Validation.RequiredDefault")
        };

        private static string ValidationMessageFor(ContentKind kind, ArgumentException exception)
        {
            if (!Loc.IsRightToLeft)
            {
                return exception.Message;
            }

            return kind switch
            {
                ContentKind.Text => Loc.T("Validation.InvalidText"),
                ContentKind.Url => Loc.T("Validation.UrlInvalid"),
                ContentKind.Wifi => Loc.T("Validation.InvalidWifi"),
                ContentKind.Email => Loc.T("Validation.EmailInvalid"),
                ContentKind.Phone => Loc.T("Validation.InvalidPhone"),
                ContentKind.Sms => Loc.T("Validation.InvalidSms"),
                ContentKind.Geo => Loc.T("Validation.InvalidGeo"),
                ContentKind.VCard => Loc.T("Validation.InvalidVCard"),
                _ => Loc.T("Validation.InvalidData")
            };
        }

        private static string EmptyToNull(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
