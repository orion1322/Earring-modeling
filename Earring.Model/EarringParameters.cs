using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Earring.Model
{
    public class EarringParameters
    {
        // Приватные поля для верхней части
        private Parameter<float> _innerRadius;    // r
        private Parameter<float> _outherRadius;   // R
        private Parameter<float> _topHeight;      // h
        private Parameter<float> _topWidth;       // l
        private Parameter<float> _topLength;      // k

        // Приватные поля для основания
        private Parameter<float> _baseHeight;     // H
        private Parameter<float> _baseWidth;      // L
        private Parameter<float> _baseLength;     // K

        // Конструктор
        public EarringParameters()
        {
            _innerRadius = new Parameter<float>(Constants.MIN_INNER_RADIUS, 10.0f, Constants.MAX_INNER_RADIUS);
            _outherRadius = new Parameter<float>(Constants.MIN_OUTHER_RADIUS, 20.0f, Constants.MAX_OUTHER_RADIUS);
            _topHeight = new Parameter<float>(Constants.MIN_TOP_HEIGHT, 30.0f, Constants.MAX_TOP_HEIGHT);
            _topWidth = new Parameter<float>(Constants.MIN_TOP_WIDTH, 10.0f, Constants.MAX_TOP_WIDTH);
            _baseHeight = new Parameter<float>(Constants.MIN_BASE_HEIGHT, 5.0f, Constants.MAX_BASE_HEIGHT);
            _baseWidth = new Parameter<float>(Constants.MIN_BASE_WIDTH, 20.0f, Constants.MAX_BASE_WIDTH);
            _baseLength = new Parameter<float>(Constants.MIN_BASE_LENGTH, 45.0f, Constants.MAX_BASE_LENGTH);

            // Вычисление зависимого параметра k = 2R
            float topLength = 2 * 20.0f;
            _topLength = new Parameter<float>(Constants.MIN_TOP_LENGTH, topLength, Constants.MAX_TOP_LENGTH);
        }


        // Свойства верхней части
        public float InnerRadiusParameter
        {
            get => _innerRadius.Value;
            set
            {
                if (Validator.ValidateParameter(_innerRadius, value) && value < _outherRadius.Value)
                {
                    _innerRadius.Value = value;
                    Console.WriteLine($"Внутренний радиус: { _innerRadius.Value}");
                }
                else
                {
                    throw new Exception($"Внутренний радиус должен быть задан в следующем диапазоне: [{Constants.MIN_INNER_RADIUS} - {Constants.MAX_INNER_RADIUS}]");
                }

            }
        }

        public float OutherRadiusParameter
        {
            get => _outherRadius.Value;
            set
            {
                if (Validator.ValidateParameter(_outherRadius, value))
                {
                    _outherRadius.Value = value;
                    Console.WriteLine($"Внешний радиус: {_outherRadius.Value}");
                    Console.WriteLine($"Длина основания: {_topLength.Value}");
                }
                else
                {
                    throw new Exception($"Внешний радиус должен быть задан в следующем диапазоне: [{Constants.MIN_OUTHER_RADIUS} - {Constants.MAX_OUTHER_RADIUS}]");
                }
            }
        }

        public float TopHeightParameter
        {
            get => _topHeight.Value;
            set
            {
                if (Validator.ValidateParameter(_topHeight, value) && _topHeight.Value >= _outherRadius.Value)
                {
                    _topHeight.Value = value;
                    Console.WriteLine($"Высота верхней части: {_topHeight.Value}");
                }
                else
                {
                    throw new Exception($"Высота верхней части должна быть задана в следующем диапазоне: [{Constants.MIN_TOP_HEIGHT} - {Constants.MAX_TOP_HEIGHT}]");
                }
            }
        }

        public float TopWidthParameter
        {
            get => _topWidth.Value;
            set
            {
                if (Validator.ValidateParameter(_topWidth, value) && _topWidth.Value != 0)
                {
                    _topWidth.Value = value;
                    Console.WriteLine($"Высота верхней части: {_topWidth.Value}");
                }
                else
                {
                    throw new Exception($"Высота верхней части должна быть задана в следующем диапазоне: [{Constants.MIN_TOP_WIDTH} - {Constants.MAX_TOP_WIDTH}]");
                }
            }
        }

        //public float TopLengthParameter
        //{
        //    get => _topLength.Value;
        //    set
        //    {
        //        _topLength = new Parameter<float>(Constants.MIN_TOP_LENGTH, 2 * value, Constants.MAX_TOP_LENGTH);
        //        Console.WriteLine($"Длина верхней части: {_topWidth.Value}");
        //    }
        //}

        // Свойства для основания
        public float BaseHeightParameter
        {
            get => _baseHeight.Value;
            set
            {
                if (Validator.ValidateParameter(_baseHeight, value) && _baseHeight.Value != 0)
                {
                    _baseHeight.Value = value;
                    Console.WriteLine($"Высота основания: {_baseHeight.Value}");
                }
                else
                {
                    throw new Exception($"Высота основания должна быть задана в следующем диапазоне: [{Constants.MIN_BASE_HEIGHT} - {Constants.MAX_BASE_HEIGHT}]");
                }
            }
        }

        public float BaseWidthParameter
        {
            get => _baseWidth.Value;
            set
            {
                if (Validator.ValidateParameter(_baseWidth, value) && _baseWidth.Value > _topWidth.Value)
                {
                    _baseWidth.Value = value;
                    Console.WriteLine($"Ширина основания: {_baseWidth.Value}");
                }
                else
                {
                    throw new Exception($"Ширина основания должна быть задана в следующем диапазоне: [{Constants.MIN_BASE_WIDTH} - {Constants.MAX_BASE_WIDTH}]");
                }
            }
        }

        public float BaseLengthParameter
        {
            get => _baseLength.Value;
            set
            {
                if (Validator.ValidateParameter(_baseLength, value) && _baseLength.Value > _topLength.Value)
                {
                    _baseLength.Value = value;
                    Console.WriteLine($"Длина основания: {_baseLength.Value}");
                }
                else
                {
                    throw new Exception($"Длина основания должна быть задана в следующем диапазоне: [{Constants.MIN_BASE_LENGTH} - {Constants.MAX_BASE_LENGTH}]");
                }
            }
        }

    }
}
