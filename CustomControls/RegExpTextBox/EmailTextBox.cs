namespace Aurora.Forms.CustomControls.RegExpTextBox
{
    public class EmailTextBox : RegExpTextBox
    {
        public EmailTextBox()
        {
            // the separators must not be optional, otherwise long texts without @ take exponential time
            RegExpPattern = @"^[A-Za-z0-9]+([_\.\-][A-Za-z0-9]+)*@[A-Za-z0-9]+([\.\-][A-Za-z0-9]+)*\.[A-Za-z]{2,}$";
        }
    }
}
