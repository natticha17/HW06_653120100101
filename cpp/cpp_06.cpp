#include <iostream>
#include <cmath>
using namespace std;

class Earth {
public:
  double G = 9.8;
  double REDIUS = 6.3781E6;
  double MASS = 5.97E24;
};

class Circle {
private:
  double radius;
  
  public:
  Circle(double radius): radius(radius) {}
  Circle():Circle(1.0) {}
  
  double getRadius(){return radius;}
  void setRadius(double radius) {this->radius = radius;}
  
  double area(){return M_PI * pow(radius,2); }
  
  void circleInfo(){
    cout << "Circle [radius:" << radius << " " << "Area:" << area() << "]" << endl;
  };
};

class Rectangle {
private:
  double width;
  double heigth;
  
public:
  Rectangle(double width, double heigth): width(width), heigth(heigth) {}
  Rectangle():Rectangle(1.0,1.0) {}
  
  double getWidth() {return width; }
  void setWidth(double width) {this->width = width;}
  double getHeigth() {return heigth;}
  void setHeigth(double heigth) {this->heigth = heigth;}
  
  double area() {return width * heigth; }
  
  void rectangleInfo(){
    cout << "Rectangle [width:" << width << " " << "Heigth:" << heigth << " " << "Area:" << area() << "]"<< endl;
  };
};

class Cylinder {
private:
  double radius;
  double length;
  
public:
  Cylinder(double radius, double length): radius(radius), length(length) {}
  Cylinder():Cylinder(1.0,1.0) {}
  
  double getRadius() {return radius;}
  void setRadius(double radius) {this->radius = radius; }
  double getLength() {return length;}
  double setLength(double length) {this->length;}
  
  double area() {return 2* M_PI * radius * (radius+length);}
  double volume() {return M_PI * pow(radius,2) * length;}
  
  void cylinderInfo(){
    cout << "Cylinder [radius:" << radius << " " << "Length:" << length << " "<< "Area:" << area() << " " << "Volume:" << volume() << "]"<< endl;
  };
};


int main() 
{
  Circle c(5);
  Rectangle r(5,3);
  Cylinder cy(8,9);
  c.circleInfo();
  r.rectangleInfo();
  cy.cylinderInfo();
  
  c.setRadius(8);
  c.circleInfo();
  
  double get = r.getHeigth();
  cout << "Get Heigth: " << get << endl;
    
    return 0;
}