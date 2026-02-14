class User {
  final int id;
  final String username;
  final String fullName;
  final String token;

  User({required this.id, required this.username, required this.fullName, this.token = ''});

  factory User.fromJson(Map<String, dynamic> json) {
    return User(
      id: json['id'] ?? 0,
      username: json['username'] ?? '',
      fullName: json['fullName'] ?? '',
    );
  }
}

class Tariff {
  final int id;
  final String name;
  final double pricePerKm;
  final double pricePerKg;

  Tariff({required this.id, required this.name, required this.pricePerKm, required this.pricePerKg});

  factory Tariff.fromJson(Map<String, dynamic> json) {
    return Tariff(
      id: json['id'],
      name: json['name'],
      pricePerKm: (json['pricePerKm'] as num).toDouble(),
      pricePerKg: (json['pricePerKg'] as num).toDouble(),
    );
  }
}

class OrderModel {
  final int id;
  final String description;
  final String senderAddress;
  final String receiverAddress;
  final double totalPrice;
  final String statusName;
  final String date;

  OrderModel({
    required this.id,
    required this.description,
    required this.senderAddress,
    required this.receiverAddress,
    required this.totalPrice,
    required this.statusName,
    required this.date,
  });

  factory OrderModel.fromJson(Map<String, dynamic> json) {
    int statusId = json['status'];
    String statusStr = "Неизвестно";
    if (statusId == 0) statusStr = "Создан";
    if (statusId == 1) statusStr = "В пути";
    if (statusId == 2) statusStr = "Доставлен";
    if (statusId == 3) statusStr = "Отменен";

    return OrderModel(
      id: json['id'],
      description: json['description'] ?? 'Груз',
      senderAddress: json['senderAddress'],
      receiverAddress: json['receiverAddress'],
      totalPrice: (json['totalPrice'] as num).toDouble(),
      statusName: statusStr,
      date: json['createdAt'] ?? '',
    );
  }
}

class CalculationResult {
  final double distanceKm;
  final double totalPrice;

  CalculationResult({required this.distanceKm, required this.totalPrice});

  factory CalculationResult.fromJson(Map<String, dynamic> json) {
    return CalculationResult(
      distanceKm: (json['distanceKm'] as num).toDouble(),
      totalPrice: (json['totalPrice'] as num).toDouble(),
    );
  }
}