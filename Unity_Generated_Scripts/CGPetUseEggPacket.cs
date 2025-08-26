// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPetUseEggPacket : IMessage<CGPetUseEggPacket>
    {
        private static readonly MessageParser<CGPetUseEggPacket> _parser = new MessageParser<CGPetUseEggPacket>(() => new CGPetUseEggPacket());
        
        public static MessageParser<CGPetUseEggPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPetUseEggPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos egg_cell_;
        public TItemPos EggCell
        {
            get { return egg_cell_; }
            set { egg_cell_ = value; }
        }

        private string pet_name_;
        public string PetName
        {
            get { return pet_name_; }
            set { pet_name_ = value; }
        }

        public CGPetUseEggPacket Clone() { return new CGPetUseEggPacket(this); }

        public CGPetUseEggPacket(CGPetUseEggPacket other) : this()
        {
            egg_cell_ = other.egg_cell_;
            pet_name_ = other.pet_name_;
        }

        public override bool Equals(object other) { return Equals(other as CGPetUseEggPacket); }
        
        public bool Equals(CGPetUseEggPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPetUseEggPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
