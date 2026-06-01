
        Console.WriteLine("\nTRANSACTION FEE CALCULATOR");
        Console.Write("Enter the transaction amount: ");
        double transactionAmount = double.TryParse(Console.ReadLine(), out double amount) ? amount : 0; //-1
        CalculateFlatVariablePercentage(transactionAmount);
        Console.WriteLine("\n");
        // FlatFee(transactionAmount);
        // Console.WriteLine("\n");
        // Calculatepercentage(transactionAmount);
        // Console.WriteLine("\n");
        // CalculateVariablePercentage(transactionAmount);

Console.ReadKey();

        static void FlatFee(double transactionAmount)
        {
            double flatFee = 100;
            double totalamount = transactionAmount + flatFee;
            Console.WriteLine("transaction amount: " + transactionAmount);
            Console.WriteLine($"Flat fee: {flatFee}");
            Console.WriteLine($"Total amount: {totalamount}");
        }

        static void Calculatepercentage(double transactionAmount)
        {
            double percentageFee = 0.02; // 2% fee
            double totalAmount = transactionAmount + transactionAmount * percentageFee;
            Console.WriteLine("Transaction amount: " + transactionAmount);
            Console.WriteLine($"Percentage fee (2%): {transactionAmount * percentageFee}");
            Console.WriteLine($"Total amount: {totalAmount}");
        }

        static void CalculateVariablePercentage(double transaction)

        {
            double percentageFee;
            if (transaction < 5000)
            {
                percentageFee = 0.03;
            }

            else if (transaction < 100000)
            {
                percentageFee = 0.01;
            }

            else
            {
                percentageFee = 0.002;

            }

            Console.WriteLine("Transaction amount: " + transaction);
            Console.WriteLine($"Variable percentage fee: {transaction * percentageFee}");
            Console.WriteLine($"Total amount: {transaction + transaction * percentageFee}");

        }

        static void CalculateFlatVariablePercentage(double transaction)
        {
            double fee;
            double percentageFee;

            if (transaction < 5000)
            {
                fee = 100;
                percentageFee = 0.03;
            }
            else if (transaction < 100_000)
            {
                fee = 500;
                percentageFee = 0.03;
                var percentageAmount = transaction * percentageFee;
                if (percentageAmount < fee)               {
                    fee = percentageAmount;
                }
            }
            else
            {
                fee = 2000;
                percentageFee = 0.1;

                var percentageAmount = transaction * percentageFee;
                if (percentageAmount < fee)
                {
                    fee = percentageAmount;
                }
            }

            Console.WriteLine("Transaction amount: " + transaction);
            Console.WriteLine($"Flat fee: {fee}");
            Console.WriteLine($"Total amount: {transaction + fee}");
        }
    
