Imports Microsoft.Data.Sqlite

Module Module2
    'Declaração de Variaves Publicas
    Public diretorio As String
    Public db As New ADODB.Connection 'variavel do banco de dados
    Public rs As New ADODB.Recordset ' variavel das tabelas
    Public sql As String 'query de leitura e escrita
    Public cont As Integer '
    Public lucro As Double
    Public lucrotxt As String
    Public venda As Double
    Public custo As Double



    Sub Carregar_tipo()
        Try
            With Form1.cmb_campo.Items
                .Add("Descrição")
                .Add("Categoria")
                .Add("Marca")
            End With
            Form1.cmb_campo.SelectedIndex = 1
        Catch ex As Exception
            MsgBox("Erro ao carregar os dados!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "ATENÇÃO")
        End Try
    End Sub

    Sub Conecta_banco()
        Try
            db = CreateObject("ADODB.Connection")
            db.Open("Provider=SQLOLEDB;Data Source=LAB5-04;Initial Catalog=cad_item;trusted_connection=yes;")
            MsgBox("Conexão OK", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
        Catch ex As Exception
            MsgBox("Erro ao Conectar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "AVISO")
        End Try
    End Sub
    Sub Limpar_cadastro()
        Try
            With Form1
                .txt_nome.Clear()
                .txt_venda.Clear()
                .txt_marca.Clear()
                .txt_categ.Clear()
                .txt_qtde.Clear()
                .txt_venda.Clear()
                .txt_custo.Clear()
                .txt_data.Value = Now
                .img_foto.Load(Application.StartupPath & "\icones\add (2).png")
                .txt_nome.Focus()
            End With
        Catch ex As Exception
            Exit Sub
        End Try
    End Sub
    Sub Carregar_dados()

        Try
            sql = $"select * from tb_cadastro order by nome asc"
            rs = db.Execute(sql)

            With Form1.dgv_dados
                cont = 0
                .Rows.Clear()
                Do While rs.EOF = False
                    cont += 1

                    .Rows.Add(rs.Fields(1).Value, rs.Fields(3).Value, rs.Fields(4).Value, rs.Fields(5).Value, rs.Fields(6).Value, rs.Fields(7).Value)
                    rs.MoveNext() 'mover para proximo registro
                Loop

            End With
        Catch ex As Exception
            MsgBox("Erro ao carregar os dados!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "ATENÇÃO")
        End Try

    End Sub
End Module
'End Module
