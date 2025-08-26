// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPetSavePacket : IMessage<GDPetSavePacket>
    {
        private static readonly MessageParser<GDPetSavePacket> _parser = new MessageParser<GDPetSavePacket>(() => new GDPetSavePacket());
        
        public static MessageParser<GDPetSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPetSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TPetAdvancedTable data_;
        public TPetAdvancedTable Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GDPetSavePacket Clone() { return new GDPetSavePacket(this); }

        public GDPetSavePacket(GDPetSavePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GDPetSavePacket); }
        
        public bool Equals(GDPetSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPetSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
