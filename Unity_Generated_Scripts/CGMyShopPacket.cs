// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMyShopPacket : IMessage<CGMyShopPacket>
    {
        private static readonly MessageParser<CGMyShopPacket> _parser = new MessageParser<CGMyShopPacket>(() => new CGMyShopPacket());
        
        public static MessageParser<CGMyShopPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMyShopPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString sign_;
        public Google.Protobuf.ByteString Sign
        {
            get { return sign_; }
            set { sign_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TShopItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopItemTable> Items { get { return items_; } }

        public CGMyShopPacket Clone() { return new CGMyShopPacket(this); }

        public CGMyShopPacket(CGMyShopPacket other) : this()
        {
            sign_ = other.sign_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as CGMyShopPacket); }
        
        public bool Equals(CGMyShopPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMyShopPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
