using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class ManageCRUD : Page
    {
        private static readonly HashSet<string> AllowedTables = new HashSet<string>
        {
            "rooms", "customers", "employees", "inventory", "contact_messages"
        };

        private string CurrentTable
        {
            get
            {
                string t = Request.QueryString["tbl"] ?? "rooms";
                return AllowedTables.Contains(t) ? t : "rooms";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetPageTitle();
                BindTableData();
            }
        }

        private void SetPageTitle()
        {
            switch (CurrentTable)
            {
                case "rooms": litCrudTitle.Text = "Quản Lý Phòng Nghỉ (PMS)"; break;
                case "customers": litCrudTitle.Text = "Quản Lý Khách Hàng (CRM)"; break;
                case "employees": litCrudTitle.Text = "Quản Lý Nhân Sự (HRM)"; break;
                case "inventory": litCrudTitle.Text = "Quản Lý Kho Hàng (F&B)"; break;
                case "contact_messages": litCrudTitle.Text = "Quản Lý Phản Hồi & Góp Ý"; break;
            }
        }

        private void BindTableData()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM [{CurrentTable}]");
            string q = txtCrudSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(q))
            {
                DataTable filtered = dt.Clone();
                foreach (DataRow r in dt.Rows)
                {
                    if (r.ItemArray.Any(val => val.ToString().ToLower().Contains(q)))
                    {
                        filtered.ImportRow(r);
                    }
                }
                dt = filtered;
            }
            ViewState["CurrentData"] = dt;
            gvCrud.DataSource = dt;
            gvCrud.DataBind();
        }

        private void ShowAlert(string text, bool isSuccess)
        {
            lblCrudMsg.Visible = true;
            lblCrudMsg.Text = text;
            lblCrudMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblCrudMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblCrudMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }

        protected void btnCrudSearch_Click(object sender, EventArgs e)
        {
            BindTableData();
        }

        protected void btnOpenAdd_Click(object sender, EventArgs e)
        {
            hfOriginalId.Value = "";
            litModalMode.Text = "THÊM MỚI BẢN GHI";
            List<string> cols = DatabaseHelper.GetColumnNames(CurrentTable);
            if (CurrentTable == "contact_messages") cols.RemoveAt(0);

            rptFormFields.DataSource = cols.Select(c => new { ColName = c, ColVal = "" }).ToList();
            rptFormFields.DataBind();
            pnlCrudModal.Visible = true;
        }

        protected void gvCrud_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idx = int.Parse(e.CommandArgument.ToString());
            DataTable dt = ViewState["CurrentData"] as DataTable;
            if (dt == null || idx >= dt.Rows.Count) return;

            DataRow row = dt.Rows[idx];
            List<string> cols = DatabaseHelper.GetColumnNames(CurrentTable);
            string idCol = cols[0];
            string idVal = row[0].ToString();
            string username = Session["Username"] as string ?? "system";
            JavaScriptSerializer js = new JavaScriptSerializer();

            if (e.CommandName == "EditItem")
            {
                hfOriginalId.Value = idVal;
                litModalMode.Text = $"CẬP NHẬT BẢN GHI ({idVal})";
                var fields = new List<object>();
                for (int i = 0; i < cols.Count; i++)
                {
                    if (CurrentTable == "contact_messages" && i == 0) continue;
                    fields.Add(new { ColName = cols[i], ColVal = row[i].ToString() });
                }
                rptFormFields.DataSource = fields;
                rptFormFields.DataBind();
                pnlCrudModal.Visible = true;
            }
            else if (e.CommandName == "DeleteItem")
            {
                string oldJson = js.Serialize(row.ItemArray);
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM [{CurrentTable}] WHERE [{idCol}] = @id", new[] { new SqlParameter("@id", idVal) });
                DatabaseHelper.LogAction(username, "DELETE", CurrentTable, idVal, oldJson, null);
                BindTableData();
                ShowAlert($"Đã xóa bản ghi {idVal}!", true);
            }
        }

        protected void btnSaveRecord_Click(object sender, EventArgs e)
        {
            List<string> colNames = new List<string>();
            List<string> values = new List<string>();

            foreach (RepeaterItem item in rptFormFields.Items)
            {
                HiddenField hfCol = (HiddenField)item.FindControl("hfColName");
                TextBox txtVal = (TextBox)item.FindControl("txtFieldVal");
                if (string.IsNullOrWhiteSpace(txtVal.Text))
                {
                    ShowAlert("Không được để trống trường dữ liệu nào!", false);
                    return;
                }
                colNames.Add(hfCol.Value);
                values.Add(txtVal.Text.Trim());
            }

            string origId = hfOriginalId.Value;
            string username = Session["Username"] as string ?? "system";
            JavaScriptSerializer js = new JavaScriptSerializer();
            List<string> allCols = DatabaseHelper.GetColumnNames(CurrentTable);
            string idCol = allCols[0];

            try
            {
                if (!string.IsNullOrEmpty(origId))
                {
                    DataTable dtOld = DatabaseHelper.ExecuteQuery($"SELECT * FROM [{CurrentTable}] WHERE [{idCol}] = @id", new[] { new SqlParameter("@id", origId) });
                    string oldJson = dtOld.Rows.Count > 0 ? js.Serialize(dtOld.Rows[0].ItemArray) : null;

                    List<string> setParts = new List<string>();
                    List<SqlParameter> pList = new List<SqlParameter>();
                    for (int i = 0; i < colNames.Count; i++)
                    {
                        setParts.Add($"[{colNames[i]}] = @p{i}");
                        pList.Add(new SqlParameter($"@p{i}", values[i]));
                    }
                    pList.Add(new SqlParameter("@orig", origId));

                    DatabaseHelper.ExecuteNonQuery($"UPDATE [{CurrentTable}] SET {string.Join(",", setParts)} WHERE [{idCol}] = @orig", pList.ToArray());
                    DatabaseHelper.LogAction(username, "UPDATE", CurrentTable, origId, oldJson, js.Serialize(values));
                    ShowAlert($"Đã cập nhật bản ghi {origId}!", true);
                }
                else
                {
                    List<string> pNames = new List<string>();
                    List<SqlParameter> pList = new List<SqlParameter>();
                    for (int i = 0; i < colNames.Count; i++)
                    {
                        pNames.Add($"@p{i}");
                        pList.Add(new SqlParameter($"@p{i}", values[i]));
                    }

                    DatabaseHelper.ExecuteNonQuery($"INSERT INTO [{CurrentTable}] ({string.Join(",", colNames)}) VALUES ({string.Join(",", pNames)})", pList.ToArray());
                    DatabaseHelper.LogAction(username, "INSERT", CurrentTable, values[0], null, js.Serialize(values));
                    ShowAlert($"Đã thêm mới bản ghi {values[0]}!", true);
                }

                pnlCrudModal.Visible = false;
                BindTableData();
            }
            catch (Exception ex)
            {
                ShowAlert("Lỗi lưu dữ liệu: " + ex.Message, false);
            }
        }

        protected void btnCloseCrudModal_Click(object sender, EventArgs e)
        {
            pnlCrudModal.Visible = false;
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM [{CurrentTable}]");
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine(string.Join(",", r.ItemArray.Select(v => $"\"{v.ToString().Replace("\"", "\"\"")}\"")));
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", $"attachment;filename={CurrentTable}.csv");
            Response.ContentType = "text/csv; charset=utf-8";
            byte[] bom = Encoding.UTF8.GetPreamble();
            byte[] data = Encoding.UTF8.GetBytes(sb.ToString());
            Response.BinaryWrite(bom);
            Response.BinaryWrite(data);
            Response.End();
        }

        protected void btnImportCsv_Click(object sender, EventArgs e)
        {
            if (!fuCsv.HasFile)
            {
                ShowAlert("Vui lòng chọn file CSV trước khi nhập!", false);
                return;
            }

            List<string> cols = DatabaseHelper.GetColumnNames(CurrentTable);
            string idCol = cols[0];
            string username = Session["Username"] as string ?? "system";
            JavaScriptSerializer js = new JavaScriptSerializer();
            int inserted = 0, updated = 0;

            using (StreamReader sr = new StreamReader(fuCsv.FileContent, Encoding.UTF8))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(',').Select(x => x.Trim().Trim('"')).ToArray();
                    if (parts.Length != cols.Count) continue;

                    DataTable dtOld = DatabaseHelper.ExecuteQuery($"SELECT * FROM [{CurrentTable}] WHERE [{idCol}] = @id", new[] { new SqlParameter("@id", parts[0]) });
                    if (dtOld.Rows.Count > 0)
                    {
                        string oldJson = js.Serialize(dtOld.Rows[0].ItemArray);
                        List<string> setParts = new List<string>();
                        List<SqlParameter> pList = new List<SqlParameter>();
                        for (int i = 1; i < cols.Count; i++)
                        {
                            setParts.Add($"[{cols[i]}] = @p{i}");
                            pList.Add(new SqlParameter($"@p{i}", parts[i]));
                        }
                        pList.Add(new SqlParameter("@id", parts[0]));
                        DatabaseHelper.ExecuteNonQuery($"UPDATE [{CurrentTable}] SET {string.Join(",", setParts)} WHERE [{idCol}] = @id", pList.ToArray());
                        DatabaseHelper.LogAction(username, "UPDATE_CSV", CurrentTable, parts[0], oldJson, js.Serialize(parts));
                        updated++;
                    }
                    else
                    {
                        List<string> pNames = new List<string>();
                        List<SqlParameter> pList = new List<SqlParameter>();
                        for (int i = 0; i < cols.Count; i++)
                        {
                            pNames.Add($"@p{i}");
                            pList.Add(new SqlParameter($"@p{i}", parts[i]));
                        }
                        DatabaseHelper.ExecuteNonQuery($"INSERT INTO [{CurrentTable}] ({string.Join(",", cols)}) VALUES ({string.Join(",", pNames)})", pList.ToArray());
                        DatabaseHelper.LogAction(username, "INSERT_CSV", CurrentTable, parts[0], null, js.Serialize(parts));
                        inserted++;
                    }
                }
            }

            BindTableData();
            ShowAlert($"Nhập CSV hoàn tất: Thêm mới {inserted} dòng, cập nhật đè {updated} dòng!", true);
        }
    }
}