Imports System.IO
Imports System.Text

Namespace Utils
    ''' <summary>
    ''' Text writes for B4A source files. The B4A IDE always saves .bas and .b4a
    ''' as UTF-8 <b>with</b> a BOM, while File.WriteAllText writes UTF-8 without
    ''' one -- so every edit used to strip the BOM and show a spurious first-line
    ''' change. This writes the BOM unconditionally, matching the editor; it also
    ''' heals a file that has lost its BOM.
    ''' </summary>
    Public Class TextFileIO

        Public Shared Sub WriteWithBom(path As String, text As String)
            File.WriteAllText(path, text, New UTF8Encoding(True))
        End Sub

    End Class
End Namespace
