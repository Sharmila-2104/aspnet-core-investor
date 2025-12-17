
namespace MindReadersPrime.Help
{
    public class MethodHelp
    {
        public string Connection()
        {
            string MH = "";
           // MH = "Server=MRS001; Initial Catalog=MindReadersPrime; User ID=sa; Password=Mind@123";

            MH = "Server=DESKTOP-ROFKU18\\SQLEXPRESS; Initial Catalog=Investor; User ID=Admin; Password=Admin@123";

            return MH;


        }

        internal void ImgeUploadWebp(string fileName, string filePath, string fileExtension, Stream strm, int v)
        {
            throw new NotImplementedException();
        }


        public string Encrypt(string text)
        {
            // Your encryption logic
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text));
        }

        public string Decrypt(string encryptedText)
        {
            // Your decryption logic
            return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encryptedText));
        }


    }
}
