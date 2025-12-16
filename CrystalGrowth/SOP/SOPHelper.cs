using System;
using System.Text;
using System.Windows.Forms;

namespace CrystalGrowth.SOP
{
    public static class SOPHelper
    {

        public static void WriteDatasToActiveDataGridViews(IActiveDataGridView activeDataGridView, string[] datas)
        {
            if (activeDataGridView == null) return;
            int index = 0;
            foreach (var dataGridView in activeDataGridView.ActiveDataGridViews())
            {
                WriteDatasToDataGridView(dataGridView, datas, ref index);
            }
        }

        public static string ReadDatasFromActiveDataGridViews(IActiveDataGridView activeDataGridView, Func<DataGridView, string> specificUpdateFunc = null, DataGridView specificUpdateGridView = null)
        {
            if (activeDataGridView == null) return string.Empty;
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var dataGridView in activeDataGridView.ActiveDataGridViews())
            {
                if (specificUpdateFunc != null &&
                    specificUpdateGridView != null &&
                    dataGridView == specificUpdateGridView)
                {
                    stringBuilder.Append(specificUpdateFunc(dataGridView));
                }
                else
                {
                    stringBuilder.Append(ReadDatasFromDataGridView(dataGridView));
                }
            }
            return stringBuilder.ToString();
        }

        private static string ReadDatasFromDataGridView(DataGridView dataGridView)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int columnIndex = 0; columnIndex < dataGridView.Columns.Count; columnIndex++)
            {
                for (int rowIndex = 0; rowIndex < dataGridView.Rows.Count; rowIndex++)
                {
                    if (dataGridView.Rows[rowIndex].Cells[columnIndex].Value == null)
                    {
                        stringBuilder.Append(string.Empty).Append(" ");
                    }
                    else
                    {
                        stringBuilder.Append(dataGridView.Rows[rowIndex].Cells[columnIndex].Value.ToString()).Append(" ");
                    }
                }
            }
            return stringBuilder.ToString();
        }

        private static void WriteDatasToDataGridView(DataGridView dataGridView, string[] datas, ref int index)
        {
            if (dataGridView == null || IsEmptyArray(datas) || index < 0 || index > datas.Length - 1) return;
            for (int columnIndex = 0; columnIndex < dataGridView.Columns.Count; columnIndex++)
            {
                for (int rowIndex = 0; rowIndex < dataGridView.Rows.Count; rowIndex++)
                {
                    dataGridView.Rows[rowIndex].Cells[columnIndex].Value = (index <= datas.Length - 1) ? datas[index] : string.Empty;
                    index++;
                }
            }
        }

        private static bool IsEmptyArray(string[] array) => array == null || array.Length == 0;
    }
}
