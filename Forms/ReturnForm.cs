using System;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Utils;
namespace LibraryManagement.Forms
{
    public class ReturnForm:Form
    {
        private readonly BorrowRepository repo=new BorrowRepository();private readonly DataGridView grid=Ui.Grid();private readonly TextBox search=Ui.TextBox(260);private readonly NumericUpDown qty=new NumericUpDown{Minimum=1,Maximum=100,Value=1,Width=80,Margin=new Padding(5)};private int borrowId,bookId;
        public ReturnForm(){Padding=new Padding(10);var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55};top.Controls.Add(Ui.Label("Tìm phiếu/độc giả/sách",150));top.Controls.Add(search);var find=Ui.Button("Tìm"),ret=Ui.Button("Trả sách",110);find.Click+=(s,e)=>LoadData();ret.Click+=Return;top.Controls.Add(find);top.Controls.Add(Ui.Label("Số lượng trả",90));top.Controls.Add(qty);top.Controls.Add(ret);grid.CellClick+=(s,e)=>{if(e.RowIndex>=0){borrowId=Convert.ToInt32(grid.Rows[e.RowIndex].Cells["BorrowId"].Value);bookId=Convert.ToInt32(grid.Rows[e.RowIndex].Cells["BookId"].Value);int remaining=Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Quantity"].Value)-Convert.ToInt32(grid.Rows[e.RowIndex].Cells["ReturnedQuantity"].Value);qty.Maximum=Math.Max(1,remaining);qty.Value=1;}};Controls.Add(grid);Controls.Add(top);Load+=(s,e)=>LoadData();}
        private void LoadData(){grid.DataSource=repo.ActiveBorrows(search.Text.Trim());borrowId=bookId=0;}
        private void Return(object s,EventArgs e){try{if(borrowId==0)throw new Exception("Hãy chọn dòng sách cần trả.");repo.ReturnBook(borrowId,bookId,(int)qty.Value);MessageBox.Show("Trả sách thành công.");LoadData();}catch(Exception ex){MessageBox.Show(ex.Message,"Không thể trả sách");}}
    }
}
