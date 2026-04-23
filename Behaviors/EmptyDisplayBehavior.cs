using System;
using System.ComponentModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace OddsConverter.Behaviors
{
    public class EmptyDisplayBehavior : Behavior<Border>
    {
        public string LabelName { get; set; } = string.Empty;

        Color? _originalColor;
        Label? _label;
        Border? _bindable;

        protected override void OnAttachedTo(Border bindable)
        {
            base.OnAttachedTo(bindable);
            _bindable = bindable;
            _originalColor = bindable.BackgroundColor;

            if (string.IsNullOrEmpty(LabelName)) return;

            try
            {
                _label = bindable.FindByName<Label>(LabelName);
                if (_label != null)
                {
                    _label.PropertyChanged += LabelPropertyChanged;
                    UpdateBackground(_label.Text);
                }
            }
            catch
            {
                
            }
        }

        protected override void OnDetachingFrom(Border bindable)
        {
            base.OnDetachingFrom(bindable);
            if (_label != null)
            {
                _label.PropertyChanged -= LabelPropertyChanged;
            }
            _label = null;
            _bindable = null;
        }

        void LabelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Label.Text) && sender is Label l)
            {
                UpdateBackground(l.Text);
            }
        }

        void UpdateBackground(string? text)
        {
            if (_bindable == null) return;

            var resources = Application.Current?.Resources;
            Color primary = Color.FromArgb("#512BD4");
            Color gray = Color.FromArgb("#404040");

            try
            {
                if (resources != null)
                {
                    if (resources.ContainsKey("Primary"))
                    {
                        var r = resources["Primary"];
                        if (r is Color rc) primary = rc;
                        else if (r is Microsoft.Maui.Controls.SolidColorBrush scb) primary = scb.Color;
                    }

                    if (resources.ContainsKey("PrimaryBrush") && resources["PrimaryBrush"] is Microsoft.Maui.Controls.SolidColorBrush pbrush)
                    {
                        primary = pbrush.Color;
                    }

                    if (resources.ContainsKey("Gray600"))
                    {
                        var r2 = resources["Gray600"];
                        if (r2 is Color rc2) gray = rc2;
                        else if (r2 is Microsoft.Maui.Controls.SolidColorBrush scb2) gray = scb2.Color;
                    }
                }
            }
            catch
            {

            }

            if (string.IsNullOrEmpty(text) || text == "-")
            {
                _bindable.BackgroundColor = gray;
            }
            else
            {
                _bindable.BackgroundColor = primary;
            }
        }
    }
}
