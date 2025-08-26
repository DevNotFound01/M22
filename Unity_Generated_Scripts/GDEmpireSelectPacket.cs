// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDEmpireSelectPacket : IMessage<GDEmpireSelectPacket>
    {
        private static readonly MessageParser<GDEmpireSelectPacket> _parser = new MessageParser<GDEmpireSelectPacket>(() => new GDEmpireSelectPacket());
        
        public static MessageParser<GDEmpireSelectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDEmpireSelectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        public GDEmpireSelectPacket Clone() { return new GDEmpireSelectPacket(this); }

        public GDEmpireSelectPacket(GDEmpireSelectPacket other) : this()
        {
            account_id_ = other.account_id_;
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as GDEmpireSelectPacket); }
        
        public bool Equals(GDEmpireSelectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDEmpireSelectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
