// ignore_for_file: use_build_context_synchronously

import 'package:flutter/material.dart';
import '../models/models.dart';
import '../services/api_service.dart';

class CreateOrderScreen extends StatefulWidget {
  const CreateOrderScreen({super.key});

  @override
  State<CreateOrderScreen> createState() => _CreateOrderScreenState();
}

class _CreateOrderScreenState extends State<CreateOrderScreen> {
  final _apiService = ApiService();
  
  final _descController = TextEditingController();
  final _fromController = TextEditingController();
  final _toController = TextEditingController();
  final _weightController = TextEditingController();

  List<Tariff> _tariffs = [];
  Tariff? _selectedTariff;
  bool _isLoading = false;
  CalculationResult? _calculationResult;

  @override
  void initState() {
    super.initState();
    _loadTariffs();
  }

  Future<void> _loadTariffs() async {
    final tariffs = await _apiService.getTariffs();
    setState(() {
      _tariffs = tariffs;
      if (tariffs.isNotEmpty) {
        _selectedTariff = tariffs.first;
      }
    });
  }

  Future<void> _calculate() async {
    if (_fromController.text.isEmpty || 
        _toController.text.isEmpty || 
        _weightController.text.isEmpty || 
        _selectedTariff == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Заполните города и вес!')),
      );
      return;
    }

    setState(() => _isLoading = true);

    final weight = double.tryParse(_weightController.text) ?? 1.0;
    
    final result = await _apiService.calculatePrice(
      _fromController.text, 
      _toController.text, 
      weight, 
      _selectedTariff!.id
    );

    setState(() {
      _isLoading = false;
      _calculationResult = result;
    });
  }

  Future<void> _createOrder() async {
    if (_calculationResult == null) return;

    setState(() => _isLoading = true);

    final success = await _apiService.createOrder(
      _selectedTariff!.id,
      _descController.text.isEmpty ? "Груз" : _descController.text,
      _fromController.text,
      _toController.text,
      double.tryParse(_weightController.text) ?? 1.0,
      _calculationResult!.distanceKm,
      _calculationResult!.totalPrice,
    );

    setState(() => _isLoading = false);

    if (success && mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Заказ успешно создан!')),
      );
      Navigator.pop(context, true);
    } else {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Ошибка создания заказа')),
        );
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text("Новый Заказ"),
        backgroundColor: Colors.deepPurple,
        foregroundColor: Colors.white,
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text("Выберите тариф:", style: TextStyle(fontWeight: FontWeight.bold)),
            if (_tariffs.isEmpty)
              const Padding(padding: EdgeInsets.all(10), child: Text("Загрузка тарифов..."))
            else
              DropdownButton<Tariff>(
                value: _selectedTariff,
                isExpanded: true,
                items: _tariffs.map((Tariff tariff) {
                  return DropdownMenuItem<Tariff>(
                    value: tariff,
                    child: Text("${tariff.name} (${tariff.pricePerKm} ₽/км)"),
                  );
                }).toList(),
                onChanged: (Tariff? newValue) {
                  setState(() {
                    _selectedTariff = newValue;
                    _calculationResult = null;
                  });
                },
              ),

            const SizedBox(height: 20),

            TextField(
              controller: _descController,
              decoration: const InputDecoration(
                labelText: "Что везем? (Название груза)", 
                hintText: "Например: Документы",
                border: OutlineInputBorder(),
                prefixIcon: Icon(Icons.description)
              ),
            ),
            const SizedBox(height: 15),

            TextField(
              controller: _fromController,
              decoration: const InputDecoration(
                labelText: "Откуда (Город)", 
                border: OutlineInputBorder(),
                prefixIcon: Icon(Icons.location_on_outlined)
              ),
            ),
            const SizedBox(height: 15),
            
            TextField(
              controller: _toController,
              decoration: const InputDecoration(
                labelText: "Куда (Город)", 
                border: OutlineInputBorder(),
                prefixIcon: Icon(Icons.location_on)
              ),
            ),
            const SizedBox(height: 15),
            
            TextField(
              controller: _weightController,
              keyboardType: TextInputType.number,
              decoration: const InputDecoration(
                labelText: "Вес (кг)", 
                border: OutlineInputBorder(),
                prefixIcon: Icon(Icons.line_weight)
              ),
            ),

            const SizedBox(height: 30),

            SizedBox(
              width: double.infinity,
              height: 50,
              child: ElevatedButton.icon(
                onPressed: _isLoading ? null : _calculate,
                icon: const Icon(Icons.calculate),
                label: const Text("РАССЧИТАТЬ СТОИМОСТЬ"),
                style: ElevatedButton.styleFrom(
                  backgroundColor: Colors.deepPurple[50],
                  foregroundColor: Colors.deepPurple
                ),
              ),
            ),

            const SizedBox(height: 20),

            if (_calculationResult != null) ...[
              Container(
                padding: const EdgeInsets.all(15),
                decoration: BoxDecoration(
                  color: Colors.green[50],
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: Colors.green),
                ),
                child: Column(
                  children: [
                    Text("Расстояние: ${_calculationResult!.distanceKm.toStringAsFixed(1)} км"),
                    const SizedBox(height: 10),
                    Text(
                      "${_calculationResult!.totalPrice.toStringAsFixed(0)} ₽",
                      style: const TextStyle(fontSize: 24, fontWeight: FontWeight.bold, color: Colors.green),
                    ),
                  ],
                ),
              ),
              
              const SizedBox(height: 20),
              
              SizedBox(
                width: double.infinity,
                height: 50,
                child: ElevatedButton(
                  onPressed: _isLoading ? null : _createOrder,
                  style: ElevatedButton.styleFrom(
                    backgroundColor: Colors.deepPurple, 
                    foregroundColor: Colors.white
                  ),
                  child: _isLoading 
                      ? const CircularProgressIndicator(color: Colors.white)
                      : const Text("ОФОРМИТЬ ЗАКАЗ", style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                ),
              ),
            ]
          ],
        ),
      ),
    );
  }
}