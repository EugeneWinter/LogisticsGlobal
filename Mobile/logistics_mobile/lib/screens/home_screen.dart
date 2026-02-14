// ignore_for_file: deprecated_member_use, use_build_context_synchronously

import 'package:flutter/material.dart';
import '../models/models.dart';
import '../services/api_service.dart';
import 'create_order_screen.dart';
import 'login_screen.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  final _apiService = ApiService();
  List<OrderModel> _orders = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadOrders();
  }

  Future<void> _loadOrders() async {
    if (_orders.isEmpty) setState(() => _isLoading = true);
    
    final orders = await _apiService.getMyOrders();
    if (mounted) {
      setState(() {
        _orders = orders;
        _isLoading = false;
      });
    }
  }

  Future<void> _goToCreateOrder() async {
    final result = await Navigator.push(
      context,
      MaterialPageRoute(builder: (context) => const CreateOrderScreen()),
    );

    if (result == true) {
      _loadOrders();
    }
  }

  void _logout() {
    Navigator.pushReplacement(
      context,
      MaterialPageRoute(builder: (context) => const LoginScreen()),
    );
  }

  Color _getStatusColor(String status) {
    if (status == "В пути") return Colors.blue;
    if (status == "Доставлен") return Colors.green;
    if (status == "Отменен") return Colors.red;
    return Colors.grey;
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text("Мои Заказы"),
        backgroundColor: Colors.deepPurple,
        foregroundColor: Colors.white,
        actions: [
          IconButton(
            icon: const Icon(Icons.exit_to_app),
            onPressed: _logout,
            tooltip: "Выйти",
          ),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: _loadOrders,
        child: _isLoading
            ? const Center(child: CircularProgressIndicator())
            : _orders.isEmpty
                ? const Center(child: Text("У вас пока нет заказов. Нажмите +"))
                : ListView.builder(
                    itemCount: _orders.length,
                    itemBuilder: (context, index) {
                      final order = _orders[index];
                      return Card(
                        margin: const EdgeInsets.symmetric(horizontal: 10, vertical: 5),
                        elevation: 2,
                        child: ListTile(
                          contentPadding: const EdgeInsets.all(10),
                          leading: CircleAvatar(
                            backgroundColor: _getStatusColor(order.statusName).withOpacity(0.1),
                            child: Icon(Icons.local_shipping, color: _getStatusColor(order.statusName)),
                          ),
                          
                          title: Text(
                            order.description.isEmpty ? "Груз" : order.description, 
                            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 18)
                          ),
                          
                          subtitle: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              const SizedBox(height: 5),
                              Row(
                                children: [
                                  const Icon(Icons.map, size: 14, color: Colors.grey),
                                  const SizedBox(width: 5),
                                  Expanded(
                                    child: Text(
                                      "${order.senderAddress} ➝ ${order.receiverAddress}",
                                      style: const TextStyle(fontSize: 13),
                                      overflow: TextOverflow.ellipsis,
                                    ),
                                  ),
                                ],
                              ),
                              const SizedBox(height: 5),
                              Row(
                                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                children: [
                                  Text(
                                    order.statusName,
                                    style: TextStyle(
                                      color: _getStatusColor(order.statusName),
                                      fontWeight: FontWeight.bold
                                    ),
                                  ),
                                  Text(
                                    "${order.totalPrice.toStringAsFixed(0)} ₽", 
                                    style: const TextStyle(fontWeight: FontWeight.bold, color: Colors.black87)
                                  ),
                                ],
                              ),
                            ],
                          ),
                          
                          trailing: IconButton(
                            icon: const Icon(Icons.delete_outline, color: Colors.red),
                            onPressed: () async {
                              bool confirm = await showDialog(
                                context: context,
                                builder: (ctx) => AlertDialog(
                                  title: const Text("Удалить заказ?"),
                                  content: const Text("Это действие нельзя отменить."),
                                  actions: [
                                    TextButton(
                                      child: const Text("Отмена"), 
                                      onPressed: () => Navigator.pop(ctx, false)
                                    ),
                                    TextButton(
                                      child: const Text("Удалить", style: TextStyle(color: Colors.red)), 
                                      onPressed: () => Navigator.pop(ctx, true)
                                    ),
                                  ],
                                )
                              ) ?? false;

                              if (confirm) {
                                setState(() => _isLoading = true);
                                await _apiService.deleteOrder(order.id);
                                _loadOrders();
                              }
                            },
                          ),
                        ),
                      );
                    },
                  ),
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: _goToCreateOrder,
        backgroundColor: Colors.deepPurple,
        child: const Icon(Icons.add, color: Colors.white),
      ),
    );
  }
}