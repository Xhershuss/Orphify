using SpotifyEditor.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using SpotifyEditor.ViewModel.Nodes;
using System.Diagnostics;
using System.Windows;

namespace SpotifyEditor.Model
{



    public class ExecutionStatusModel:BindableBase
    {


        private static readonly Lazy<ExecutionStatusModel> _lazy = new Lazy<ExecutionStatusModel>(() => new ExecutionStatusModel());

        public static ExecutionStatusModel Instance => _lazy.Value;

        private ExecutionStatusModel() { }

        private ExecutionStatus executionStatusIndicator;
        public ExecutionStatus ExecutionStatusIndicator
        {
            get => executionStatusIndicator;
            set
            {
                if (executionStatusIndicator == value) return;
                executionStatusIndicator = value;
                OnPropertyChange(); 
                OnPropertyChange(nameof(ExecutionStatusBrush)); 
                OnPropertyChange(nameof(ExecutionStatusText));
            }
        }


        public  void SetSuccess()
        {
            
                ExecutionStatusIndicator = ExecutionStatus.Success;
            
        }


        public void SetRunning()
        {
            ExecutionStatusIndicator = ExecutionStatus.Running;
        }

        public void SetError()
        {
            ExecutionStatusIndicator = ExecutionStatus.Error;
        }

        public void SetOnHold()
        {
            ExecutionStatusIndicator = ExecutionStatus.OnHold;
        }


        public string ExecutionStatusText
        {
            get
            {
                return ExecutionStatusIndicator switch
                {
                    ExecutionStatus.Running => "Running",
                    ExecutionStatus.Success => "Success",
                    ExecutionStatus.Error => "Error",
                    ExecutionStatus.OnHold => "OnHold",
                    _ => "Null"
                };
            }
        }

        public Brush ExecutionStatusBrush
        {
            get
            {
                return ExecutionStatusIndicator switch
                {
                    ExecutionStatus.Running => Brushes.Gold,
                    ExecutionStatus.Success => Brushes.LightGreen,
                    ExecutionStatus.Error => Brushes.Red,
                    ExecutionStatus.OnHold => new LinearGradientBrush(
                                                Color.FromRgb(0x12, 0x12, 0x12),
                                                Color.FromRgb(0x2f, 0x26, 0x5b),
                                                new Point(0, 0),
                                                new Point(0, 1)),
                    _ => Brushes.BlanchedAlmond
                };
            }
        }
    }

    public enum ExecutionStatus
    {
        OnHold,
        Running,
        Success,
        Error
    }
}
