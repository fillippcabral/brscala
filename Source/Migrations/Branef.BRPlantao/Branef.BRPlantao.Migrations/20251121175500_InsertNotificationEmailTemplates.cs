using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251121175500)]
public class InsertNotificationEmailTemplates : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
        INSERT INTO NotificationTemplate (IsHtml, Language, Parameters, Name, Server, FromName, FromAddress, ReplyToAddress, BounceAddress, Subject, Body, ClassBuilder)
        VALUES (1, 'pt-BR', NULL, 'FIRST_ACCESS_EMAIL', NULL, 'BR PLANTÃO - Primeiro Acesso', 'naoresponda@pglsmais.com.br', NULL, NULL, 
        'BR - PLANTÃO - Primeiro acesso ','
        <!DOCTYPE html>
<html lang=""pt-BR"">
  <head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <title>Email - Senha temporária</title>
    <!--[if mso]>
      <style type=""text/css"">
        body,
        table,
        td {
          font-family: Arial, sans-serif !important;
        }
      </style>
    <![endif]-->
  </head>
  <body
    style=""
      margin: 0;
      padding: 0;
      background-color: #f0f0f3;
      font-family: Arial, sans-serif;
    ""
  >
    <!-- Subject: Email - Senha temporária -->

    <table
      role=""presentation""
      cellspacing=""0""
      cellpadding=""0""
      border=""0""
      width=""100%""
      style=""background-color: #f0f0f3; padding: 40px 20px""
    >
      <tr>
        <td align=""center"">
          <!-- Main Content Container -->
          <table
            role=""presentation""
            cellspacing=""0""
            cellpadding=""0""
            border=""0""
            width=""600""
            style=""
              max-width: 600px;
              background-color: #ffffff;
              border-radius: 12px;
              overflow: hidden;
            ""
          >
            <!-- Header -->
            <tr>
              <td style=""padding: 30px 30px 20px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Logo -->
                    <td align=""left"" style=""vertical-align: middle"">
                      <img
                        src=""https://branef-brplantao.s3.us-east-2.amazonaws.com/galeria/br-plantao-logo.png""
                        alt=""BR Plantão""
                        style=""max-width: 150px; height: auto; display: block""
                      />
                    </td>
                    <!-- Date/Time -->
                    <td
                      align=""right""
                      style=""
                        vertical-align: middle;
                        font-size: 14px;
                        color: #808080;
                      ""
                    >
                      {{Parameters.Date}} | {{Parameters.Time}}
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Main Body -->
            <tr>
              <td style=""padding: 10px"">
                <!-- Dotted Border Container -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                  style=""padding: 15px""
                >
                  <tr>
                    <td>
                      <!-- Greeting -->
                      <h1
                        style=""
                          margin: 0 0 20px 0;
                          font-size: 28px;
                          font-weight: bold;
                          color: #2a2a2a;
                          line-height: 1.3;
                        ""
                      >
                        Olá, {{Parameters.Name}}
                      </h1>

                      <!-- Instruction -->
                      <p
                        style=""
                          font-size: 16px;
                          color: #2a2a2a;
                          line-height: 1.6;
                        ""
                      >
                        Seja bem-vindo(a) ao BR Plantão. Utilize a senha
                        temporária e o link abaixo para acessar o sistema.
                      </p>
                      <p
                        style=""
                          margin: 0 0 10px 0;
                          font-size: 20px;
                          color: #2a2a2a;
                          text-align: center;
                          font-weight: bold;
                        ""
                      >
                        {{Parameters.Password}}
                      </p>
                    </td>
                  </tr>
                </table>

                <!-- Button -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td align=""center"">
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                      >
                        <tr>
                          <td
                            style=""
                              background-color: #0090ff;
                              border-radius: 6px;
                              padding: 16px 40px;
                            ""
                          >
                            <a
                              href=""{{Parameters.URL}}""
                              style=""
                                display: inline-block;
                                text-decoration: none;
                                color: #ffffff;
                                font-size: 16px;
                                font-weight: bold;
                                line-height: 1.4;
                              ""
                            >
                              Clique aqui para acessar o sistema
                            </a>
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Footer -->
            <tr>
              <td style=""padding: 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Contact Email -->
                    <td
                      align=""left""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    >
                      {{Parameters.SupportEmail}}
                    </td>
                    <!-- Phone Number -->
                    <td
                      align=""right""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    ></td>
                  </tr>
                </table>

                <!-- Copyright -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""
                        font-size: 12px;
                        color: #808080;
                        padding-bottom: 10px;
                      ""
                    >
                      © Copyright - BR Plantão. - Todos os direitos reservados
                    </td>
                  </tr>
                </table>

                <!-- Disclaimer -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""font-size: 12px; color: #808080; line-height: 1.5""
                    >
                      Este é um e-mail automático e foi enviado pela equipe do
                      BR Plantão, por favor não responda.
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </body>
</html>
' , NULL);");

        Execute.Sql(@"
        INSERT INTO NotificationTemplate (IsHtml, Language, Parameters, Name, Server, FromName, FromAddress, ReplyToAddress, BounceAddress, Subject, Body, ClassBuilder)
        VALUES (1, 'pt-BR', NULL, 'REQUEST_CHANGE_PASSWORD_EMAIL', NULL, 'BR PLANTÃO - Redefinição de senha', 'naoresponda@pglsmais.com.br', NULL, NULL, 
        'BR - PLANTÃO - Redefinição de senha','
        <!DOCTYPE html>
<html lang=""pt-BR"">
  <head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <title>Email - Senha temporária</title>
    <!--[if mso]>
      <style type=""text/css"">
        body,
        table,
        td {
          font-family: Arial, sans-serif !important;
        }
      </style>
    <![endif]-->
  </head>
  <body
    style=""
      margin: 0;
      padding: 0;
      background-color: #f0f0f3;
      font-family: Arial, sans-serif;
    ""
  >
    <!-- Subject: Email - Senha temporária -->

    <table
      role=""presentation""
      cellspacing=""0""
      cellpadding=""0""
      border=""0""
      width=""100%""
      style=""background-color: #f0f0f3; padding: 40px 20px""
    >
      <tr>
        <td align=""center"">
          <!-- Main Content Container -->
          <table
            role=""presentation""
            cellspacing=""0""
            cellpadding=""0""
            border=""0""
            width=""600""
            style=""
              max-width: 600px;
              background-color: #ffffff;
              border-radius: 12px;
              overflow: hidden;
            ""
          >
            <!-- Header -->
            <tr>
              <td style=""padding: 30px 30px 20px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Logo -->
                    <td align=""left"" style=""vertical-align: middle"">
                      <img
                        src=""https://branef-brplantao.s3.us-east-2.amazonaws.com/galeria/br-plantao-logo.png""
                        alt=""BR Plantão""
                        style=""max-width: 150px; height: auto; display: block""
                      />
                    </td>
                    <!-- Date/Time -->
                    <td
                      align=""right""
                      style=""
                        vertical-align: middle;
                        font-size: 14px;
                        color: #808080;
                      ""
                    >
                      {{Parameters.Date}} | {{Parameters.Time}}
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Main Body -->
            <tr>
              <td style=""padding: 10px"">
                <!-- Dotted Border Container -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                  style=""padding: 15px""
                >
                  <tr>
                    <td>
                      <!-- Greeting -->
                      <h1
                        style=""
                          margin: 0 0 20px 0;
                          font-size: 28px;
                          font-weight: bold;
                          color: #2a2a2a;
                          line-height: 1.3;
                        ""
                      >
                        Olá, {{Parameters.Name}}
                      </h1>

                      <!-- Instruction -->
                      <p style=""font-size: 16px; color: #2a2a2a"">
                        Utilize o link abaixo para prosseguir com sua
                        recuperação de senha
                      </p>
                    </td>
                  </tr>
                </table>

                <!-- Button -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td align=""center"">
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                      >
                        <tr>
                          <td
                            style=""
                              background-color: #0090ff;
                              border-radius: 6px;
                              padding: 16px 40px;
                            ""
                          >
                            <a
                              href=""{{Parameters.URL}}""
                              style=""
                                display: inline-block;
                                text-decoration: none;
                                color: #ffffff;
                                font-size: 16px;
                                font-weight: bold;
                                line-height: 1.4;
                              ""
                            >
                              Clique aqui redefinir sua senha
                            </a>
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Footer -->
            <tr>
              <td style=""padding: 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Contact Email -->
                    <td
                      align=""left""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    >
                      {{Parameters.SupportEmail}}
                    </td>
                    <!-- Phone Number -->
                    <td
                      align=""right""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    ></td>
                  </tr>
                </table>

                <!-- Copyright -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""
                        font-size: 12px;
                        color: #808080;
                        padding-bottom: 10px;
                      ""
                    >
                      © Copyright - BR Plantão. - Todos os direitos reservados
                    </td>
                  </tr>
                </table>

                <!-- Disclaimer -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""font-size: 12px; color: #808080; line-height: 1.5""
                    >
                      Este é um e-mail automático e foi enviado pela equipe do
                      BR Plantão, por favor não responda.
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </body>
</html>
' , NULL);");

        Execute.Sql(@"
        INSERT INTO NotificationTemplate (IsHtml, Language, Parameters, Name, Server, FromName, FromAddress, ReplyToAddress, BounceAddress, Subject, Body, ClassBuilder)
        VALUES (1, 'pt-BR', NULL, 'DOCTOR_FIRST_ACCESS_DOCTOR_EMAIL', NULL, 'BR PLANTÃO - Primeiro Acesso', 'naoresponda@pglsmais.com.br', NULL, NULL, 
        'BR - PLANTÃO - Primeiro acesso ','
        <!DOCTYPE html>
<html lang=""pt-BR"">
  <head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <title>Email - Verificação de email</title>
    <!--[if mso]>
      <style type=""text/css"">
        body,
        table,
        td {
          font-family: Arial, sans-serif !important;
        }
      </style>
    <![endif]-->
  </head>
  <body
    style=""
      margin: 0;
      padding: 0;
      background-color: #f0f0f3;
      font-family: Arial, sans-serif;
    ""
  >
    <!-- Subject: Email - Verificação de email -->

    <table
      role=""presentation""
      cellspacing=""0""
      cellpadding=""0""
      border=""0""
      width=""100%""
      style=""background-color: #f0f0f3; padding: 40px 20px""
    >
      <tr>
        <td align=""center"">
          <!-- Main Content Container -->
          <table
            role=""presentation""
            cellspacing=""0""
            cellpadding=""0""
            border=""0""
            width=""600""
            style=""
              max-width: 600px;
              background-color: #ffffff;
              border-radius: 12px;
              overflow: hidden;
            ""
          >
            <!-- Header -->
            <tr>
              <td style=""padding: 30px 30px 20px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Logo -->
                    <td align=""left"" style=""vertical-align: middle"">
                      <img
                        src=""https://branef-brplantao.s3.us-east-2.amazonaws.com/galeria/br-plantao-logo-app.png""
                        alt=""BR Plantão""
                        style=""max-width: 150px; height: auto; display: block""
                      />
                    </td>
                    <!-- Date/Time -->
                    <td
                      align=""right""
                      style=""
                        vertical-align: middle;
                        font-size: 14px;
                        color: #808080;
                      ""
                    >
                      {{ Parameters.Date }} | {{ Parameters.Time }}
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Main Body -->
            <tr>
              <td style=""padding: 10px"">
                <!-- Dotted Border Container -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                  style=""padding: 15px""
                >
                  <tr>
                    <td>
                      <!-- Greeting -->
                      <h1
                        style=""
                          margin: 0 0 20px 0;
                          font-size: 28px;
                          font-weight: bold;
                          color: #2a2a2a;
                          line-height: 1.3;
                        ""
                      >
                        Olá, {{ Parameters.Name }}
                      </h1>

                      <!-- Instruction -->
                      <p style=""font-size: 16px; color: #2a2a2a"">
                        Bem-vindo ao BR Plantão! Clique no botão abaixo para
                        verificar seu email e ativar sua conta.
                      </p>
                    </td>
                  </tr>
                </table>

                <!-- Button -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td align=""center"">
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                      >
                        <tr>
                          <td
                            style=""
                              background-color: #26a2b1;
                              border-radius: 6px;
                              padding: 16px 40px;
                            ""
                          >
                            <a
                              href=""{{ Parameters.URL }}""
                              style=""
                                display: inline-block;
                                text-decoration: none;
                                color: #ffffff;
                                font-size: 16px;
                                font-weight: bold;
                                line-height: 1.4;
                              ""
                            >
                              Verificar meu email
                            </a>
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Footer -->
            <tr>
              <td style=""padding: 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Contact Email -->
                    <td
                      align=""left""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    >
                      {{ Parameters.SupportEmail }}
                    </td>
                    <!-- Phone Number -->
                    <td
                      align=""right""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    ></td>
                  </tr>
                </table>

                <!-- Copyright -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""
                        font-size: 12px;
                        color: #808080;
                        padding-bottom: 10px;
                      ""
                    >
                      © Copyright - BR Plantão. - Todos os direitos reservados
                    </td>
                  </tr>
                </table>

                <!-- Disclaimer -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""font-size: 12px; color: #808080; line-height: 1.5""
                    >
                      Este é um e-mail automático e foi enviado pela equipe do
                      BR Plantão, por favor não responda.
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </body>
</html>

' , NULL);");

        Execute.Sql(@"
        INSERT INTO NotificationTemplate (IsHtml, Language, Parameters, Name, Server, FromName, FromAddress, ReplyToAddress, BounceAddress, Subject, Body, ClassBuilder)
        VALUES (1, 'pt-BR', NULL, 'DOCTOR_REQUEST_CHANGE_PASSWORD_EMAIL', NULL, 'BR PLANTÃO - Redefinição de senha', 'naoresponda@pglsmais.com.br', NULL, NULL, 
        'BR - PLANTÃO - Redefinição de senha','
        <!DOCTYPE html>
<html lang=""pt-BR"">
  <head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <title>Email - Recuperação de senha</title>
    <!--[if mso]>
      <style type=""text/css"">
        body,
        table,
        td {
          font-family: Arial, sans-serif !important;
        }
      </style>
    <![endif]-->
  </head>
  <body
    style=""
      margin: 0;
      padding: 0;
      background-color: #f0f0f3;
      font-family: Arial, sans-serif;
    ""
  >
    <!-- Subject: Email - Senha temporária -->

    <table
      role=""presentation""
      cellspacing=""0""
      cellpadding=""0""
      border=""0""
      width=""100%""
      style=""background-color: #f0f0f3; padding: 40px 20px""
    >
      <tr>
        <td align=""center"">
          <!-- Main Content Container -->
          <table
            role=""presentation""
            cellspacing=""0""
            cellpadding=""0""
            border=""0""
            width=""600""
            style=""
              max-width: 600px;
              background-color: #ffffff;
              border-radius: 12px;
              overflow: hidden;
            ""
          >
            <!-- Header -->
            <tr>
              <td style=""padding: 30px 30px 20px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Logo -->
                    <td align=""left"" style=""vertical-align: middle"">
                      <img
                        src=""https://branef-brplantao.s3.us-east-2.amazonaws.com/galeria/br-plantao-logo-app.png""
                        alt=""BR Plantão""
                        style=""max-width: 150px; height: auto; display: block""
                      />
                    </td>
                    <!-- Date/Time -->
                    <td
                      align=""right""
                      style=""
                        vertical-align: middle;
                        font-size: 14px;
                        color: #808080;
                      ""
                    >
                      {{Parameters.Date}} | {{Parameters.Time}}
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Main Body -->
            <tr>
              <td style=""padding: 10px"">
                <!-- Dotted Border Container -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                  style=""padding: 15px""
                >
                  <tr>
                    <td>
                      <!-- Greeting -->
                      <h1
                        style=""
                          margin: 0 0 20px 0;
                          font-size: 28px;
                          font-weight: bold;
                          color: #2a2a2a;
                          line-height: 1.3;
                        ""
                      >
                        Olá, {{Parameters.Name}}
                      </h1>

                      <!-- Instruction -->
                      <p style=""font-size: 16px; color: #2a2a2a"">
                        Utilize o link abaixo para prosseguir com sua
                        recuperação de senha
                      </p>
                    </td>
                  </tr>
                </table>

                <!-- Button -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td align=""center"">
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                      >
                        <tr>
                          <td
                            style=""
                              background-color: #26a2b1;
                              border-radius: 6px;
                              padding: 16px 40px;
                            ""
                          >
                            <a
                              href=""{{Parameters.URL}}""
                              style=""
                                display: inline-block;
                                text-decoration: none;
                                color: #ffffff;
                                font-size: 16px;
                                font-weight: bold;
                                line-height: 1.4;
                              ""
                            >
                              Clique aqui para redefinir sua senha
                            </a>
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Footer -->
            <tr>
              <td style=""padding: 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Contact Email -->
                    <td
                      align=""left""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    >
                      {{Parameters.SupportEmail}}
                    </td>
                    <!-- Phone Number -->
                    <td
                      align=""right""
                      style=""
                        font-size: 14px;
                        color: #2a2a2a;
                        padding-bottom: 15px;
                      ""
                    ></td>
                  </tr>
                </table>

                <!-- Copyright -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""
                        font-size: 12px;
                        color: #808080;
                        padding-bottom: 10px;
                      ""
                    >
                      © Copyright - BR Plantão. - Todos os direitos reservados
                    </td>
                  </tr>
                </table>

                <!-- Disclaimer -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""font-size: 12px; color: #808080; line-height: 1.5""
                    >
                      Este é um e-mail automático e foi enviado pela equipe do
                      BR Plantão, por favor não responda.
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </body>
</html>' , NULL);");

        Execute.Sql(@"
        INSERT INTO NotificationTemplate (IsHtml, Language, Parameters, Name, Server, FromName, FromAddress, ReplyToAddress, BounceAddress, Subject, Body, ClassBuilder)
        VALUES (1, 'pt-BR', NULL, 'DOCTOR_INSTITUTION_INVITE_EMAIL', NULL, 'BR PLANTÃO - Convite de Vínculo', 'naoresponda@pglsmais.com.br', NULL, NULL, 
        'BR - PLANTÃO - Convite de Vínculo','
        <!DOCTYPE html>
<html lang=""pt-BR"">
  <head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <title>Email - Convite de Instituição</title>
    <!--[if mso]>
      <style type=""text/css"">
        body,
        table,
        td {
          font-family: Arial, sans-serif !important;
        }
      </style>
    <![endif]-->
    <style type=""text/css"">
      .sign-in-button:hover {
        background-color: #f5f5f5 !important;
        box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15) !important;
      }
    </style>
  </head>
  <body
    style=""
      margin: 0;
      padding: 0;
      background-color: #f0f0f3;
      font-family: Arial, sans-serif;
    ""
  >
    <!-- Subject: Email - Convite de Instituição -->

    <table
      role=""presentation""
      cellspacing=""0""
      cellpadding=""0""
      border=""0""
      width=""100%""
      style=""background-color: #f0f0f3; padding: 40px 20px""
    >
      <tr>
        <td align=""center"">
          <!-- Main Content Container -->
          <table
            role=""presentation""
            cellspacing=""0""
            cellpadding=""0""
            border=""0""
            width=""700""
            style=""
              max-width: 700px;
              background-color: #ffffff;
              border-radius: 12px;
              overflow: hidden;
            ""
          >
            <!-- Header -->
            <tr>
              <td style=""padding: 30px 30px 20px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Logo -->
                    <td align=""left"" style=""vertical-align: middle"">
                      <img
                        src=""https://branef-brplantao.s3.us-east-2.amazonaws.com/galeria/br-plantao-logo-app.png""
                        alt=""BR Plantão""
                        style=""max-width: 150px; height: auto; display: block""
                      />
                    </td>
                    <!-- Date/Time -->
                    <td
                      align=""right""
                      style=""
                        vertical-align: middle;
                        font-size: 14px;
                        color: #2a2a2a;
                      ""
                    >
                      {{ Parameters.Date }} | {{ Parameters.Time }}
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
            <tr>
              <td style=""padding: 10px 30px 0px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Main Body -->
            <tr>
              <td style=""padding: 0 30px 0px 30px"">
                <!-- Greeting -->
                <h1
                  style=""
                    margin: 10px 0 20px 0;
                    font-size: 28px;
                    font-weight: bold;
                    color: #2a2a2a;
                    line-height: 1.3;
                  ""
                >
                  Olá, Dr(a)!
                </h1>

                <!-- Invitation Message -->
                <p style=""font-size: 16px; color: #60646c; line-height: 1.5"">
                  Você recebeu um convite para se vincular à instituição
                  <strong>{{ Parameters.InstitutionName }}</strong> no app do BR
                  Plantão, a plataforma que conecta médicos e instituições de
                  forma prática e organizada.
                </p>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 0 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- App Access Section -->
            <tr>
              <td style=""padding: 20px 30px"">
                <!-- Instruction -->
                <p
                  style=""
                    font-size: 16px;
                    color: #2a2a2a;
                    margin: 0 0 20px 0;
                    font-weight: bold;
                  ""
                >
                  Acesse o app para se vincular a instituição
                </p>

                <!-- Sign-in Buttons -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Google Sign-in Button -->
                    <td align=""left"" style=""padding-right: 10px; width: 50%"">
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                        width=""100%""
                      >
                        <tr>
                          <td
                            class=""sign-in-button""
                            style=""
                              background-color: #ffffff;
                              border: 1px solid #e0e0e0;
                              border-radius: 6px;
                              padding: 12px 16px;
                              text-align: center;
                              box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
                            ""
                          >
                            <a
                              href=""{{ Parameters.GoogleSignInURL }}""
                              style=""
                                display: inline-block;
                                text-decoration: none;
                                color: #2a2a2a;
                                font-size: 14px;
                                font-weight: 500;
                                line-height: 1.4;
                              ""
                            >
                              <table
                                role=""presentation""
                                cellspacing=""0""
                                cellpadding=""0""
                                border=""0""
                                width=""100%""
                              >
                                <tr>
                                  <td
                                    style=""
                                      padding-right: 8px;
                                      vertical-align: middle;
                                      width: auto;
                                    ""
                                  >
                                    <img
                                      src=""https://www.google.com/favicon.ico""
                                      alt=""Google""
                                      style=""
                                        width: 18px;
                                        height: 18px;
                                        display: block;
                                      ""
                                    />
                                  </td>
                                  <td
                                    style=""
                                      vertical-align: middle;
                                      font-weight: bold;
                                      font-size: 12px;
                                      width: 100%;
                                    ""
                                  >
                                    Iniciar sessão com Google
                                  </td>
                                </tr>
                              </table>
                            </a>
                          </td>
                        </tr>
                      </table>
                    </td>
                    <!-- Apple Sign-in Button -->
                    <td align=""right"" style=""padding-left: 10px; width: 50%"">
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                        width=""100%""
                      >
                        <tr>
                          <td
                            class=""sign-in-button""
                            style=""
                              background-color: #ffffff;
                              border: 1px solid #e0e0e0;
                              border-radius: 6px;
                              padding: 12px 16px;
                              text-align: center;
                              box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
                            ""
                          >
                            <a
                              href=""{{ Parameters.AppleSignInURL }}""
                              style=""
                                display: inline-block;
                                text-decoration: none;
                                color: #2a2a2a;
                                font-size: 14px;
                                font-weight: 500;
                                line-height: 1.4;
                              ""
                            >
                              <table
                                role=""presentation""
                                cellspacing=""0""
                                cellpadding=""0""
                                border=""0""
                                width=""100%""
                              >
                                <tr>
                                  <td
                                    style=""
                                      padding-right: 8px;
                                      vertical-align: middle;
                                      width: auto;
                                    ""
                                  >
                                    <img
                                      src=""https://www.apple.com/favicon.ico""
                                      alt=""Apple""
                                      style=""
                                        width: 18px;
                                        height: 18px;
                                        display: block;
                                      ""
                                    />
                                  </td>
                                  <td
                                    style=""
                                      vertical-align: middle;
                                      font-weight: bold;
                                      font-size: 12px;
                                      width: 100%;
                                    ""
                                  >
                                    Iniciar sessão com Apple
                                  </td>
                                </tr>
                              </table>
                            </a>
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>

                <!-- Important Note Box -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                  style=""margin-top: 20px""
                >
                  <tr>
                    <td
                      style=""
                        background-color: #f4f0fe;
                        border-radius: 6px;
                        border: 1px solid #d4cafe;
                        padding: 10px;
                        padding-left: 20px;
                      ""
                    >
                      <table
                        role=""presentation""
                        cellspacing=""0""
                        cellpadding=""0""
                        border=""0""
                        width=""100%""
                      >
                        <tr>
                          <td
                            style=""
                              font-size: 12px;
                              color: #2f265f;
                              line-height: 1.5;
                            ""
                          >
                            <div
                              style=""
                                color: #654dc4;
                                border: 1px solid #654dc4;
                                border-radius: 50%;
                                display: inline-block;
                                width: 14px;
                                height: 14px;
                                line-height: 14px;
                                text-align: center;
                                margin-right: 8px;
                                vertical-align: middle;
                              ""
                            >
                              <span
                                style=""
                                  font-size: 10px;
                                  color: #654dc4;
                                  line-height: 14px;
                                  display: inline-block;
                                  vertical-align: middle;
                                ""
                                >ℹ</span
                              >
                            </div>
                            <strong
                              >Para acessar seu convite, cadastre-se utilizando
                              o mesmo e-mail que recebeu este convite.</strong
                            >
                            <br />
                            Contas criadas com outro e-mail não serão vinculadas
                            automaticamente à instituição.
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Separator Line -->
            <tr>
              <td style=""padding: 20px 30px 0px 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td style=""border-bottom: 1px solid #e0e0e0""></td>
                  </tr>
                </table>
              </td>
            </tr>

            <!-- Footer -->
            <tr>
              <td style=""padding: 30px"">
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <!-- Contact Email -->
                    <td
                      align=""left""
                      style=""
                        font-size: 14px;
                        color: #26a2b1;
                        padding-bottom: 15px;
                      ""
                    >
                      {{ Parameters.SupportEmail }}
                    </td>
                  </tr>
                </table>

                <!-- Copyright -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""
                        font-size: 12px;
                        color: #808080;
                        padding-bottom: 10px;
                      ""
                    >
                      © Copyright - BR Plantão. - Todos os direitos reservados
                    </td>
                  </tr>
                </table>

                <!-- Disclaimer -->
                <table
                  role=""presentation""
                  cellspacing=""0""
                  cellpadding=""0""
                  border=""0""
                  width=""100%""
                >
                  <tr>
                    <td
                      align=""center""
                      style=""font-size: 12px; color: #808080; line-height: 1.5""
                    >
                      Este é um e-mail automático e foi enviado pela equipe do
                      BR Plantão, por favor não responda.
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </body>
</html>
' , NULL);");
    }

    public override void Down()
    {

    }
}
