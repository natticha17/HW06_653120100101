#include <iostream>
using namespace std;

enum class Color {RED, BLUE, BLACK, WHITE};
enum class Size {S, M, L, XL};

class Shirt{
private:
  Color color;
  Size size;
  double price;
  
  string colorToString() {
        switch(color) {
            case Color::RED: return "RED";
            case Color::BLUE: return "BLUE";
            case Color::BLACK: return "BLACK";
            case Color::WHITE: return "WHITE";
        }
        return "";
    };
    
    string sizeToString() {
        switch(size) {
            case Size::S: return "S";
            case Size::M: return "M";
            case Size::L: return "L";
            case Size::XL: return "XL";
        }
        return "";
    };
    
public:
  
  Shirt(Color color, Size size, double price): color(color), size(size), price(price) {}
  Shirt():Shirt(Color::RED, Size::S, 18.99) {}
  
  Color getColor(){return color;}
  void setColor(Color color) { this->color = color; }
  
  Size getSize(){return size;}
  void setSize(Size size) { this->size = size; }
  
  double getPrice(){return price; }
  void setPrice(double price) {this->price = price; }
  
   void Info() {
        cout << "Color: " << colorToString()
             << ", Size: " << sizeToString()
             << ", Price: " << price << endl;
    };
};


int main() 
{
    Shirt s1;
    Shirt s2(Color::BLUE, Size::M, 25.50);
    s1.Info();
    s2.Info();
    
    s2.setColor(Color::WHITE);
    s2.setSize(Size::L);
    s2.setPrice(28.89);
    s2.Info();
    return 0;
}