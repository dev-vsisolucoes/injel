using com.sotisolutions.khronus.dal.dbo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vsi.Sync
{
    [TableAttr("esao")]
    public class ProdutoModel : BusinessObjectBase
    {
        [FieldAttr]
        [KeyAttr]
        [UUIDAttr]
        public String ESAO_ID { get; set; }

        [FieldAttr]
        public int ESAO_FILIAL { get; set; }

        [FieldAttr]
        public String ESAO_COD_PRO { get; set; }

        [FieldAttr]
        public String ESAO_TIPO_CAD_PROD { get; set; }

        [FieldAttr]
        public String ESAO_REV_PROD { get; set; }

        [FieldAttr]
        public String ESAO_NUM_PROD { get; set; }

        [FieldAttr]
        public String ESAO_TIP_PRO { get; set; }

        [FieldAttr]
        public int ESAO_PROD_COMPRA { get; set; } //boolean

        [FieldAttr]
        public int ESAO_PROD_VENDA { get; set; } //boolean

        [FieldAttr]
        public String ESAO_COD_REP { get; set; } 

        [FieldAttr]
        public String ESAO_DESCRICAO { get; set; }

        [FieldAttr]
        public String ESAO_DESCRICAO_EN { get; set; }

        [FieldAttr]
        public String ESAO_DET_PRO { get; set; }

        [FieldAttr]
        public String ESAO_DET_PRO_EN { get; set; }

        [FieldAttr]
        public String ESAO_COD_UNI_MED { get; set; }

        [FieldAttr]
        public String ESAO_PES_LIQ { get; set; }

        [FieldAttr]
        public String ESAO_MASCARA { get; set; }
        
        [FieldAttr]
        public String ESAO_PRE_BAS { get; set; }

        [FieldAttr]
        public String ESAO_FCA_2 { get; set; }

        [FieldAttr]
        public String ESAO_NCM_PROD { get; set; }

        [FieldAttr]
        public String ESAO_CEST { get; set; }

        [FieldAttr]
        public String ESAO_QTD_FRA { get; set; } //boolean

        [FieldAttr]
        public float ESAO_DES_MAX { get; set; }

        [FieldAttr]
        public float ESAO_FAT_VEN { get; set; }

        [FieldAttr]
        public int ESAO_ATIVO { get; set; } //boolean

        [FieldAttr]
        public int ESAO_PRA_ENT { get; set; }

        [FieldAttr]
        public int ESAO_PRAZO_NEGOCIACAO { get; set; }

        [FieldAttr]
        public int ESAO_PRA_ENT_VENDA { get; set; }

        [FieldAttr]
        public String ESAO_IMAGEM { get; set; } //Object


        [FieldAttr]
        public String ESAO_COD_PRO_SO { get; set; }

        [FieldAttr]
        public int ESAO_SEQ_OPC_SO { get; set; }

        [FieldAttr]
        public String ESAO_DES_OPC_SO { get; set; }

        [FieldAttr]
        public int ESAO_SEQ_SUB_SO { get; set; }

        [FieldAttr]
        public String ESAO_DIG_SEP { get; set; }

        [FieldAttr]
        public int ESAO_COD_DIC { get; set; }

        [FieldAttr]
        public String ESAO_REFERENCIA { get; set; }

        [FieldAttr]
        public String ESAO_MAS_PRO { get; set; }


        [FieldAttr]
        public String ESAO_DAT_REV { get; set; }

        [FieldAttr]
        public String ESAO_USU_REV { get; set; }


        [FieldAttr]
        public String ESAO_IT_CODIGO { get; set; }

        [FieldAttr]
        public int ESAO_ORIGEM_PROD { get; set; }


        [FieldAttr]
        public String ESAO_SIT_PRO { get; set; }


        [FieldAttr]
        public string ESAO_DAT_VAL { get; set; }

        [FieldAttr]
        public String ESAO_PRE_MASCARA { get; set; } //boolean

        [FieldAttr]
        public String ESAO_MODELO { get; set; }

        [FieldAttr]
        public String ESAO_SERIAL { get; set; }

        [FieldAttr]
        public String ESAO_PART_NUMBER { get; set; }

        [FieldAttr]
        public String ESAO_LOTE { get; set; }

        [FieldAttr]
        public String ESAO_PER_ESC { get; set; }

        [FieldAttr]
        public String ESAO_PER_LEI { get; set; }

        [FieldAttr]
        public float ESAO_FAT_CUS { get; set; }


        [FieldAttr]
        public float ESAO_PRE_CUS { get; set; }

        [FieldAttr]
        public String ESAO_COD_CAB { get; set; }

        [FieldAttr]
        public int ESAO_INCALT { get; set; } //boolean

        [FieldAttr]
        public int ESAO_QTSUBOPC { get; set; } //boolean

        [FieldAttr]
        public int ESAO_GERA_DIC { get; set; } //boolean

        [FieldAttr]
        public int ESAO_GERA_DESC { get; set; } //boolean


        [FieldAttr]
        public int ESAO_RES_MAN { get; set; } //boolean

        [FieldAttr]
        public String ESAO_CAD_ISS { get; set; }

        [FieldAttr]
        public DateTime ESAO_DT_ULT_ALT { get; set; }

        [FieldAttr]
        public String ESAO_USU_ULT_ALT { get; set; }

        [FieldAttr]
        public String ESAO_COD_BARRA { get; set; }

        [FieldAttr]
        public String ESAO_COD_FABRICANTE { get; set; }

        [FieldAttr]
        public String ESAO_COD_FAMILIA { get; set; }

        [FieldAttr]
        public float ESAO_PESO_BRUTO { get; set; }

        [FieldAttr]
        public float ESAO_PESO_LIQUIDO { get; set; }

        [FieldAttr]
        public float ESAO_CUSTO_COMPRA { get; set; }

        [FieldAttr]
        public float ESAO_CUSTO_PROCESSO { get; set; }

        [FieldAttr]
        public float ESAO_CUSTO_ANTERIOR { get; set; }

        [FieldAttr]
        public float ESAO_CUSTO_ULTIMO { get; set; }

        [FieldAttr]
        public float ESAO_CUSTO_LIQ { get; set; }

        [FieldAttr]
        public DateTime ESAO_CUSTO_LIQ_DT_ULT_ALTERACAO { get; set; }

        [FieldAttr]
        public float ESAO_CUSTO_MEDIO_PONDERADO { get; set; }

        [FieldAttr]
        public float ESAO_PERC_DESC { get; set; }

        [FieldAttr]
        public float ESAO_VL_DESC { get; set; }

        [FieldAttr]
        public float ESAO_PER_COM { get; set; }

        [FieldAttr]
        public float ESAO_PER_COM_MAX { get; set; }

        [FieldAttr]
        public float ESAO_PORC_LUCRO { get; set; }

        [FieldAttr]
        public float ESAO_PDV_PRECO_VENDA { get; set; }

        [FieldAttr]
        public String ESAO_PDV_IMP_CFOP { get; set; }

        [FieldAttr]
        public String ESAO_PDV_IMP_ICMS_CST { get; set; }

        [FieldAttr]
        public float ESAO_PDV_IMP_ICMS_ALIQ { get; set; }

        [FieldAttr]
        public float ESAO_PDV_IMP_ICMS_ST_ALIQ_PRO { get; set; }

        [FieldAttr]
        public float ESAO_PDV_IMP_ICMS_ST_ALIQ_INT { get; set; }

        [FieldAttr]
        public float ESAO_PDV_IMP_ICMS_ST_MVA { get; set; }

        [FieldAttr]
        public String ESAO_PDV_IMP_PIS_CST { get; set; }

        [FieldAttr]
        public float ESAO_PDV_IMP_PIS_ALIQ { get; set; }


        [FieldAttr]
        public String ESAO_PDV_IMP_COFINS_CST { get; set; }

        [FieldAttr]
        public float ESAO_PDV_IMP_COFINS_ALIQ { get; set; }

        [FieldAttr]
        public String ESAO_COD_MOEDA { get; set; }

        [FieldAttr]
        public decimal ESAO_FATOR_NACION { get; set; }

        [FieldAttr]
        public int ESAO_MARGEM_LUCRO_FIXA { get; set; } //boolean

        [FieldAttr]
        public float ESAO_EST_MINIMO { get; set; }

        [FieldAttr]
        public float ESAO_QTD_MIN_COMPRA { get; set; }

        [FieldAttr]
        public int ESAO_VL_MULTIPLO { get; set; } //boolean

        [FieldAttr]
        public String ESAO_COD_CENTRO_CUSTO { get; set; }

        [FieldAttr]
        public int ESAO_NAO_CONTROLA_ESTOQUE { get; set; } //boolean

        [FieldAttr]
        public int ESAO_NAO_CONTROLA_CUSTO { get; set; } //boolean

        [FieldAttr]
        public String ESAO_TIPO_CAD_REF_PROD { get; set; }

        [FieldAttr]
        public String ESAO_COD_REF_PROD { get; set; }

        [FieldAttr]
        public String ESAO_COD_ROTEIRO { get; set; }

        [FieldAttr]
        public int ESAO_PRODUZIDO { get; set; } //boolean

        [FieldAttr]
        public int ESAO_INATIVO { get; set; } //boolean

        [FieldAttr]
        public String ESAO_TIPO_CADASTRO { get; set; }

        [FieldAttr]
        public String ESAO_COD_CLI_FOR { get; set; }

        [FieldAttr]
        public String ESAO_GRUPO_COD { get; set; }

        [FieldAttr]
        public String ESAO_SUB_GRUPO_COD { get; set; }

        [FieldAttr]
        public String ESAO_DESENHO_ID { get; set; }

        [FieldAttr]
        public String ESAO_OBS_VENDA { get; set; }

        [FieldAttr]
        public int ESAO_PRECISA_ATUALIZAR_CUSTO { get; set; } //boolean

        [FieldAttr]
        public int ESAO_PRODUTO_KANBAN { get; set; } //boolean

        [FieldAttr]
        public float ESAO_CUSTO_VENDA { get; set; }

        [FieldAttr]
        public DateTime ESAO_DATA_ULT_ENTRADA { get; set; }

    }
}
