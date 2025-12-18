class Rectangle:
    def __init__(self, width=1.0, height=1.0):
        self.__width = width
        self.__height = height
    
    def get_width(self):
        return self.__width
    
    def set_width(self, width):
        self.__width = width
    
    def get_height(self):
        return self.__height
    
    def set_height(self, height):
        self.__height = height
    
    def area(self):
        return self.__width * self.__height
    
    def rectangleInfo(self):
        print(
            f"Rectangle width: {self.__width}, "
            f"height: {self.__height}, Area: {self.area():.2f}"
        )
