# Personal Info Manager - MAUI Mobile App

A .NET MAUI mobile application for managing personal information, including persons, addresses, and credit cards. This app is optimized for Android devices with One UI 8.0 support.

## 🚀 Features

- **Dashboard**: Overview of statistics and recent persons
- **Person Management**: Add, view, edit, and delete persons
- **Address Management**: Manage addresses for each person
- **Credit Card Management**: Track credit cards with masked data
- **Mobile-Optimized UI**: Touch-friendly interface with pull-to-refresh
- **Error Handling**: User-friendly error messages and loading states

## 📱 Target Platforms

- **Android**: API Level 21+ (Android 5.0+)
- **Optimized for**: One UI 8.0 and Android 16
- **Target SDK**: API Level 30

## 🏗️ Project Structure

```
MauiAppPersonalInfo/
├── Models/                 # Data Transfer Objects (DTOs)
│   ├── PersonDto.cs
│   ├── AddressDto.cs
│   ├── CreditCardDto.cs
│   └── HealthDto.cs
├── Services/               # API Services
│   ├── IPersonalInfoApiService.cs
│   └── PersonalInfoApiService.cs
├── ViewModels/             # MVVM ViewModels
│   ├── BaseViewModel.cs
│   ├── DashboardViewModel.cs
│   └── PersonsViewModel.cs
├── Pages/                  # XAML Pages
│   ├── PersonsPage.xaml
│   ├── PersonsPage.xaml.cs
│   ├── AddPersonPage.xaml
│   └── AddPersonPage.xaml.cs
├── Converters/             # Value Converters
│   ├── BoolToColorConverter.cs
│   ├── BoolToStatusConverter.cs
│   └── CountToBoolConverter.cs
└── Platforms/              # Platform-specific code
    └── Android/
        └── AndroidManifest.xml
```

## 🛠️ Prerequisites

- **Visual Studio 2022** (17.8 or later)
- **.NET 8.0 SDK**
- **MAUI workload** installed
- **Android SDK** (API Level 30)
- **Android device** or emulator for testing

## ⚙️ Configuration

### 1. Update API Endpoint

In `MauiProgram.cs`, update the API endpoint:

```csharp
client.BaseAddress = new Uri("https://your-actual-api-endpoint.com");
```

### 2. Android Configuration

The app is configured for:
- **Target SDK**: API Level 30
- **Minimum SDK**: API Level 21
- **Permissions**: Internet, Network State, WiFi State, Wake Lock

## 🚀 Running the App

### From Visual Studio 2022:

1. **Open** the solution in Visual Studio 2022
2. **Connect** your Android device (with USB debugging enabled)
3. **Select** your device from the device dropdown
4. **Press F5** or click the **Run** button

### From Command Line:

```bash
# Navigate to project directory
cd "C:\Users\Jyten\source\repos\MauiAppPersonalInfo"

# Build the project
dotnet build -f net8.0-android

# Run on connected device
dotnet build -f net8.0-android -t:Install
```

## 📋 API Requirements

The app expects a REST API with the following endpoints:

### Persons
- `GET /api/persons` - Get all persons
- `GET /api/persons/{id}` - Get person by ID
- `POST /api/persons` - Create new person
- `PUT /api/persons/{id}` - Update person
- `DELETE /api/persons/{id}` - Delete person

### Addresses
- `GET /api/persons/{personId}/addresses` - Get addresses for person
- `GET /api/addresses/{id}` - Get address by ID
- `GET /api/addresses/{id}/unmasked` - Get unmasked address
- `POST /api/persons/{personId}/addresses` - Create address
- `PUT /api/addresses/{id}` - Update address
- `DELETE /api/addresses/{id}` - Delete address

### Credit Cards
- `GET /api/persons/{personId}/creditcards` - Get credit cards for person
- `GET /api/creditcards/{id}` - Get credit card by ID
- `POST /api/persons/{personId}/creditcards` - Create credit card
- `PUT /api/creditcards/{id}` - Update credit card
- `DELETE /api/creditcards/{id}` - Delete credit card

### Health Check
- `GET /api/health` - System health check

## 🔧 Troubleshooting

### Build Issues

1. **Android SDK not found**: Ensure Android SDK is installed and configured
2. **Device not detected**: Enable USB debugging on your Android device
3. **Permission denied**: Run Visual Studio as Administrator

### Runtime Issues

1. **API connection failed**: Check your API endpoint URL
2. **Network errors**: Ensure device has internet connectivity
3. **App crashes**: Check the debug output in Visual Studio

## 📦 Dependencies

- **Microsoft.Maui.Controls** - MAUI framework
- **Microsoft.Extensions.Http** - HTTP client
- **System.Text.Json** - JSON serialization
- **CommunityToolkit.Mvvm** - MVVM toolkit

## 🎯 Next Steps

1. **Update API endpoint** with your actual backend URL
2. **Test on device** to ensure proper functionality
3. **Customize UI** to match your design requirements
4. **Add more features** as needed

## 📄 License

This project is part of a personal information management system.
