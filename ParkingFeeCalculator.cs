// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. const მნიშვნელობები (უფასო წუთები, ფასდაკლებები, ლიმიტები, ღამის საფასური...)


// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით


// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი — switch expression


// 4. დაწყებული საათების დათვლა — %


// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is


// 6. შედეგის დაბეჭდვა — String Interpolation


// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს



        int carType, weekday, parkedMinutes, isRegularCustomer, isElectricVehicle;
        bool inputChecker;

        Console.Write("Vehicle Type (1-4): ");
        inputChecker = int.TryParse(Console.ReadLine(), out carType);

        Console.Write("Weekday (1-7): ");
        inputChecker = int.TryParse(Console.ReadLine(), out weekday);

        Console.Write("Parking Duration (minutes): ");
        inputChecker = int.TryParse(Console.ReadLine(), out  parkedMinutes);
            
        Console.Write("Regular Customer (1-Yes, 0-No): ");
        inputChecker = int.TryParse(Console.ReadLine(), out isRegularCustomer);

        Console.Write("Electric Vehicle (1-Yes, 0-No): ");
        inputChecker = int.TryParse(Console.ReadLine(), out isElectricVehicle);


        if(!inputChecker)
        {
            Console.WriteLine("All inputs must be integers.\nProgram Quit, Please run it again!");
            return;
        }
        else if (carType < 1 || carType > 4)
        {
            Console.WriteLine("Vehicle type must be between 1 and 4.\nProgram Quit, Please run it again!");
            return;
        }
        else if (weekday < 1 || weekday > 7)
        {
            Console.WriteLine("Weekday must be between 1 and 7.\nProgram Quit, Please run it again!");
            return;
        }
        else if(parkedMinutes < 1 || parkedMinutes > 1440)
        {
            Console.WriteLine("Parking duration must be between 1 and 1440 minutes.\nProgram Quit, Please run it again!");
            return;
        }
        else if (isRegularCustomer < 0 || isRegularCustomer > 1)
        {
            Console.WriteLine("Regular customer value must be 1 or 0.\nProgram Quit, Please run it again!");
            return;
        }
        else if (isElectricVehicle < 0 || isElectricVehicle > 1)
        {
            Console.WriteLine("Electric vehicle value must be 1 or 0.\nProgram Quit, Please run it again!");
            return;
        }


        Console.WriteLine();
        Console.WriteLine("\n-------- RESULT --------\n");


        //MinuteConstraints
        const byte freeMinutes = 15;
        const short nightMinutes = 720;

        //FeeConstraints
        const byte dailyFeeLimit = 20;
        const byte nightParkingFee = 3;

        //Discounts
        const byte electricVehicleDiscount=15;
        const byte weekendDiscount = 50;
        const byte regularCustomerDiscount = 10;
        const byte maxDiscountPercent = 70;

        //FeesByCarTypes
        const byte carParkingFee = 2;
        const byte motorcycleParkingFee = 1;
        const byte busParkingFee = 5;
        const byte truckParkingFee = 7;

        decimal parkingFee = 0;
        decimal baseParkingFee = 0;
        var discountPercent = 0;

        bool hasNightParkingFee = false;
        bool isWeekend = false;

        if (weekday is 6 or 7)
        {
            discountPercent += weekendDiscount;
            isWeekend = true;
        }
        if(isElectricVehicle == 1 && carType !=  3 && carType !=  4 )
        {
            discountPercent += electricVehicleDiscount;
        }

        discountPercent += (isRegularCustomer == 1) ? regularCustomerDiscount : 0;
        discountPercent = discountPercent > maxDiscountPercent ? maxDiscountPercent : discountPercent;



        string carName = carType switch
        {
            1 => "Car",
            2 => "Motorcycle",
            3 => "Bus",
            4 => "Truck",
            _ => "No car is parked."
        };

        short hourlyFee = carType switch
        {
            1 => carParkingFee,
            2 => motorcycleParkingFee,
            3 => busParkingFee,
            4 => truckParkingFee,
            _ => 0
        };

        var parkedHours = parkedMinutes / 60;
        if(parkedMinutes <= freeMinutes) 
        {
          parkedHours = 0;  
        }
        else if ((parkedMinutes) % 60 > 0)
        {
            parkedHours++;
        }

        
        parkingFee += parkedHours * hourlyFee;
        parkingFee -=  (parkingFee * discountPercent)/100;

        baseParkingFee += parkedHours * hourlyFee;

        if(parkedMinutes > nightMinutes)
        {
            parkingFee += nightParkingFee;
            hasNightParkingFee = true;
        } 

        Console.WriteLine($"Vehicle: {carName}");
        
        Console.WriteLine(isWeekend ? "Day Type: Weekend" : "Day Type: Weekday");
        Console.WriteLine($"Charged Hours: {parkedHours}");

        Console.WriteLine();
        Console.WriteLine($"Base Price: {baseParkingFee:F2}₾");
        Console.WriteLine($"Night Service Fee: {(hasNightParkingFee ? nightParkingFee : 0):F2}₾");
        Console.WriteLine($"Total Discount: {discountPercent}%");

        Console.WriteLine();
        Console.WriteLine($"Final Price: {(parkingFee > dailyFeeLimit ? dailyFeeLimit : parkingFee):F2}₾");






