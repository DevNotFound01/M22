// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPlayerSavePacket : IMessage<GDPlayerSavePacket>
    {
        private static readonly MessageParser<GDPlayerSavePacket> _parser = new MessageParser<GDPlayerSavePacket>(() => new GDPlayerSavePacket());
        
        public static MessageParser<GDPlayerSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPlayerSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TPlayerTable data_;
        public TPlayerTable Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GDPlayerSavePacket Clone() { return new GDPlayerSavePacket(this); }

        public GDPlayerSavePacket(GDPlayerSavePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GDPlayerSavePacket); }
        
        public bool Equals(GDPlayerSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPlayerSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
