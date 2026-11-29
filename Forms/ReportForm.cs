using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Utils;
namespace LibraryManagement.Forms
{
    public class ReportForm:Form
    {
        private readonly ReportRepository repo=new ReportRepository();private readonly DataGridView grid=Ui.Grid();private readonly ComboBox type=new ComboBox{Width=220,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(5)};
        public ReportForm(){Padding=new Padding(10);var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55};type.Items.AddRange(new object[]{"Danh sách sách","Sách đang được mượn","Sách quá hạn"});type.SelectedIndex=0;var view=Ui.Button("Xem báo cáo"),export=Ui.Button("Xuất CSV");view.Click+=(s,e)=>LoadData();export.Click+=Export;top.Controls.Add(Ui.Label("Loại báo cáo",100));top.Controls.Add(type);top.Controls.Add(view);top.Controls.Add(export);Controls.Add(grid);Controls.Add(top);Load+=(s,e)=>LoadData();}
        private void LoadData(){grid.DataSource=type.SelectedIndex==0?repo.Books():type.SelectedIndex==1?repo.Borrowing():repo.Overdue();}
        private void Export(object s,EventArgs e){if(!(grid.DataSource is DataTable dt))return;using(var dlg=new SaveFileDialog{Filter="CSV (*.csv)|*.csv",FileName="BaoCao_"+DateTime.Now.ToString("yyyyMMdd_HHmm")+".csv"}){if(dlg.ShowDialog()!=DialogResult.OK)return;var sb=new StringBuilder();for(int i=0;i<dt.Columns.Count;i++){if(i>0)sb.Append(',');sb.Append(E(dt.Columns[i].ColumnName));}sb.AppendLine();foreach(DataRow r in dt.Rows){for(int i=0;i<dt.Columns.Count;i++){if(i>0)sb.Append(',');sb.Append(E(Convert.ToString(r[i])));}sb.AppendLine();}File.WriteAllText(dlg.FileName,sb.ToString(),new UTF8Encoding(true));MessageBox.Show("Đã xuất báo cáo CSV.");}}
        private static string E(string s){s=s??"";return '"'+s.Replace("\"","\"\"")+'"';}
    }
}
