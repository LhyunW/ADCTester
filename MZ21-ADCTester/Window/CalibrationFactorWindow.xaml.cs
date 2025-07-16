using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester
{
    /// <summary>
    /// CalibrationFactorWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class CalibrationFactorWindow : Window
    {
        MxZCom _mxzCom;
        st_calib_ac_adc_data _stCalibAcAdcData = new st_calib_ac_adc_data(0);
        st_calib_dc_adc_data _stCalibDcAdcData = new st_calib_dc_adc_data(0);
        st_calib_eis_data _stCalibEisData = new st_calib_eis_data(0);
        class ACADCFactor
        {
            float VACOffsetFactor { get; set; }
            float VACGainFactor { get; set; }
            float VIPhaseCorrection { get; set; }
        }

        public class CalibItem
        {
           public string Name { get; set; }
           public double Value { get; set; }

            public CalibItem(string name, double value)
            {
                Name = name;
                Value = value;
            }
        }

        public ObservableCollection<CalibItem> CalibItems { get; set; }
        public ObservableCollection<CalibItem> ACADCCalibItems { get; set; }
        public CalibrationFactorWindow(MxZCom mxzCom)
        {
            InitializeComponent();

            _mxzCom = mxzCom;
            _mxzCom.ReadData(ref _stCalibAcAdcData);
            _mxzCom.ReadData(ref _stCalibEisData);
            ResetDcAdc();
        }

        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {

        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // 사용자로부터 입력된 데이터를 가져와서 ObservableCollection에 추가
            string name = txtName.Text;
            if (int.TryParse(txtAge.Text, out int age))
            {
                //People.Add(new Person { Name = name, Age = age });
                txtName.Text = string.Empty;
                txtAge.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("나이는 숫자여야 합니다.");
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CbACADCCurrent.SelectedIndex = 0;
            CbCalibEisCurrent.SelectedIndex = 0;
        }

        #region ACADC
        private void CbACADCCurrent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshACADCData();
        }

        private void DgAcAdc_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // 셀 편집이 완료된 후 호출됩니다.
            if (e.EditAction == DataGridEditAction.Commit)
            {
                DataGrid dataGrid = (DataGrid)sender;
                int rowIndex = e.Row.GetIndex();
                CalibItem calibItem = (CalibItem)dataGrid.Items[rowIndex];
                string editedPropertyName = e.Column.Header.ToString();
                if (editedPropertyName == "Name")
                {
                    // 이름이 변경되었음
                }
                else if (editedPropertyName == "Value")
                {
                    double val;
                    var cellContent = dataGrid.SelectedCells[1].Column.GetCellContent(dataGrid.Items[rowIndex]);
                    string editedValue = ((TextBox)e.EditingElement).Text;
                    if (!double.TryParse(editedValue, out val))
                    {
                        ((TextBox)e.EditingElement).Text = "" + calibItem.Value;
                        return;
                    }

                    calibItem.Value = val;

                    if (CbACADCCurrent.SelectedIndex == 0)
                    {
                        switch (rowIndex)
                        {
                            case 0:
                                _stCalibAcAdcData.VAC1OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 1:
                                _stCalibAcAdcData.VAC1GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 2:
                                _stCalibAcAdcData.IAC1OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 3:
                                _stCalibAcAdcData.IAC1GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 4:
                                _stCalibAcAdcData.VI1PhaseCorrection = (float)calibItem.Value;
                                break;
                        }
                    }
                    else if (CbACADCCurrent.SelectedIndex == 1)
                    {
                        switch (rowIndex)
                        {
                            case 0:
                                _stCalibAcAdcData.VAC2OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 1:
                                _stCalibAcAdcData.VAC2GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 2:
                                _stCalibAcAdcData.IAC2OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 3:
                                _stCalibAcAdcData.IAC2GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 4:
                                _stCalibAcAdcData.VI2PhaseCorrection = (float)calibItem.Value;
                                break;
                        }
                    }
                    else if (CbACADCCurrent.SelectedIndex == 2)
                    {
                        switch (rowIndex)
                        {
                            case 0:
                                _stCalibAcAdcData.VAC3OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 1:
                                _stCalibAcAdcData.VAC3GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 2:
                                _stCalibAcAdcData.IAC3OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 3:
                                _stCalibAcAdcData.IAC3GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 4:
                                _stCalibAcAdcData.VI3PhaseCorrection = (float)calibItem.Value;
                                break;
                        }
                    }
                    
                    else if (CbACADCCurrent.SelectedIndex == 3)
                    {
                        switch (rowIndex)
                        {
                            case 0:
                                _stCalibAcAdcData.VAC4OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 1:
                                _stCalibAcAdcData.VAC4GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 2:
                                _stCalibAcAdcData.IAC4OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 3:
                                _stCalibAcAdcData.IAC4GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 4:
                                _stCalibAcAdcData.VI4PhaseCorrection = (float)calibItem.Value;
                                break;
                        }
                    }

                    //2025.07.16 Index 추가
                    else if (CbACADCCurrent.SelectedIndex == 4)
                    {
                        switch (rowIndex)
                        {
                            case 0:
                                _stCalibAcAdcData.VAC5OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 1:
                                _stCalibAcAdcData.VAC5GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 2:
                                _stCalibAcAdcData.IAC5OffsetFactor.Factor = (float)calibItem.Value;
                                break;
                            case 3:
                                _stCalibAcAdcData.IAC5GainFactor.Factor = (float)calibItem.Value;
                                break;
                            case 4:
                                _stCalibAcAdcData.VI5PhaseCorrection = (float)calibItem.Value;
                                break;
                        }
                    }
                }
            }
        }

        private void BtnApplyACADC_Click(object sender, RoutedEventArgs e)
        {
            _mxzCom.WriteData(_stCalibAcAdcData);
        }

        private void BtnResetACADC_Click(object sender, RoutedEventArgs e)
        {
            _mxzCom.ReadData(ref _stCalibAcAdcData);
            RefreshACADCData();
        }

        private void BtnInitACADC_Click(object sender, RoutedEventArgs e)
        {
            _stCalibAcAdcData = new st_calib_ac_adc_data(0);
            RefreshACADCData();
        }

        private void RefreshACADCData()
        {
            if (CbACADCCurrent.SelectedIndex == 0)
            {
                ACADCCalibItems = new ObservableCollection<CalibItem>();
                ACADCCalibItems.Add(new CalibItem("VAC Offset", (double)_stCalibAcAdcData.VAC1OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("VAC Gain", (double)_stCalibAcAdcData.VAC1GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Offset", (double)_stCalibAcAdcData.IAC1OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Gain", (double)_stCalibAcAdcData.IAC1GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("Phase Correction", (double)_stCalibAcAdcData.VI1PhaseCorrection));
                DgAcAdc.ItemsSource = ACADCCalibItems;
            }
            if (CbACADCCurrent.SelectedIndex == 1)
            {
                ACADCCalibItems = new ObservableCollection<CalibItem>();
                ACADCCalibItems.Add(new CalibItem("VAC Offset", (double)_stCalibAcAdcData.VAC2OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("VAC Gain", (double)_stCalibAcAdcData.VAC2GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Offset", (double)_stCalibAcAdcData.IAC2OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Gain", (double)_stCalibAcAdcData.IAC2GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("Phase Correction", (double)_stCalibAcAdcData.VI2PhaseCorrection));
                DgAcAdc.ItemsSource = ACADCCalibItems;
            }
            if (CbACADCCurrent.SelectedIndex == 2)
            {
                ACADCCalibItems = new ObservableCollection<CalibItem>();
                ACADCCalibItems.Add(new CalibItem("VAC Offset", (double)_stCalibAcAdcData.VAC3OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("VAC Gain", (double)_stCalibAcAdcData.VAC3GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Offset", (double)_stCalibAcAdcData.IAC3OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Gain", (double)_stCalibAcAdcData.IAC3GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("Phase Correction", (double)_stCalibAcAdcData.VI3PhaseCorrection));
                DgAcAdc.ItemsSource = ACADCCalibItems;
            }
            if (CbACADCCurrent.SelectedIndex == 3)
            {
                ACADCCalibItems = new ObservableCollection<CalibItem>();
                ACADCCalibItems.Add(new CalibItem("VAC Offset", (double)_stCalibAcAdcData.VAC4OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("VAC Gain", (double)_stCalibAcAdcData.VAC4GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Offset", (double)_stCalibAcAdcData.IAC4OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Gain", (double)_stCalibAcAdcData.IAC4GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("Phase Correction", (double)_stCalibAcAdcData.VI4PhaseCorrection));
                DgAcAdc.ItemsSource = ACADCCalibItems;
            }
            //2025.07.16 Index 추가
            if (CbACADCCurrent.SelectedIndex == 4)
            {
                ACADCCalibItems = new ObservableCollection<CalibItem>();
                ACADCCalibItems.Add(new CalibItem("VAC Offset", (double)_stCalibAcAdcData.VAC5OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("VAC Gain", (double)_stCalibAcAdcData.VAC5GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Offset", (double)_stCalibAcAdcData.IAC5OffsetFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("IAC Gain", (double)_stCalibAcAdcData.IAC5GainFactor.Factor));
                ACADCCalibItems.Add(new CalibItem("Phase Correction", (double)_stCalibAcAdcData.VI5PhaseCorrection));
                DgAcAdc.ItemsSource = ACADCCalibItems;
            }
        }
        #endregion AC ADC

        #region DC ADC
        private void ResetDcAdc()
        {
            _mxzCom.ReadData(ref _stCalibDcAdcData);
            RefreshDcAdcData();
        }

        private void DgDcAdc_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // 셀 편집이 완료된 후 호출됩니다.
            if (e.EditAction == DataGridEditAction.Commit)
            {
                DataGrid dataGrid = (DataGrid)sender;
                int rowIndex = e.Row.GetIndex();
                CalibItem calibItem = (CalibItem)dataGrid.Items[rowIndex];
                string editedPropertyName = e.Column.Header.ToString();
                if (editedPropertyName == "Name")
                {
                    // 이름이 변경되었음
                }
                else if (editedPropertyName == "Value")
                {
                    double val;
                    var cellContent = dataGrid.SelectedCells[1].Column.GetCellContent(dataGrid.Items[rowIndex]);
                    string editedValue = ((TextBox)e.EditingElement).Text;
                    if (!double.TryParse(editedValue, out val))
                    {
                        ((TextBox)e.EditingElement).Text = "" + calibItem.Value;
                        return;
                    }

                    calibItem.Value = val;

                    switch (rowIndex)
                    {
                        case 0:
                            _stCalibDcAdcData.VDCOffsetFactor = (float)calibItem.Value;
                            break;
                        case 1:
                            _stCalibDcAdcData.VDCGainFactor = (float)calibItem.Value;
                            break;
                        case 2:
                            _stCalibDcAdcData.VDCTempFactor = (float)calibItem.Value;
                            break;
                    }
                }
            }
        }

        private void BtnApplyDcAdc_Click(object sender, RoutedEventArgs e)
        {
            _mxzCom.WriteData(_stCalibDcAdcData);
        }

        private void BtnResetDcAdc_Click(object sender, RoutedEventArgs e)
        {
            ResetDcAdc();
        }

        private void BtnInitDcAdc_Click(object sender, RoutedEventArgs e)
        {
            _stCalibDcAdcData = new st_calib_dc_adc_data(0);
            RefreshDcAdcData();
        }

        private void RefreshDcAdcData()
        {
            ACADCCalibItems = new ObservableCollection<CalibItem>();
            ACADCCalibItems.Add(new CalibItem("Offset", (double)_stCalibDcAdcData.VDCOffsetFactor));
            ACADCCalibItems.Add(new CalibItem("Gain", (double)_stCalibDcAdcData.VDCGainFactor));
            ACADCCalibItems.Add(new CalibItem("Temp Factor", (double)_stCalibDcAdcData.VDCTempFactor));
            DgDcAdc.ItemsSource = ACADCCalibItems;
        }
        #endregion DC ADC

        #region EIS
        private void CbCalibEisCurrent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshCalibEisData();
        }

        private void DgCalibEis_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // 셀 편집이 완료된 후 호출됩니다.
            if (e.EditAction == DataGridEditAction.Commit)
            {
                DataGrid dataGrid = (DataGrid)sender;
                int rowIndex = e.Row.GetIndex();
                CalibItem calibItem = (CalibItem)dataGrid.Items[rowIndex];
                string editedPropertyName = e.Column.Header.ToString();
                if (editedPropertyName == "Name")
                {
                    // 이름이 변경되었음
                }
                else if (editedPropertyName == "Value")
                {
                    double val;
                    var cellContent = dataGrid.SelectedCells[1].Column.GetCellContent(dataGrid.Items[rowIndex]);
                    string editedValue = ((TextBox)e.EditingElement).Text;
                    if (!double.TryParse(editedValue, out val))
                    {
                        ((TextBox)e.EditingElement).Text = "" + calibItem.Value;
                        return;
                    }

                    calibItem.Value = val;

                    var factorLen = 11;
                    var idx = CbCalibEisCurrent.SelectedIndex * 3 + rowIndex / factorLen;
                    var factorIdx = rowIndex % factorLen;
                    switch (factorIdx)
                    {
                        case 0:
                            _stCalibEisData.EisFactors[idx].Frequency = (float)calibItem.Value;
                            break;
                        case 1:
                            _stCalibEisData.EisFactors[idx].ZRealCoeff = (float)calibItem.Value;
                            break;
                        case 2:
                            _stCalibEisData.EisFactors[idx].ZImaginaryCoeff = (float)calibItem.Value;
                            break;
                        case 3:
                            _stCalibEisData.EisFactors[idx].ZMagnitudeCoeff = (float)calibItem.Value;
                            break;
                        case 4:
                            _stCalibEisData.EisFactors[idx].ZPhaseCoeff = (float)calibItem.Value;
                            break;
                        case 5:
                            _stCalibEisData.EisFactors[idx].N1 = (float)calibItem.Value;
                            break;
                        case 6:
                            _stCalibEisData.EisFactors[idx].N2 = (float)calibItem.Value;
                            break;
                        case 7:
                            _stCalibEisData.EisFactors[idx].N3 = (float)calibItem.Value;
                            break;
                        case 8:
                            _stCalibEisData.EisFactors[idx].D1 = (float)calibItem.Value;
                            break;
                        case 9:
                            _stCalibEisData.EisFactors[idx].D2 = (float)calibItem.Value;
                            break;
                        case 10:
                            _stCalibEisData.EisFactors[idx].D3 = (float)calibItem.Value;
                            break;
                    }
                }
            }
        }

        private void BtnApplyCalibEis_Click(object sender, RoutedEventArgs e)
        {
            _mxzCom.WriteData(_stCalibEisData);
        }

        private void BtnResetCalibEis_Click(object sender, RoutedEventArgs e)
        {
            _mxzCom.ReadData(ref _stCalibEisData);
            RefreshCalibEisData();
        }

        private void BtnInitCalibEis_Click(object sender, RoutedEventArgs e)
        {
            _stCalibEisData = new st_calib_eis_data(0);
            RefreshCalibEisData();
        }

        private void RefreshCalibEisData()
        {
            ACADCCalibItems = new ObservableCollection<CalibItem>();
            for (int i = 0; i < 3; i++)
            {
                var idx = CbCalibEisCurrent.SelectedIndex * 3 + i;
                ACADCCalibItems.Add(new CalibItem("Freq [" + idx + "]", (double)_stCalibEisData.EisFactors[idx].Frequency));
                ACADCCalibItems.Add(new CalibItem("ZReal Coeff[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].ZRealCoeff));
                ACADCCalibItems.Add(new CalibItem("ZImage Coeff[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].ZImaginaryCoeff));
                ACADCCalibItems.Add(new CalibItem("ZMag Coeff[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].ZMagnitudeCoeff));
                ACADCCalibItems.Add(new CalibItem("ZPhase Coeff[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].ZPhaseCoeff));
                ACADCCalibItems.Add(new CalibItem("N1[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].N1));
                ACADCCalibItems.Add(new CalibItem("N2[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].N2));
                ACADCCalibItems.Add(new CalibItem("N3[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].N3));
                ACADCCalibItems.Add(new CalibItem("D1[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].D1));
                ACADCCalibItems.Add(new CalibItem("D2[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].D2));
                ACADCCalibItems.Add(new CalibItem("D3[" + idx + "]", (double)_stCalibEisData.EisFactors[idx].D3));
            }
            DgCalibEis.ItemsSource = ACADCCalibItems;
        }
        #endregion EIS
    }
}