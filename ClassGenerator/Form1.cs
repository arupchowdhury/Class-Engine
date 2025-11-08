using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClassGenerator
{
    public partial class Form1 : Form
    {
        DataSet ds;        
        public Form1()
        {
            InitializeComponent();            
            comboBox1.Leave += comboBox1_Leave;
            comboBox2.Leave += comboBox2_Leave;
            textBox3.Leave += textBox3_Leave;
            btnCreateClass.Click += btnCreateClass_Click;
            btnSP.Click += btnSP_Click;
        }

        void btnSP_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = InsertSP(ds).ToString()+"\nGO\n"+
                                                Update(ds).ToString() + "\n" + "\nGO\n" + Delete(ds);
        }
        
            

        void btnCreateClass_Click(object sender, EventArgs e)
        {
            string properties = "";           
            properties +=   "using BGW.DAL;\n" +
                            "using System;" +
                            "using System.Collections.Generic;\n" +
                            "using System.Linq;\n" +
                            "using System.Text;\n" +
                            "using System.Threading.Tasks;\n";

            if(txtNameSpace.Text!="")
            {
                properties += "namespace " + txtNameSpace.Text + "\n{\n\t";
            }
            else
            {
                properties += "namespace ClassGenerator\n{\n\t";
            }
            
            if(txtClass.Text!=String.Empty)//comboBox2.Text.ToString().Split('.')[1]
            {
                properties += "public class "+txtClass.Text+":BaseClass\n\t{";
                ///properties += "public class " + comboBox2.Text.ToString().Split('.')[1] + ":BaseClass\n\t{\n";
            }
            else
            {
                properties += "public class " + comboBox2.Text.ToString().Split('.')[1] + ":BaseClass\n\t{";
            }
            
            MapParm(ds);

            properties += "\n #region Properties \n" + SetProperties(ds) + "\n #endregion ";
            properties += "\n #region Table Information \n" + TableName() + "\n #endregion";
            properties += "\n #region Table Parameter list Old \n\t\t" + SetParameter(ds)+ "\n #endregion";
            properties += "\n #region Table Parameter list \n\t\t" + SetParm(ds) + "\n #endregion";
            properties += "\n #region Table Parameter Mapping \n\t\t" + MapParm(ds) + "\n #endregion";
            properties += " \t}\n";
            properties += "}\n";
            richTextBox1.Text = properties;
        }
        object TableName()
        {
            var table = "";
            table += "\t\t public override string TableName()\n\t\t {\n \t\t\t  return " +'"'+ comboBox2.Text.ToString() +'"'+  "; \n\t\t} "; ///comboBox2.Text.ToString();
            return table;
        }
        object SetProperties(DataSet ds)
        {
            var fields = "";
            for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
            {
                string isnull = "";
                if ((bool)ds.Tables["Table"].Rows[i][0] == true)
                {
                    if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "varchar" || ds.Tables["Table"].Rows[i]["DataType"].ToString() == "nvarchar")
                    {
                        
                        fields += "\t\tprivate string  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\t[MaxLength(" + ds.Tables["Table"].Rows[i]["LengthC"] + ")]\n";
                        fields += "\t\tpublic string  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "int")
                    {
                        if(ds.Tables["Table"].Rows[i]["IsNull"].ToString() == "YES")
                        {
                            isnull = "?";
                        }                        
                        fields += "\t\tprivate Int32"+ isnull + "  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic Int32 " + isnull + " " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bigint")
                    {
                        if (ds.Tables["Table"].Rows[i]["IsNull"].ToString() == "YES")
                        {
                            isnull = "?";
                        }
                        fields += "\t\tprivate Int64" + isnull + "  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic Int64" + isnull + "  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "decimal")
                    {
                        if (ds.Tables["Table"].Rows[i]["IsNull"].ToString() == "YES")
                        {
                            isnull = "?";
                        }
                        fields += "\t\tprivate Decimal" + isnull + "  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic Decimal" + isnull + "  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bit")
                    {
                        fields += "\t\tprivate bool  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic bool  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "datetime")
                    {
                        if (ds.Tables["Table"].Rows[i]["IsNull"].ToString() == "YES")
                        {
                            isnull = "?";
                        }
                        fields += "\t\tprivate DateTime" + isnull + "  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic DateTime" + isnull + "  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "image")
                    {
                        fields += "\t\tprivate byte[]  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic byte[]  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "time")
                    {
                        fields += "\t\tprivate TimeSpan  _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";\n";
                        fields += "\t\tpublic TimeSpan  " + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "\n"
                            + "\t\t{\n" +
                            "\t\t\t get{return _" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ";}\n" +
                            "\t\t\t set{_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=value;}"
                             + "\n\t\t}\n";
                    }
                }

            }
            return fields;
        }

        
        object SetParameter(DataSet ds)
        {
            string schema = comboBox2.Text.ToString().Split('.')[0];
            string tablename = comboBox2.Text.ToString().Split('.')[1];
            string insertspName = "[" + schema + "].[spSave" + tablename+"]";
            string updatespName = "[" + schema + "].[spUpdate" + tablename + "]";
            string deletespName = "[" + schema + "].[spDelete" + tablename + "]";
            string setfields = "";
            string delsetfields = "";
            string SetParmMethod = "";


            

            for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
            {
                if ((bool)ds.Tables["Table"].Rows[i][0] == true)
                {
                    setfields += "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                }                
            }
            delsetfields = "_" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString();
            SetParmMethod = "public override object[] SetParameter()\n" +
                         "\t\t{\n" +
                         "\t\t\tobject[] arr = { };\n" +
                         "\t\t\tif(this.SetAdded)\n" +
                         "\t\t\t{\n" +
                         "\t\t\t\tarr = new object[] { " + setfields.Trim(',') + "};\n" +
                         "\t\t\t\tthis.SpName = "+'"'+ insertspName +'"'+";\n" +
                         "\t\t\t}\n" +
                         "\t\t\telse if(this.SetUpdated)\n" +
                         "\t\t\t{\n" +
                         "\t\t\t\tarr = new object[] { " + setfields.Trim(',') + "};\n" +
                         "\t\t\t\tthis.SpName = "+'"' + updatespName +'"'+";\n" +
                         "\t\t\t}\n" +
                         "\t\t\telse if(this.SetDeleted)\n" +
                         "\t\t\t{\n" +
                         "\t\t\t\tarr = new object[] { " + delsetfields + "};\n" +
                         "\t\t\t\tthis.SpName = "+'"'+ deletespName +'"'+";\n" +
                         "\t\t\t}\n" +
                         "\t\t\treturn arr;\n" +
                         "\t\t}\n";
            return SetParmMethod;
        }

        object SetParm(DataSet ds) 
        {
            string schema = comboBox2.Text.ToString().Split('.')[0];
            string tablename = comboBox2.Text.ToString().Split('.')[1];
            string insertspName = "[" + schema + "].[spSave" + tablename + "]";
            string updatespName = "[" + schema + "].[spUpdate" + tablename + "]";
            string deletespName = "[" + schema + "].[spDelete" + tablename + "]";
            string setfields = "";
            string delsetfields = "";
            string SetParmMethod = "";


            //arr = new object[] { new Dictionary<String, object> { { "SI", _SI }, { "ChallanID", _ChallanID }, { "ItemID", _ItemID }, { "ItemName", _ItemName },
            //    { "ItemSize", _ItemSize },{ "DelivaryQty", _DelivaryQty },{ "Cutting", _Cutting },{ "UnitPrice", _UnitPrice },{ "TotalPrice", _TotalPrice },
            //    { "DelivaryDate", _DelivaryDate },{ "TaxRate", _TaxRate },{ "Tax", _Tax },{ "PackSize", _PackSize }} };

            for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
            {
                if ((bool)ds.Tables["Table"].Rows[i][0] == true)
                {
                    setfields += "{"+'"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString()+'"' +","+ "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "},";
                }
            }
            delsetfields = "{" + '"' + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + '"' + "," + "_" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + "}";

            SetParmMethod = "public override object[] SetParm()\n" +
                          "\t\t{\n" +
                          "\t\t\tobject[] arr = { };\n" +
                          "\t\t\tif(this.SetAdded)\n" +
                          "\t\t\t{\n" +
                          "\t\t\t\tarr = new object[] {new Dictionary<String, object>{" + setfields.Trim(',') + "}};\n" +
                          "\t\t\t\tthis.SpName = " + '"' + insertspName + '"' + ";\n" +
                          "\t\t\t}\n" +
                          "\t\t\telse if(this.SetUpdated)\n" +
                          "\t\t\t{\n" +
                          "\t\t\t\tarr =  new object[] {new Dictionary<String, object>{" + setfields.Trim(',') + "}};\n" +
                          "\t\t\t\tthis.SpName = " + '"' + updatespName + '"' + ";\n" +
                          "\t\t\t}\n" +
                          "\t\t\telse if(this.SetDeleted)\n" +
                          "\t\t\t{\n" +
                          "\t\t\t\tarr = new object[] {new Dictionary<String, object>{" + delsetfields.Trim(',') + "}};\n" +
                          "\t\t\t\tthis.SpName = " + '"' + deletespName + '"' + ";\n" +
                          "\t\t\t}\n" +
                          "\t\t\treturn arr;\n" +
                          "\t\t}\n";
            return SetParmMethod;
        }

        object MapParm(DataSet ds)
        {
            string map = "";
            map += "public override object MapParameter(IDataReader reader)\n" +
                    "\t\t{\n" +
                        "\t\t\treturn new "+ comboBox2.Text.ToString().Split('.')[1] + "{\n";
            for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
            {
                if ((bool)ds.Tables["Table"].Rows[i][0] == true)
                {
                    
                    if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bigint")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetInt64(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "int")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetInt32(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "varchar" || ds.Tables["Table"].Rows[i]["DataType"].ToString() == "nvarchar")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetToString(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "decimal")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetDecimal(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bit")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetBoolean(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "datetime")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetDateTime(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "image")
                    {
                        map += "\t\t\t\t" + "_" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=reader.GetByteArray(" + '"' + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + '"' + "),\n";
                    }
                    
                }
            }
            map.Trim(',');
            map += "\t\t\t};\n";
            map += "\t\t}";            
            return map;
        }

        void comboBox1_Leave(object sender, EventArgs e)
        {
            string Server = textBox1.Text;
            string UserId = textBox2.Text;
            string Password = textBox3.Text;
            string conString = "Data Source=" + Server + ";" + "Initial Catalog=" + comboBox1.SelectedValue + ";" + "User Id=" + UserId + ";" + "Password=" + Password;
            SqlConnection con = new SqlConnection(conString);
            string sql = @"select SC.name+'.'+TB.name as [name] from sys.tables TB
                            inner join sys.schemas SC on SC.schema_id=TB.schema_id";
            ds = new DataSet();
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            da.Fill(ds, "Table_1");
            comboBox2.DisplayMember = "name";
            comboBox2.ValueMember = "name";
            comboBox2.DataSource = ds.Tables["Table_1"];
            con.Close();
        }

        void comboBox2_Leave(object sender, EventArgs e)
        {
            string Server = textBox1.Text;
            string UserId = textBox2.Text;
            string Password = textBox3.Text;
            string conString = "Data Source=" + Server + ";" + "Initial Catalog=" + comboBox1.SelectedValue + ";" + "User Id=" + UserId + ";" + "Password=" + Password;
            SqlConnection con = new SqlConnection(conString);

            string[] val = comboBox2.SelectedValue.ToString().Split('.');
            string sql = @"select CAST(0 AS bit) as Checked,COLUMN_NAME [ColumnName],DATA_TYPE [DataType], IS_NULLABLE [IsNull],ISNULL(CHARACTER_MAXIMUM_LENGTH,0)LengthC  from INFORMATION_SCHEMA.COLUMNS
                            WHERE TABLE_NAME ='" + val[1] + "' AND TABLE_SCHEMA='" + val[0] + "'";
            ds = new DataSet();
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            da.Fill(ds, "Table");

            dataGridView1.DataSource = ds.Tables["Table"];
            dataGridView1.Columns[2].Visible = false;
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[0].Width = 18;
            
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView1.GridColor = Color.Wheat;
            dataGridView1.ColumnHeadersVisible = false;

            
            con.Close();
        }

        void textBox3_Leave(object sender, EventArgs e)
        {
            string Server = textBox1.Text;
            string UserId = textBox2.Text;
            string Password = textBox3.Text;
            string conString = "Data Source=" + Server + ";" + "Initial Catalog= master;" + "User Id=" + UserId + ";" + "Password=" + Password;
            string sql = @"SELECT name FROM  sys.databases";
            SqlConnection con = new SqlConnection(conString);
            ds = new DataSet();
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            da.Fill(ds, "Table");
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "name";
            comboBox1.DataSource = ds.Tables["Table"];
            comboBox2.DataSource = null;
            con.Close();
        }

       
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked==true)
            {
                for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
                {
                    ds.Tables["Table"].Rows[i][0] = 1;
                }
                
            }
            else
            {
                for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
                {
                    ds.Tables["Table"].Rows[i][0] = 0;
                }
            }
        }

        private object InsertSP(DataSet ds)
        {
            string isp = "";
            string parm = "";
            string field = "";
            string value = "";
            string schema = comboBox2.Text.ToString().Split('.')[0];
            string tablename = comboBox2.Text.ToString().Split('.')[1];
            isp += "CREATE PROC " + "[" + schema + "]" + "." + "[spSave" + tablename + "]\n";
            
            for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
            {
                if ((bool)ds.Tables["Table"].Rows[i][0] == true)
                {
                    if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "varchar")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " VARCHAR(" + ds.Tables["Table"].Rows[i]["LengthC"] + "),";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                       
                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "nvarchar")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " NVARCHAR(" + ds.Tables["Table"].Rows[i]["LengthC"] +"),";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "int")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " INT,";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bigint")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " BIGINT,";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "datetime")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " DATETIME,";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "decimal")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " DECIMAL(18,2),";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bit")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " BIT,";
                        field += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "image")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " IMAGE,";
                        field += "\n\t\t"+ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";
                        value += "\n\t\t@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    
                }
            }            
            
            isp += parm.TrimEnd(',');
            isp += "\nAS\n";
            isp += "\nBEGIN\n";
            isp += "\tINSERT INTO" + "[" + schema + "]" + "." + "[" + tablename + "]" + "\n\t(" + field.TrimEnd(',') + "\n\t) \n\tVALUES(" + value.TrimEnd(',') + "\n\t)";
            isp += "\nEND\n";
            return isp;
        }

        private object Update(DataSet ds)
        {
            string isp = "";
            string parm = "";
            //string field = "";
            //string value = "";
            string set = "";
            string schema = comboBox2.Text.ToString().Split('.')[0];
            string tablename = comboBox2.Text.ToString().Split('.')[1];
            isp += "CREATE PROC " + "[" + schema + "]" + "." + "[spUpdate" + tablename + "]\n";

            for (int i = 0; i < ds.Tables["Table"].Rows.Count; i++)
            {
                if ((bool)ds.Tables["Table"].Rows[i][0] == true)
                {
                    if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "varchar")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " VARCHAR(" + ds.Tables["Table"].Rows[i]["LengthC"] + "),";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t"+ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" +"@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "nvarchar")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " NVARCHAR(" + ds.Tables["Table"].Rows[i]["LengthC"] + "),";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "int")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " INT,";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bigint")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " BIGINT,";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "datetime")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " DATETIME,";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "decimal")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " DECIMAL(18,2),";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "bit")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " BIT,";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }
                    else if (ds.Tables["Table"].Rows[i]["DataType"].ToString() == "image")
                    {
                        parm += "\n@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + " IMAGE,";
                        //field += ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        //value += "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",\n";
                        set += "\n\t\t" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[i]["ColumnName"].ToString() + ",";

                    }

                }
            }
            //value.TrimEnd(',');
            //value.TrimEnd(' ');
            isp += parm.TrimEnd(',');
            isp += "\nAS\n";
            isp += "\nBEGIN\n";
            isp += "\tUPDATE " + "[" + schema + "]" + "." + "[" + tablename + "]\n" + "\tSET \n" + set.Trim(',') + "\n\t WHERE " + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString();
            isp += "\nEND\n";
            return isp;
        }
        private object Delete(DataSet ds)
        {
            string isp = "";
            string parm="";
            string schema = comboBox2.Text.ToString().Split('.')[0];
            string tablename = comboBox2.Text.ToString().Split('.')[1];
            isp += "CREATE PROC " + "[" + schema + "]" + "." + "[spDelete" + tablename + "]\n";
            if (ds.Tables["Table"].Rows[0]["DataType"].ToString() == "varchar")
            {
                parm += "\n@" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + " VARCHAR(" + ds.Tables["Table"].Rows[0]["LengthC"] + "),";
            }
            else if (ds.Tables["Table"].Rows[0]["DataType"].ToString() == "int")
            {
                parm += "\n@" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + " INT";
            }
            else if (ds.Tables["Table"].Rows[0]["DataType"].ToString() == "bigint")
            {
                parm += "\n@" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + " BIGINT";
            }
            isp += parm;
            isp += "\nAS\n";
            isp += "BEGIN\n";
            isp += "\tDELETE FROM " + "[" + schema + "]" + "." + "[" + tablename + "]" + "\n\t WHERE " + ds.Tables["Table"].Rows[0]["ColumnName"].ToString() + "=" + "@" + ds.Tables["Table"].Rows[0]["ColumnName"].ToString();
            isp += "\nEND";
            return isp.ToString();
        }

    }
}
