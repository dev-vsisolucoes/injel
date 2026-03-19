using com.sotisolutions.khronus.dal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Vsi.Sync.Custom
{
    public class NegocioBO : NegocioModel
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

        public NegocioBO Find(int param1, String param2)
        {
            return (NegocioBO)DataAccessLayerManager.getInstance().Find(this, new Object[,] { { "AN_FILIAL", param1 }, { "AN_CODIGO", "'" + param2 + "'" } });
        }

        public NegocioBO Find(int param1, String param2, String param3)
        {
            return (NegocioBO)DataAccessLayerManager.getInstance().Find(this, new Object[,] { { "AN_FILIAL", param1 }, { "AN_CODIGO", "'" + param2 + "'" } }); //, { "GERAU_CODIGO", "'" + param3 + "'" } 
        }
        public DataTable GetList(int param1, String param2)
        {
            return DataAccessLayerManager.getInstance().GetList(this, new Object[,] { { "AN_FILIAL", param1 }, { "AN_CODIGO", "'" + param2 + "'" } });
        }
    }
}
