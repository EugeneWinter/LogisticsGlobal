// ignore_for_file: avoid_print, unused_local_variable

import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';
import '../models/models.dart';

class ApiService {
  static const String baseUrl = "http://localhost:5110/api";

  Future<User?> login(String username, String password) async {
    try {
      final response = await http.post(
        Uri.parse('$baseUrl/auth/login'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'username': username, 'password': password}),
      );

      if (response.statusCode == 200) {
        var user = User.fromJson(jsonDecode(response.body));
        final prefs = await SharedPreferences.getInstance();
        await prefs.setInt('userId', user.id);
        await prefs.setString('fullName', user.fullName);
        return user;
      }
    } catch (e) {
      print("Login Error: $e");
    }
    return null;
  }

  Future<bool> register(String username, String password, String fullName) async {
    try {
      final response = await http.post(
        Uri.parse('$baseUrl/auth/register'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'username': username, 'password': password, 'fullName': fullName}),
      );
      return response.statusCode == 200;
    } catch (e) {
      return false;
    }
  }

  Future<List<Tariff>> getTariffs() async {
    try {
      final response = await http.get(Uri.parse('$baseUrl/tariffs'));
      if (response.statusCode == 200) {
        List<dynamic> body = jsonDecode(response.body);
        return body.map((dynamic item) => Tariff.fromJson(item)).toList();
      }
    } catch (e) {
      print("GetTariffs Error: $e");
    }
    return [];
  }

  Future<List<OrderModel>> getMyOrders() async {
    
    try {
      final prefs = await SharedPreferences.getInstance();
      final currentUserId = prefs.getInt('userId') ?? 0;

      final response = await http.get(Uri.parse('$baseUrl/orders'));
      if (response.statusCode == 200) {
        List<dynamic> body = jsonDecode(response.body);
        List<OrderModel> allOrders = body.map((dynamic item) => OrderModel.fromJson(item)).toList();
        
        return allOrders;
      }
    } catch (e) {
      print("GetOrders Error: $e");
    }
    return [];
  }

  Future<CalculationResult?> calculatePrice(String from, String to, double weight, int tariffId) async {
    try {
      final response = await http.post(
        Uri.parse('$baseUrl/calculator/calculate'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'fromCity': from,
          'toCity': to,
          'weightKg': weight,
          'tariffId': tariffId
        }),
      );

      if (response.statusCode == 200) {
        return CalculationResult.fromJson(jsonDecode(response.body));
      }
    } catch (e) {
      print("Calc Error: $e");
    }
    return null;
  }

  Future<bool> createOrder(int tariffId, String description, String from, String to, double weight, double distance, double price) async {
    try {
      final prefs = await SharedPreferences.getInstance();
      final userId = prefs.getInt('userId') ?? 0;

      final response = await http.post(
        Uri.parse('$baseUrl/orders'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'userId': userId,
          'description': description,
          'senderAddress': from,
          'receiverAddress': to,
          'weightKg': weight,
          'distanceKm': distance,
          'totalPrice': price,
          'status': 0 
        }),
      );
      return response.statusCode == 200;
    } catch (e) {
      print("Create Order Error: $e");
      return false;
    }
  }

  Future<bool> deleteOrder(int orderId) async {
    try {
      final response = await http.delete(Uri.parse('$baseUrl/orders/$orderId'));
      return response.statusCode == 204 || response.statusCode == 200;
    } catch (e) {
      return false;
    }
  }
}