using com.sotisolutions.khronus.dal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Vsi.Sync.Custom
{

    public class ProdutoBO : ProdutoModel
    {
        public override Object Insert()
        {

            //if(this.AN_CODIGO.I)
            //{
            //    this.AN_CODIGO = Utilities.GetNumerator(this.AN_FILIAL, this.GetType().Name);
            //}            

            Object ret = DataAccessLayerManager.getInstance().Insert(this);

            return ret;
        }

        public override Object Update()
        {
            return DataAccessLayerManager.getInstance().Update(this);
        }

        public ProdutoBO Find(int param1, String param2)
        {
            return (ProdutoBO)DataAccessLayerManager.getInstance().Find(this, new Object[,] { { "ESAO_FILIAL", param1 }, { "ESAO_COD_PRO", "'" + param2 + "'" } });
        }

        public ProdutoBO Find(int param1, String param2, String param3)
        {
            return (ProdutoBO)DataAccessLayerManager.getInstance().Find(this, new Object[,] { { "ESAO_FILIAL", param1 }, { "ESAO_COD_PRO", "'" + param2 + "'" } }); //, { "GERAU_CODIGO", "'" + param3 + "'" } 
        }
        public DataTable GetList(int param1, String param2)
        {
            return DataAccessLayerManager.getInstance().GetList(this, new Object[,] { { "ESAO_FILIAL", param1 }, { "ESAO_COD_PRO", "'" + param2 + "'" } });
        }
    }
}
