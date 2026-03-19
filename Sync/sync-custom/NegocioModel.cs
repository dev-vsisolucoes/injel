using com.sotisolutions.khronus.dal.dbo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Vsi.Sync.Custom
{
    [TableAttr("tban")]
    public class NegocioModel : BusinessObjectBase
    {
        [FieldAttr]
        [KeyAttr]
        [UUIDAttr]
        public String AN_ID { get; set; }

        [FieldAttr]
        public int AN_FILIAL { get; set; }

        [FieldAttr]
        public String AN_CODIGO { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD { get; set; }

        [FieldAttr]
        public String AN_TIPO_PESSOA { get; set; }

        [FieldAttr]
        public String AN_NOME { get; set; }

        [FieldAttr]
        public String AN_NOME_FANTASIA { get; set; }

        [FieldAttr]
        public String AN_RAZAO_SOCIAL { get; set; }

        [FieldAttr]
        public String AN_CNPJ_CPF { get; set; }

        [FieldAttr]
        public String AN_IE_RG { get; set; }

        [FieldAttr]
        public String AN_COD_CEP { get; set; }
        [FieldAttr]
        public String AN_CEP_NUMERO { get; set; }

        [FieldAttr]
        public String AN_ENDERECO { get; set; }

        [FieldAttr]
        public String AN_BAIRRO { get; set; }

        [FieldAttr]
        public String AN_COD_CIDADE { get; set; }

        [FieldAttr]
        public String AN_COD_UF { get; set; }

        [FieldAttr]
        public String AN_COD_PAIS { get; set; }

        [FieldAttr]
        public String AN_NUMERO { get; set; }

        [FieldAttr]
        public String AN_COMPLEMENTO { get; set; }

        [FieldAttr]
        public String AN_EMAIL { get; set; }

        [FieldAttr]
        public String AN_EMAIL_NF { get; set; }

        [FieldAttr]
        public String AN_FONE1 { get; set; }

        [FieldAttr]
        public String AN_FONE2 { get; set; }

        [FieldAttr]
        public String AN_CEL { get; set; }

        [FieldAttr]
        public String AN_FAX { get; set; }

        [FieldAttr]
        public String AN_RAMAL { get; set; }

        [FieldAttr]
        public String AN_COD_CLIENTE { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD_CLIENTE { get; set; }

        [FieldAttr]
        public String AN_COD_CLIENTE_ENTREGA { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD_CLIENTE_ENTR { get; set; }

        [FieldAttr]
        public String AN_COD_CLIENTE_COBRANCA { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD_CLIENTE_COBR { get; set; }

        [FieldAttr]
        public String AN_COD_CLIENTE_FATURA { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD_CLIENTE_FAT { get; set; }

        [FieldAttr]
        public String AN_COD_TRANSPORTADORA { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD_TRANSP { get; set; }

        [FieldAttr]
        public String AN_COD_ATIVIDADE { get; set; }

        [FieldAttr]
        public String AN_COD_VENDEDOR { get; set; }

        [FieldAttr]
        public String AN_COD_ORCAMENTISTA { get; set; }

        [FieldAttr]
        public String AN_COD_COND_COMERCIAL { get; set; }

        [FieldAttr]
        public String AN_TIPO_CAD_VENDEDOR { get; set; }

        [FieldAttr]
        public String AN_CONTATO { get; set; }

        [FieldAttr]
        public String AN_SETOR_CONTATO { get; set; }

        [FieldAttr]
        public String AN_BLOQUEIO { get; set; }

        [FieldAttr]
        public String AN_MOTIVO_BLOQ { get; set; }

        [FieldAttr]
        public String AN_PGTO_ANTECIPADO { get; set; }

        [FieldAttr]
        public String AN_OBS { get; set; }

        [FieldAttr]
        public String AN_RECEBE_COMISSAO { get; set; }

        [FieldAttr]
        public String AN_COMISSAO { get; set; }

        [FieldAttr]
        public String AN_COD_COND_PGTO { get; set; }

        [FieldAttr]
        public String AN_COD_CLASS { get; set; }

        [FieldAttr]
        public String AN_COD_CARGO { get; set; }

        [FieldAttr]
        public String AN_TP_REMUN { get; set; }

        [FieldAttr]
        public String AN_SITUACAO { get; set; }

        [FieldAttr]
        public String AN_DT_ADMISSAO { get; set; }

        [FieldAttr]
        public String AN_DT_DEMISSAO { get; set; }

        [FieldAttr]
        public String AN_HORA_DIA { get; set; }

        [FieldAttr]
        public String AN_HORAS_ALM { get; set; }

        [FieldAttr]
        public String AN_ENTRADA1 { get; set; }

        [FieldAttr]
        public String AN_SAIDA1 { get; set; }

        [FieldAttr]
        public String AN_ENTRADA2 { get; set; }

        [FieldAttr]
        public String AN_SAIDA2 { get; set; }

        [FieldAttr]
        public String AN_FOTO { get; set; }

        [FieldAttr]
        public String AN_EST_CIVIL { get; set; }

        [FieldAttr]
        public String AN_SEXO { get; set; }

        [FieldAttr]
        public String AN_DT_NASC { get; set; }

        [FieldAttr]
        public String AN_SALARIO { get; set; }

        [FieldAttr]
        public String AN_VENCTO_ASO { get; set; }

        [FieldAttr]
        public String AN_AVISO_ASO { get; set; }

        [FieldAttr]
        public int AN_CRT { get; set; }

        [FieldAttr]
        public String AN_INSC_MUNICIPAL { get; set; }

        [FieldAttr]
        public String AN_CNAE { get; set; }

        [FieldAttr]
        public String AN_HOME_PAGE { get; set; }

        [FieldAttr]
        public String AN_LOGOTIPO { get; set; }

        [FieldAttr]
        public String AN_PROPAGANDA { get; set; }

        [FieldAttr]
        public String AN_LIMITE_CREDITO_UTILIZA { get; set; }

        [FieldAttr]
        public String AN_LIMITE_CREDITO_VALOR { get; set; }

        [FieldAttr]
        public String AN_LIMITE_CREDITO_DATA_VENCTO { get; set; }

        [FieldAttr]
        public int AN_IND_IE_DEST { get; set; }

        [FieldAttr]
        public int AN_INATIVO { get; set; }

        [FieldAttr]
        public DateTime AN_DT_ULT_ALT { get; set; }

        [FieldAttr]
        public String AN_USU_ULT_ALT { get; set; }

        [FieldAttr]
        public String LIXO_AN_COD_TIPO_PROPOSTA { get; set; }

        [FieldAttr]
        public String AN_PERC_LUCRO { get; set; }

        [FieldAttr]
        public DateTime AN_DT_CADASTRO { get; set; }

        [FieldAttr]
        public DateTime AN_DT_INCLUSAO { get; set; }

        [FieldAttr]
        public int AN_USU_INCLUSAO { get; set; }

        [FieldAttr]
        public String AN_ALERTA_VENDA_ATRASO { get; set; }

        [FieldAttr]
        public String AN_CERT_DIGITAL_TIPO { get; set; }

        [FieldAttr]
        public String AN_CERT_DIGITAL_SENHA { get; set; }

        [FieldAttr]
        public String AN_CERT_DIGITAL { get; set; }

    }
}
