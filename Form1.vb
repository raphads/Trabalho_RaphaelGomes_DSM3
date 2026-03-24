Imports Microsoft.Data.Sqlite

Public Class Form1
    Private Sub Btn_envio_Click(sender As Object, e As EventArgs) Handles btn_envio.Click
        '  lucro = CDbl(txt_venda.Text) - CDbl(txt_custo.Text)
        ' lucrotxt = CStr(lucro)
        ' Dim qtdetxt As Integer = CInt(txt_qtde.Text)

        'lucrotxt = "9.0"
        venda = CDbl(txt_venda.Text)
        custo = CDbl(txt_custo.Text)
        lucro = venda - custo

        Try
            'sql = $"select * from tb_cadastro where nome = '{txt_nome.Text}'"
            ' rs = db.Execute(sql)
            'If rs.EOF = True Then
            sql = $"insert into tb_cadastro (nome, categoria, marca, quantidade, custo, venda, lucro, data_lote, foto) values ('{txt_nome.Text}','{txt_categ.Text}','{txt_marca.Text}','{txt_qtde.Text}','{custo}','{venda}','{lucro}','{txt_data.Value.ToShortDateString}','{diretorio}')"
            rs = db.Execute(UCase(sql))
            MsgBox("Dados gravados com Sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "AVISO")
            Limpar_cadastro()
            Carregar_dados()
            ' Else
            '   MsgBox("Produto já cadastrado!", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "AVISO")
            ' End If
        Catch ex As Exception
            MsgBox("Erro ao gravar!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "AVISO")
            'MsgBox(ex)
            '
        End Try

    End Sub

    Private Sub Img_foto_Click(sender As Object, e As EventArgs) Handles img_foto.Click
        Try
            With OpenFileDialog1
                .Title = "Selecione uma foto"
                .InitialDirectory = Application.StartupPath & "\fotos"
                .ShowDialog()
                diretorio = .FileName
                img_foto.Load(diretorio)

            End With
        Catch ex As Exception
            Exit Sub
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Conecta_banco()
        Carregar_dados()
        Carregar_tipo()
    End Sub



    Private Sub txt_nome_DoubleClick(sender As Object, e As EventArgs) Handles txt_nome.DoubleClick
        Limpar_cadastro()
    End Sub

    Private Sub txt_buscar_TextChanged(sender As Object, e As EventArgs) Handles txt_buscar.TextChanged
        Try
            sql = $"select * from tb_cadastro where {cmb_campo.Text} like '{txt_buscar.Text}%'order by nome asc"
            rs = db.Execute(sql)

            With dgv_dados
                cont = 0
                .Rows.Clear()
                Do While rs.EOF = False
                    cont += 1

                    .Rows.Add(rs.Fields(1).Value, rs.Fields(2).Value, rs.Fields(3).Value, rs.Fields(4).Value, rs.Fields(6).Value, rs.Fields(7).Value, rs.Fields(8).Value)
                    rs.MoveNext()
                Loop

            End With
        Catch ex As Exception
            MsgBox("Erro ao carregar os dados!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "ATENÇÃO")
        End Try
    End Sub

    Private Sub Dgv_dados_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_dados.CellContentClick
        'sql = $"select * from tb_cadastro where nome = '{txt_nome.Text}'"
        'rs = db.Execute(sql)
        'If rs.EOF Then
        ' If e.RowIndex >= 0 Then
        'Dim row As DataGridViewRow = dgv_dados.Rows(e.RowIndex)

        'txt_nome.Text = row.Cells("Descrição").Value.ToString()
        'txt_categ.Text = row.Cells("Categoria").Value.ToString()

        'txt_venda.Text = row.Cells("PrecoVenda").Value.ToString()
        'txt_qtde.Text = row.Cells("Quantidade").Value.ToString()
        'txt_marca.Text = row.Cells("Marca").Value.ToString()
        '   End If
        'End If
    End Sub
End Class
