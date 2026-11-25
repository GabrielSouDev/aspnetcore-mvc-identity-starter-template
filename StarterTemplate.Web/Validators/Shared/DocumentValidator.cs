namespace StarterTemplate.Web.Validators.Shared;

public static class DocumentValidator
{
    public static bool IsCpfValid(string cpf)
    {
        cpf = new string(cpf.Where(char.IsDigit).ToArray());
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            return false;

        int[] firstMultipliers = [10, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] secondMultipliers = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

        var sum = cpf.Take(9).Select((d, i) => (d - '0') * firstMultipliers[i]).Sum();
        var remainder = sum % 11;
        var firstDigit = remainder < 2 ? 0 : 11 - remainder;

        sum = cpf.Take(10).Select((d, i) => (d - '0') * secondMultipliers[i]).Sum();
        remainder = sum % 11;
        var secondDigit = remainder < 2 ? 0 : 11 - remainder;

        return cpf[9] - '0' == firstDigit && cpf[10] - '0' == secondDigit;
    }

    public static bool IsCnpjValid(string cnpj)
    {
        cnpj = new string(cnpj.Where(char.IsDigit).ToArray());
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return false;

        int[] firstMultipliers = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] secondMultipliers = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var sum = cnpj.Take(12).Select((d, i) => (d - '0') * firstMultipliers[i]).Sum();
        var remainder = sum % 11;
        var firstDigit = remainder < 2 ? 0 : 11 - remainder;

        sum = cnpj.Take(13).Select((d, i) => (d - '0') * secondMultipliers[i]).Sum();
        remainder = sum % 11;
        var secondDigit = remainder < 2 ? 0 : 11 - remainder;

        return cnpj[12] - '0' == firstDigit && cnpj[13] - '0' == secondDigit;
    }
}