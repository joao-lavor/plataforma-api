using System.ComponentModel;

namespace Plataforma.Core.Enums
{
    public enum PlataformaErrors
    {

        #region Customer

        [Description("É necessário informar um e-mail valido")]
        Customer_Post_Email_Is_Invalid,

        [Description("É necessário informar um documento valido")]
        Customer_Post_Document_Is_Invalid,

        [Description("E-mail informado ja existe cadastrado para outro cliente")]
        Customer_Email_Cannot_Be_Duplicated,

        [Description("Documento informado ja existe cadastrado para outro cliente")]
        Customer_Document_Cannot_Be_Duplicated,

        [Description("É necessário informar o nome do cliente")]
        Customer_Post_Name_Cannot_Be_Null_Or_Empty,

        [Description("É necessário informar o documento do cliente")]
        Customer_Post_Document_Cannot_Be_Null_Or_Empty,

        [Description("É necessário informar o email do cliente")]
        Customer_Post_Email_Cannot_Be_Null_Or_Empty,

        [Description("É necessário informar um cliente válido")]
        Customer_Customer_Is_Invalid,

        [Description("Falha ao atualizar cliente")]
        Customer_Put_cannot_Be_Save,

        [Description("Falha ao cadastrar cliente")]
        Customer_Post_cannot_Be_Save,
        #endregion

        #region Product

        [Description("É necessário informar o codigo do produto")]
        Product_Post_ProductCode_Cannot_Be_Null_Or_Empty,

        [Description("É necessário informar o identificador do produto")]
        Product_ProductId_is_Invalid,

        [Description("Codigo informado ja existe cadastrado para outro produto")]
        Product_Code_Cannot_Be_Duplicated,

        [Description("Preço do produto deve ser maior que zero")]
        Product_Price_Cannot_Be_Zero,

        [Description("É necessário informar a descrição do produto")]
        Product_Post_Description_Cannot_Be_Null_Or_Empty,

        [Description("Falha ao atualizar produto")]
        Product_Put_cannot_Be_Save,

        [Description("Falha ao cadastrar produto")]
        Product_Post_cannot_Be_Save


        #endregion


    }
}
