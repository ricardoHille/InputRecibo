namespace InputRecibo;

public class FileInputService
{
    public string sourcePath = @"C:\Users\ricardoh\Documents\Comprovantes\Contratos_concluidos\";
    public string destinationPath = @"C:\Users\ricardoh\Documents\Comprovantes\Contratos_Novo\";
    public string arquivoTesteContrato = "2025041100000467593711I01.pdf";
    public string arquivoTesteSwift = "20250411000004720835900I01.pdf";
    public string sourcePathSwift = @"C:\Users\ricardoh\Documents\Comprovantes\SWIFT_concluidos\";
    public string destinationPathSwift = @"C:\Users\ricardoh\Documents\Comprovantes\SWIFT_Novo\";

    public void MoveFile()
    {
        try
        {
            while (true)
            {
                using (FileStream fs = File.OpenWrite($"{destinationPath}{arquivoTesteContrato}"))
                {
                    File.Copy($"{sourcePath}{arquivoTesteContrato}", $"{destinationPath}{arquivoTesteContrato}", true);
                    Thread.Sleep(1000);
                }
            }
        }
        catch (Exception ex) 
        {
            Console.WriteLine(ex.ToString());
            MoveFile();
        }
    }

    private void Move()
    {
        File.Copy($"{sourcePath}{arquivoTesteContrato}", $"{destinationPath}{arquivoTesteContrato}", true);
        File.Copy($"{sourcePathSwift}{arquivoTesteSwift}", $"{destinationPathSwift}{arquivoTesteSwift}", true);
    }
}
