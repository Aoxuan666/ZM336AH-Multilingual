using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ZMSYSTEM.Control
{
    public class TextBoxAttachedProperties
    {
        //private static  MatchType Type = MatchType.Non;
        //public static bool GetIsNonZeroInt(DependencyObject obj)
        //{
        //    return (bool)obj.GetValue(IsNonZeroIntProperty);
        //}
        //public static void SetIsNonZeroInt(DependencyObject obj, bool value)
        //{
        //    obj.SetValue(IsNonZeroIntProperty, value);
        //}

        //public static readonly DependencyProperty IsNonZeroIntProperty =
        //   DependencyProperty.RegisterAttached("IsNonZeroInt", typeof(bool), typeof(TextBox), new PropertyMetadata(false,
        //       (s, e) =>
        //       {
        //           if (s is TextBox textBox)
        //           {
        //               textBox.SetValue(InputMethod.IsInputMethodEnabledProperty, !(bool)e.NewValue);
        //               textBox.PreviewTextInput -= TxtInput1;
        //               if ((bool)e.NewValue)
        //               {
        //                   textBox.PreviewTextInput += TxtInput1;
        //               }
        //           }
        //       }));


        public static MatchType GetMatch(DependencyObject obj)
        {
            return (MatchType)obj.GetValue(MatchProperty);
        }
        public static void SetMatch(DependencyObject obj, MatchType value)
        {
            obj.SetValue(MatchProperty, value);
        }

        public static readonly DependencyProperty MatchProperty =
           DependencyProperty.RegisterAttached("Match", typeof(MatchType), typeof(TextBox), new PropertyMetadata(MatchType.Non,
               (s, e) =>
               {
                   if (s is TextBox textBox)
                   {
                       textBox.SetValue(InputMethod.IsInputMethodEnabledProperty, false);
                       textBox.PreviewTextInput -= TxtInput;
                       if ((MatchType)e.NewValue != MatchType.Non )
                       {
                           textBox.PreviewTextInput += TxtInput;
                       }
                       else if((MatchType)e.NewValue == MatchType.FloatLength )
                       {
                           textBox.PreviewTextInput += TxtInput2;
                       }
                   }
               }));

        private static void TxtInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null) return;

            e.Handled = !Common.RegexMatch.IsNonZeroInt(textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
        }
        private static void TxtInput2(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null) return;
            e.Handled = !Common.RegexMatch.PositiveFloat(textBox.Text.Insert(
                            textBox.SelectionStart, e.Text), 2);
        }
    }

}
