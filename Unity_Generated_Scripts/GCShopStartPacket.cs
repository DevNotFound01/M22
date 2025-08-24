// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCShopStartPacket : IMessage<GCShopStartPacket>
    {
        private static readonly MessageParser<GCShopStartPacket> _parser = new MessageParser<GCShopStartPacket>(() => new GCShopStartPacket());
        
        public static MessageParser<GCShopStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCShopStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TShopItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopItemTable> Items { get { return items_; } }

        public GCShopStartPacket Clone() { return new GCShopStartPacket(this); }

        public GCShopStartPacket(GCShopStartPacket other) : this()
        {
            vid_ = other.vid_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as GCShopStartPacket); }
        
        public bool Equals(GCShopStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCShopStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
