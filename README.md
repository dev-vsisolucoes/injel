# README #

This README would normally document whatever steps are necessary to get your application up and running.

### Etiqueta BARTENDER ###

SELECT ESAO_COD_PRO AS 'Codigo', ESAO_COD_BARRA AS 'CODBAR', ESAO_NUM_PROD, AZ_DESCRICAO Localizacao, ESAO_DESCRICAO AS 'Descricao'
FROM esao
LEFT JOIN esau ON esau.ESAU_FILIAL=esao.ESAO_FILIAL AND esau.ESAU_COD_PRODUTO=esao.ESAO_COD_PRO
LEFT JOIN tbaz ON tbaz.AZ_FILIAL=esao.ESAO_FILIAL AND tbaz.AZ_CODIGO=esau.ESAU_COD_LOCAL
WHERE esao.ESAO_FILIAL=13
ORDER BY CAST(ESAO_COD_PRO AS INT)


SELECT DISTINCT `CODBAR`, `Codigo`, `Localizacao`, `Descricao` FROM `Produto` ORDER BY `Codigo` 

195(2),309(2),423(3),429(3),834,1017(2),1057(8),1306(4),1308,1750,1785,1786(4),1892(2),1985(10),2068,2692(3),2735(2),2778(2),2863,3215(2),3731(2),4090(5),

### How do I get set up? ###

* Summary of set up
* Configuration
* Dependencies
* Database configuration
* How to run tests
* Deployment instructions

### Contribution guidelines ###

* Writing tests
* Code review
* Other guidelines

### Who do I talk to? ###

* Repo owner or admin
* Other community or team contact