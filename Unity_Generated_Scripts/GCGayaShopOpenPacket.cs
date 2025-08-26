// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGayaShopOpenPacket : IMessage<GCGayaShopOpenPacket>
    {
        private static readonly MessageParser<GCGayaShopOpenPacket> _parser = new MessageParser<GCGayaShopOpenPacket>(() => new GCGayaShopOpenPacket());
        
        public static MessageParser<GCGayaShopOpenPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGayaShopOpenPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TGayaShopData> datas_ = new Google.Protobuf.Collections.RepeatedField<TGayaShopData>();
        public Google.Protobuf.Collections.RepeatedField<TGayaShopData> Datas { get { return datas_; } }

        public GCGayaShopOpenPacket Clone() { return new GCGayaShopOpenPacket(this); }

        public GCGayaShopOpenPacket(GCGayaShopOpenPacket other) : this()
        {
            datas_.Add(other.datas_);
        }

        public override bool Equals(object other) { return Equals(other as GCGayaShopOpenPacket); }
        
        public bool Equals(GCGayaShopOpenPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGayaShopOpenPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
