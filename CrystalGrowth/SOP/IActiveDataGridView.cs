using System.Collections.Generic;
using System.Windows.Forms;

namespace CrystalGrowth.SOP
{
    public interface IActiveDataGridView
    {
        IEnumerable<DataGridView> ActiveDataGridViews();
    }
}
